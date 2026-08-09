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
    [Guid("BA67AD28-FDD4-46A6-BD97-101BD5F7AFD8")]
    [ComImport]
    public interface ISILASMessageNode
    {
        [DispId(1)]
        string ModuleName { [DispId(1)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(2)]
        IEventManager Events { [DispId(2)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(3)]
        IRegistryUtility RegistryUtility { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void AddTranslation([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName, [MarshalAs(UnmanagedType.BStr)][In] string ToType, [MarshalAs(UnmanagedType.BStr)][In] string FromName, [MarshalAs(UnmanagedType.BStr)][In] string FromType, [MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void AddOutgoingMessage([MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(6)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void AddIncomingMessage([MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(7)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void AddMessageToSelf([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool RemoveTranslation([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(9)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void IgnoreMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void RequestMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool WaitForMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [In] int Timeout, [MarshalAs(UnmanagedType.Interface)] out SILASMessage SILASMessage);


        [DispId(12)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void SendMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName);


        [DispId(13)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void SendReply([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.Interface)][In] SILASMessage ReplyToMessage);


        [DispId(14)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool SendExpect([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName, [MarshalAs(UnmanagedType.BStr)][In] string ReplyTranslationName, [In] int Timeout, [MarshalAs(UnmanagedType.Interface)] out SILASMessage ReplySILASMessage);


        [DispId(15)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void Sleep([In] int Time);


        [DispId(16)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool TranslationExists([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(17)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        SILASMessage LoadMessage([MarshalAs(UnmanagedType.Struct)][In] object Message);


        [DispId(18)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object SaveMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage Message);


        [DispId(19)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void SendMessagePure([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(20)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        SILASMessage LoadMessageFromFile([MarshalAs(UnmanagedType.BStr)][In] string Filename);


        [DispId(21)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object SaveMessageToFile([MarshalAs(UnmanagedType.Interface)][In] SILASMessage Message, [MarshalAs(UnmanagedType.BStr)][In] string Filename);
    }
}
