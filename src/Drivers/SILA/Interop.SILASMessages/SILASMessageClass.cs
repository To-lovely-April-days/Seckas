using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [TypeLibType(2)]
    //[ClassInterface(0)]
    [Guid("0DCA66BC-3EEA-4B02-8CAB-4486FE1BE34C")]
    [ComImport]
    public class SILASMessageClass : ISILASMessage, SILASMessage
    {

        //[MethodImpl(MethodImplOptions.InternalCall)]
        //public extern SILASMessageClass();


        [DispId(0)]
        [IndexerName("Items")]
        public virtual extern object this[[MarshalAs(UnmanagedType.BStr)][In] string Key]
        {
            [DispId(0)]
            [MethodImpl(MethodImplOptions.InternalCall)]
            [return: MarshalAs(UnmanagedType.Struct)]
            get;
            [DispId(0)]
            [MethodImpl(MethodImplOptions.InternalCall)]
            [param: MarshalAs(UnmanagedType.Struct)]
            [param: In]
            set;
        }


        [DispId(1)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void AddValue([MarshalAs(UnmanagedType.BStr)][In] string Key, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(2)]
        public virtual extern object Values { [DispId(2)][TypeLibFunc(256)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(256)][DispId(2)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Struct)][param: In] set; }


        [DispId(3)]
        public virtual extern int ValueCount { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool ValueExists([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern int IndexOfValue([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(6)]
        public virtual extern object DefaultValue { [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Struct)] get; }


        [DispId(7)]
        public virtual extern string ValueKeys { [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        public virtual extern object RemoveValue([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(9)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        public virtual extern object GetValueInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.Struct)][Optional] object DefaultValue);


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void PutValueInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void ClearValues();


        [DispId(12)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        public virtual extern SILASMessage AddMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(13)]
        public virtual extern SILASMessage Messages { [TypeLibFunc(256)][DispId(13)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [TypeLibFunc(256)][DispId(13)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(14)]
        public virtual extern int MessageCount { [DispId(14)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(15)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool MessageExists([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(16)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern int IndexOfMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(17)]
        public virtual extern string MessageKeys { [DispId(17)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(18)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        public virtual extern SILASMessage RemoveMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(19)]
        public virtual extern SILASMessage MessageInPath { [DispId(19)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [DispId(19)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(20)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void ClearMessages();


        [DispId(21)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        public virtual extern SILASMessage CreateCopy();


        [DispId(22)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern void MergeWith([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(23)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        public virtual extern bool EqualsMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(24)]
        public virtual extern string Strings { [DispId(24)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(25)]
        public virtual extern string DefaultString { [DispId(25)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(26)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.BStr)]
        public virtual extern string GetStringInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.BStr)][In] string DefaultValue);
    }
}
