namespace BioFoundry.Next.Desktop.Navigation;

/// <summary>顶层视图切换。</summary>
public interface INavigator
{
    AppView Current { get; }

    void NavigateTo(AppView view);
}
