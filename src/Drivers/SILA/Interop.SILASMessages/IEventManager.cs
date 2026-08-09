using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [Guid("6448C0DF-F0BE-4D7A-B975-7CFF17D0B544")]
    [TypeLibType(4160)]
    [ComImport]
    public interface IEventManager
    {
        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool AddListener([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string EventName, [MarshalAs(UnmanagedType.IDispatch)][In] object Callee);


        [DispId(1)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void Notify([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.Struct)][In] object SILASMessage);


        [DispId(2)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void RemoveListener([In] int Index);


        [DispId(3)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        int IndexOf([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string EventName, [MarshalAs(UnmanagedType.IDispatch)][In] object Callee);


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool IsListening([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);
    }
}
