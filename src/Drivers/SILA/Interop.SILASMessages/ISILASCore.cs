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
    [Guid("AC19CE31-4AE7-4E9A-A3B4-FD67A63C1C27")]
    [ComImport]
    public interface ISILASCore
    {
        [DispId(1)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void RegisterModule([MarshalAs(UnmanagedType.BStr)][In] string ModuleName, [MarshalAs(UnmanagedType.BStr)][In] string ModuleType);


        [DispId(2)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void UnregisterModule();


        [DispId(3)]
        string ModuleName { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(4)]
        bool RetrieveTranslations { [DispId(4)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void AddTranslations([MarshalAs(UnmanagedType.BStr)][In] string Translations);


        [DispId(6)]
        SILASMessageNode MessageNode { [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(7)]
        bool AutoConfirm { [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(8)]
        bool EnableMultiSend { [DispId(8)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(9)]
        int AllocatedBytes { [DispId(9)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool WeakRegister([MarshalAs(UnmanagedType.BStr)][In] string ModuleName);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void RegisterUnique([MarshalAs(UnmanagedType.BStr)][In] string BaseName);
    }
}
