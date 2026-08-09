

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BiomekControlLib
{
  [CompilerGenerated]
  [Guid("07FD3E1D-BD92-4684-B5ED-B607DF36D1D1")]
  [TypeIdentifier]
  [ComImport]
  public interface IWorkspaceFile
  {
    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap1_2();

    [DispId(3)]
    bool Opened { [DispId(3), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap2_6();

    [DispId(7)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Open([MarshalAs(UnmanagedType.Struct), Optional] object vFilename, [MarshalAs(UnmanagedType.Struct), Optional] object vOptions);

    [DispId(8)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Close();
  }
}
