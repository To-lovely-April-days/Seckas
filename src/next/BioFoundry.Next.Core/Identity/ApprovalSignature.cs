using System.Security.Cryptography;
using System.Text;

namespace BioFoundry.Next.Core.Identity;

/// <summary>签名的含义。</summary>
/// <remarks>
/// 签名必须说明"签的是什么意思"。只记"某人签了"没有价值——
/// 作者签名和批准放行是完全不同的责任。
/// </remarks>
public enum SignatureMeaning
{
    /// <summary>我写的。</summary>
    Authored,

    /// <summary>我看过。</summary>
    Reviewed,

    /// <summary>我批准放行。</summary>
    Approved
}

/// <summary>
/// 一次电子签名。
/// </summary>
/// <param name="ContentHash">
/// 被签内容的哈希。
/// </param>
/// <remarks>
/// <b><see cref="ContentHash"/> 是这个类型存在的理由。</b>
/// 只记"张三批准了配方 v4"是没用的：如果之后有人改了 v4 的步骤，
/// 那条签名仍然显示已批准，而它批准的东西已经不存在了。
/// 绑上内容哈希之后，内容一变签名立刻失效，这才叫签名。
/// </remarks>
public sealed record ApprovalSignature(
    string ActorId,
    string ActorName,
    LabRole ActorRole,
    DateTimeOffset At,
    SignatureMeaning Meaning,
    string ContentHash,
    string? Reason)
{
    /// <summary>这个签名是否仍然对得上当前内容。</summary>
    public bool Matches(string currentContentHash)
        => string.Equals(ContentHash, currentContentHash, StringComparison.Ordinal);
}

/// <summary>被签对象要能给出自己的规范化内容。</summary>
/// <remarks>
/// 规范化必须**稳定**：同样的内容在任何机器、任何时候都要得到同一串字符。
/// 不能包含时间戳、随机数、字典遍历顺序这类会漂的东西，
/// 否则签名会莫名其妙失效，然后所有人学会无视失效提示。
/// </remarks>
public interface ISignableContent
{
    string ToCanonicalString();
}

/// <summary>签名的开具与校验。</summary>
public static class Signing
{
    public static string ComputeHash(ISignableContent content)
    {
        var bytes = Encoding.UTF8.GetBytes(content.ToCanonicalString());
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    /// <summary>
    /// 开具一次签名。
    /// </summary>
    /// <exception cref="SigningRefusedException">
    /// 没有权限，或者违反职责分离。
    /// </exception>
    /// <remarks>
    /// <b>职责分离在这里落地。</b>批准人不能是作者——
    /// 这一条不靠流程约束，靠这个方法直接拒绝。
    /// 靠流程约束的意思是"总有一天会有人为了赶工绕过它"。
    /// </remarks>
    public static ApprovalSignature Sign(
        IIdentityContext identity,
        DateTimeOffset at,
        SignatureMeaning meaning,
        ISignableContent content,
        IReadOnlyList<ApprovalSignature> existing,
        string? reason = null)
    {
        if (identity.Current is not { } user)
        {
            throw new SigningRefusedException("没有登录，不能签名。");
        }

        if (meaning == SignatureMeaning.Approved)
        {
            if (!identity.Can(LabPermission.ApproveRecipe))
            {
                throw new SigningRefusedException($"{user.DisplayName} 的角色没有批准放行的权限。");
            }

            var hash = ComputeHash(content);
            var authoredBySelf = existing.Any(s =>
                s.Meaning == SignatureMeaning.Authored &&
                s.ActorId == user.Id &&
                s.Matches(hash));

            if (authoredBySelf)
            {
                throw new SigningRefusedException(
                    "不能批准自己编写的内容。批准人与作者必须是两个人。");
            }
        }

        return new ApprovalSignature(
            user.Id, user.DisplayName, user.Role, at, meaning, ComputeHash(content), reason);
    }
}

/// <summary>签名被拒绝。</summary>
/// <remarks>
/// 单独一个异常类型，让界面能给出人话原因。
/// 签名失败必须说清楚为什么——含糊的拒绝会让人以为是软件坏了，
/// 然后去找绕过的办法。
/// </remarks>
public sealed class SigningRefusedException : Exception
{
    public SigningRefusedException(string message) : base(message)
    {
    }
}
