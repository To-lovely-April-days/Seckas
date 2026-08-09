
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BiomekControlLib
{
  [CompilerGenerated]
  [Guid("A5517747-FFE4-4191-93A1-CEF93265D7A8")]
  [InterfaceType(2)]
  [TypeIdentifier]
  [ComImport]
  public interface IBiomekControlEvents
  {
    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap1_1();

    [DispId(2)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void OnError([MarshalAs(UnmanagedType.Interface), In] IDialogRequest Error);

    [DispId(3)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void OnDialog([MarshalAs(UnmanagedType.Interface), In] IDialogRequest Dialog);

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap2_1();

    [DispId(5)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void OnExecutionCompleted(bool success, [MarshalAs(UnmanagedType.BStr)] string Message);

    [DispId(6)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void OnAbort();
  }
}
