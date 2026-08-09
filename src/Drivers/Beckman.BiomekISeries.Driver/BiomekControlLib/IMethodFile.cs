

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace BiomekControlLib
{
  [CompilerGenerated]
  [Guid("692AE3AC-F9D1-4F57-A468-2BF7792C73F4")]
  [TypeIdentifier]
  [ComImport]
  public interface IMethodFile
  {
    [DispId(1)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Open([MarshalAs(UnmanagedType.BStr)] string Filename);

    [DispId(2)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Close();

    [DispId(3)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetVariables();

    [DispId(4)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void OverrideVariable([MarshalAs(UnmanagedType.BStr)] string Variable, [MarshalAs(UnmanagedType.Struct)] object Value);
  }
}
