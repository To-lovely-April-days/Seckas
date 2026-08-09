using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [TypeLibType(4160)]
    [Guid("603AB76A-CE5B-4BBF-91EA-4402BB5560B3")]
    [ComImport]
    public interface IRegistryUtility
    {
        [DispId(1)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object GetModuleValue([MarshalAs(UnmanagedType.BStr)][In] string RelativePath, [MarshalAs(UnmanagedType.Struct)][In] object DefaultValue);


        [DispId(2)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void SetModuleValue([MarshalAs(UnmanagedType.BStr)][In] string RelativePath, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(3)]
        SILASMessage ModuleMessage { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object GetRegistryValue([MarshalAs(UnmanagedType.BStr)][In] string FullPath, [MarshalAs(UnmanagedType.Struct)][In] object DefaultValue);


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void SetRegistryValue([MarshalAs(UnmanagedType.BStr)][In] string FullPath, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(6)]
        SILASMessage RegistryMessage { [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(7)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void Delete([MarshalAs(UnmanagedType.BStr)][In] string FullPath);
    }
}
