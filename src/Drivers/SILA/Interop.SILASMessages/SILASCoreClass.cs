using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    //[ClassInterface(0)]
    [Guid("17F44A3B-8691-43F7-8FC6-2D007C319DB3")]
    [TypeLibType(34)]
    [ComImport]
    public class SILASCoreClass : ISILASCore, SILASCore
    {
        //[MethodImpl(MethodImplOptions.InternalCall)]
        //public extern SILASCoreClass();


        [DispId(1)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void RegisterModule([MarshalAs(UnmanagedType.BStr)][In] string ModuleName, [MarshalAs(UnmanagedType.BStr)][In] string ModuleType);


        [DispId(2)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void UnregisterModule();


        [DispId(3)]
        public virtual extern string ModuleName { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(4)]
        public virtual extern bool RetrieveTranslations { [DispId(4)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddTranslations([MarshalAs(UnmanagedType.BStr)][In] string Translations);


        [DispId(6)]
        public virtual extern SILASMessageNode MessageNode { [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(7)]
        public virtual extern bool AutoConfirm { [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(8)]
        public virtual extern bool EnableMultiSend { [DispId(8)][MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)][MethodImpl(MethodImplOptions.InternalCall)][param: In] set; }


        [DispId(9)]
        public virtual extern int AllocatedBytes { [DispId(9)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool WeakRegister([MarshalAs(UnmanagedType.BStr)][In] string ModuleName);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void RegisterUnique([MarshalAs(UnmanagedType.BStr)][In] string BaseName);
    }
}
