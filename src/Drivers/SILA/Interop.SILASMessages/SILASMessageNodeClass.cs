using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Interop.SILASMessages
{
    [TypeLibType(2)]
    //[ClassInterface(0)]
    [Guid("55633D37-F054-42B6-8131-DF0B3FBA4823")]
    [ComImport]
    public class SILASMessageNodeClass : ISILASMessageNode, SILASMessageNode
    {
        // Token: 0x06000063 RID: 99
        //[MethodImpl(MethodImplOptions.InternalCall)]
        //public extern SILASMessageNodeClass();


        [DispId(1)]
        public virtual extern string ModuleName { [DispId(1)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(2)]
        public virtual extern IEventManager Events { [DispId(2)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(3)]
        public virtual extern IRegistryUtility RegistryUtility { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; }


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddTranslation([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName, [MarshalAs(UnmanagedType.BStr)][In] string ToType, [MarshalAs(UnmanagedType.BStr)][In] string FromName, [MarshalAs(UnmanagedType.BStr)][In] string FromType, [MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddOutgoingMessage([MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(6)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddIncomingMessage([MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(7)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddMessageToSelf([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string MessageType);


        [DispId(8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool RemoveTranslation([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(9)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void IgnoreMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void RequestMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool WaitForMessage([MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [In] int Timeout, [MarshalAs(UnmanagedType.Interface)] out SILASMessage SILASMessage);


        [DispId(12)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void SendMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName);


        [DispId(13)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void SendReply([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.Interface)][In] SILASMessage ReplyToMessage);


        [DispId(14)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool SendExpect([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage, [MarshalAs(UnmanagedType.BStr)][In] string TranslationName, [MarshalAs(UnmanagedType.BStr)][In] string ToName, [MarshalAs(UnmanagedType.BStr)][In] string ReplyTranslationName, [In] int Timeout, [MarshalAs(UnmanagedType.Interface)] out SILASMessage ReplySILASMessage);


        [DispId(15)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void Sleep([In] int Time);


        [DispId(16)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool TranslationExists([MarshalAs(UnmanagedType.BStr)][In] string TranslationName);


        [DispId(17)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        public virtual extern SILASMessage LoadMessage([MarshalAs(UnmanagedType.Struct)][In] object Message);


        [DispId(18)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        public virtual extern object SaveMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage Message);


        [DispId(19)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void SendMessagePure([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(20)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        public virtual extern SILASMessage LoadMessageFromFile([MarshalAs(UnmanagedType.BStr)][In] string Filename);


        [DispId(21)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        public virtual extern object SaveMessageToFile([MarshalAs(UnmanagedType.Interface)][In] SILASMessage Message, [MarshalAs(UnmanagedType.BStr)][In] string Filename);
    }
}
