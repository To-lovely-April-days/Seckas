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
    [Guid("63EFCA9E-4D3C-4FEB-8DFB-82E292EFFFFE")]
    [ComImport]
    public interface ISILASMessage
    {
        [DispId(0)]
        [IndexerName("Items")]
        object this[[MarshalAs(UnmanagedType.BStr)][In] string Key]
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
        void AddValue([MarshalAs(UnmanagedType.BStr)][In] string Key, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(2)]
        object Values { [TypeLibFunc(256)][DispId(2)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2)][TypeLibFunc(256)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Struct)][param: In] set; }


        [DispId(3)]
        int ValueCount { [DispId(3)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(4)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool ValueExists([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(5)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        int IndexOfValue([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(6)]
        object DefaultValue { [DispId(6)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Struct)] get; }


        [DispId(7)]
        string ValueKeys { [DispId(7)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(8)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object RemoveValue([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(9)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Struct)]
        object GetValueInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.Struct)][Optional] object DefaultValue);


        [DispId(10)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void PutValueInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.Struct)][In] object Value);


        [DispId(11)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void ClearValues();


        [DispId(12)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        SILASMessage AddMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(13)]
        SILASMessage Messages { [TypeLibFunc(256)][DispId(13)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [DispId(13)][TypeLibFunc(256)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(14)]
        int MessageCount { [DispId(14)][MethodImpl(MethodImplOptions.InternalCall)] get; }


        [DispId(15)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool MessageExists([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(16)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        int IndexOfMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(17)]
        string MessageKeys { [DispId(17)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(18)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        SILASMessage RemoveMessage([MarshalAs(UnmanagedType.BStr)][In] string Key);


        [DispId(19)]
        SILASMessage MessageInPath { [DispId(19)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.Interface)] get; [DispId(19)][MethodImpl(MethodImplOptions.InternalCall)][param: MarshalAs(UnmanagedType.Interface)][param: In] set; }


        [DispId(20)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void ClearMessages();


        [DispId(21)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.Interface)]
        SILASMessage CreateCopy();


        [DispId(22)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        void MergeWith([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(23)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        bool EqualsMessage([MarshalAs(UnmanagedType.Interface)][In] SILASMessage SILASMessage);


        [DispId(24)]
        string Strings { [DispId(24)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(25)]
        string DefaultString { [DispId(25)][MethodImpl(MethodImplOptions.InternalCall)][return: MarshalAs(UnmanagedType.BStr)] get; }


        [DispId(26)]
        [MethodImpl(MethodImplOptions.InternalCall)]
        [return: MarshalAs(UnmanagedType.BStr)]
        string GetStringInPath([MarshalAs(UnmanagedType.BStr)][In] string Path, [MarshalAs(UnmanagedType.BStr)][In] string DefaultValue);
    }
}
