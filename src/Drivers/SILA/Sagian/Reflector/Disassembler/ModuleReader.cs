 
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;

namespace Reflector.Disassembler
{
  public sealed class ModuleReader
  {
    private ModuleReader.MetaData metaData;
    private OpCode[] multiByteOpCodes;
    private ModuleReader.BinaryReader reader;
    private OpCode[] singleByteOpCodes;

    public ModuleReader(Module moduleInstance, IAssemblyProvider assemblyProvider)
    {
      this.reader = (ModuleReader.BinaryReader) null;
      this.metaData = (ModuleReader.MetaData) null;
      this.singleByteOpCodes = new OpCode[256];
      this.multiByteOpCodes = new OpCode[256];
      this.reader = moduleInstance != null ? new ModuleReader.BinaryReader(moduleInstance.FullyQualifiedName) : throw new ArgumentNullException(nameof (moduleInstance));
      this.metaData = new ModuleReader.MetaData(this.reader, moduleInstance, assemblyProvider);
      foreach (FieldInfo field in typeof (OpCodes).GetFields())
      {
        if (field.FieldType == typeof (OpCode))
        {
          OpCode opCode = (OpCode) field.GetValue((object) null);
          ushort index = (ushort) opCode.Value;
          if (index < (ushort) 256)
          {
            this.singleByteOpCodes[(int) index] = opCode;
          }
          else
          {
            if (((int) index & 65280) != 65024)
              throw new ModuleReaderException("Invalid OpCode.");
            this.multiByteOpCodes[(int) index & (int) byte.MaxValue] = opCode;
          }
        }
      }
    }

    private Instruction DecodeInstruction(
      ModuleReader.BinaryReader reader,
      MethodBase methodBase)
    {
      int position1 = reader.Position;
      OpCode nop = OpCodes.Nop;
      object operand = (object) null;
      byte[] operandData = (byte[]) null;
      ushort index1 = (ushort) reader.ReadByte();
      OpCode code;
      if (index1 != (ushort) 254)
      {
        code = this.singleByteOpCodes[(int) index1];
      }
      else
      {
        ushort index2 = (ushort) reader.ReadByte();
        code = this.multiByteOpCodes[(int) index2];
        index1 = (ushort) ((uint) index2 | 65024U);
      }
      int position2 = reader.Position;
      switch (code.OperandType)
      {
        case OperandType.InlineBrTarget:
          int num1 = reader.ReadInt32();
          operand = (object) (reader.Position + num1);
          goto case OperandType.InlineNone;
        case OperandType.InlineField:
        case OperandType.InlineMethod:
        case OperandType.InlineSig:
        case OperandType.InlineTok:
        case OperandType.InlineType:
          operand = (object) reader.ReadInt32();
          goto case OperandType.InlineNone;
        case OperandType.InlineI:
          operand = (object) reader.ReadInt32();
          goto case OperandType.InlineNone;
        case OperandType.InlineI8:
          operand = (object) reader.ReadInt64();
          goto case OperandType.InlineNone;
        case OperandType.InlineNone:
          int count = reader.Position - position2;
          if (count != 0)
          {
            reader.Position -= count;
            operandData = reader.ReadBytes(count);
          }
          if (index1 == (ushort) 65033 || index1 == (ushort) 65034 || index1 == (ushort) 14 || index1 == (ushort) 15 || index1 == (ushort) 65035 || index1 == (ushort) 16)
          {
            int int32 = Convert.ToInt32(operand);
            if (!methodBase.IsStatic && int32 == 0)
            {
              operand = (object) new ModuleReader.ThisParameterInfo(methodBase.DeclaringType);
            }
            else
            {
              if (!methodBase.IsStatic)
                --int32;
              ParameterInfo[] parameters = methodBase.GetParameters();
              if (int32 < 0 || parameters != null && int32 >= parameters.Length)
                throw new ModuleReaderException("Argument index out of range.");
              operand = (object) parameters[int32];
            }
          }
          return new Instruction(this, position1, code, operand, operandData);
        case OperandType.InlinePhi:
          throw new ModuleReaderException("Unknown operand type 'InlinePhi'.");
        case OperandType.InlineR:
          operand = (object) reader.ReadDouble();
          goto case OperandType.InlineNone;
        case OperandType.InlineString:
          operand = (object) this.metaData.GetUserString(reader.ReadInt32() & 16777215);
          goto case OperandType.InlineNone;
        case OperandType.InlineSwitch:
          int length = reader.ReadInt32();
          int[] numArray1 = new int[length];
          for (int index3 = 0; index3 < length; ++index3)
            numArray1[index3] = reader.ReadInt32();
          int[] numArray2 = new int[length];
          for (int index4 = 0; index4 < length; ++index4)
            numArray2[index4] = reader.Position + numArray1[index4];
          operand = (object) numArray2;
          goto case OperandType.InlineNone;
        case OperandType.InlineVar:
          operand = (object) reader.ReadUInt16();
          goto case OperandType.InlineNone;
        case OperandType.ShortInlineBrTarget:
          sbyte num2 = reader.ReadSByte();
          operand = (object) (reader.Position + (int) num2);
          goto case OperandType.InlineNone;
        case OperandType.ShortInlineI:
          operand = (object) reader.ReadSByte();
          goto case OperandType.InlineNone;
        case OperandType.ShortInlineR:
          operand = (object) reader.ReadSingle();
          goto case OperandType.InlineNone;
        case OperandType.ShortInlineVar:
          operand = (object) reader.ReadByte();
          goto case OperandType.InlineNone;
        default:
          throw new ModuleReaderException("Unknown operand type.");
      }
    }

    internal Type[] DecodeLocalVariableSignature(int token) => this.metaData.DecodeLocalVariableSignature(token);

    public MethodBody GetMethodBody(MethodBase methodBase)
    {
      if (this.metaData == null)
        throw new ArgumentNullException("metaData");
      if (this.reader == null)
        throw new NullReferenceException("reader");
      switch (methodBase.GetMethodImplementationFlags() & MethodImplAttributes.CodeTypeMask)
      {
        case MethodImplAttributes.Native:
        case MethodImplAttributes.OPTIL:
        case MethodImplAttributes.CodeTypeMask:
          return (MethodBody) null;
        default:
          uint methodRva = this.metaData.GetMethodRva(methodBase);
          if (methodRva == 0U)
            return (MethodBody) null;
          ModuleReader.MethodBodyReader methodBodyReader = this.metaData.GetMethodBodyReader(methodRva);
          IList list = (IList) new ArrayList();
          if (methodBodyReader.Code.Length != 0)
          {
            ModuleReader.BinaryReader reader = new ModuleReader.BinaryReader(methodBodyReader.Code);
            while (reader.Position < reader.Length)
              list.Add((object) this.DecodeInstruction(reader, methodBase));
          }
          ExceptionHandler[] exceptions = (ExceptionHandler[]) null;
          ModuleReader.Clause[] clauses = methodBodyReader.Clauses;
          if (clauses != null)
          {
            exceptions = new ExceptionHandler[clauses.Length];
            for (int index = 0; index < clauses.Length; ++index)
            {
              exceptions[index] = (ExceptionHandler) null;
              int tryOffset = clauses[index].TryOffset;
              int tryLength = clauses[index].TryLength;
              int handlerOffset = clauses[index].HandlerOffset;
              int handlerLength = clauses[index].HandlerLength;
              switch (clauses[index].Flags & 7)
              {
                case 0:
                  exceptions[index] = new ExceptionHandler(ExceptionHandlerType.Catch, tryOffset, tryLength, handlerOffset, handlerLength, this.metaData.GetType(clauses[index].Value));
                  break;
                case 1:
                  exceptions[index] = new ExceptionHandler(ExceptionHandlerType.Filter, tryOffset, tryLength, handlerOffset, handlerLength, clauses[index].Value);
                  break;
                case 2:
                  exceptions[index] = new ExceptionHandler(ExceptionHandlerType.Finally, tryOffset, tryLength, handlerOffset, handlerLength);
                  break;
                case 4:
                  exceptions[index] = new ExceptionHandler(ExceptionHandlerType.Fault, tryOffset, tryLength, handlerOffset, handlerLength);
                  break;
                default:
                  throw new ModuleReaderException("Unknown exception handler type.");
              }
            }
          }
          Instruction[] instructions = new Instruction[list.Count];
          list.CopyTo((Array) instructions, 0);
          return new MethodBody(this, methodBodyReader.Code.Length, (int) methodBodyReader.MaxStack, methodBodyReader.LocalVarSigToken, exceptions, instructions);
      }
    }

    public AssemblyName[] GetReferencedAssemblies()
    {
      ModuleReader.AssemblyReferenceRow[] assemblyReference1 = this.metaData.Tables.AssemblyReference;
      AssemblyName[] referencedAssemblies = new AssemblyName[assemblyReference1.Length];
      for (int index = 0; index < assemblyReference1.Length; ++index)
      {
        AssemblyName assemblyReference2 = this.metaData.GetAssemblyReference(587202560 | index + 1);
        referencedAssemblies[index] = assemblyReference2;
      }
      return referencedAssemblies;
    }

    public MemberInfo[] GetReferencedMembers()
    {
      ArrayList arrayList = new ArrayList();
      for (int index = 0; index < this.metaData.Tables.MemberReference.Length; ++index)
      {
        try
        {
          MemberInfo memberInfo = this.metaData.ResolveToken(167772160 | index + 1);
          arrayList.Add((object) memberInfo);
        }
        catch (FileNotFoundException ex)
        {
        }
        catch (TypeLoadException ex)
        {
        }
        catch (ModuleReaderException ex)
        {
        }
      }
      for (int index = 0; index < this.metaData.Tables.TypeReference.Length; ++index)
      {
        try
        {
          MemberInfo memberInfo = this.metaData.ResolveToken(16777216 | index + 1);
          arrayList.Add((object) memberInfo);
        }
        catch (FileNotFoundException ex)
        {
        }
        catch (TypeLoadException ex)
        {
        }
        catch (ModuleReaderException ex)
        {
        }
      }
      MemberInfo[] referencedMembers = new MemberInfo[arrayList.Count];
      arrayList.CopyTo((Array) referencedMembers, 0);
      return referencedMembers;
    }

    public string[] GetReferencedModules()
    {
      ModuleReader.ModuleReferenceRow[] moduleReference = this.metaData.Tables.ModuleReference;
      ModuleReader.FileRow[] file = this.metaData.Tables.File;
      ArrayList arrayList = new ArrayList();
      for (int index1 = 0; index1 < moduleReference.Length; ++index1)
      {
        string str = this.metaData.GetString(moduleReference[index1].Name);
        arrayList.Add((object) str);
        for (int index2 = 0; index2 < file.Length; ++index2)
        {
          if (file[index2].Flags == 0U && this.metaData.GetString(file[index2].Name).ToLower(CultureInfo.InvariantCulture) == str.ToLower(CultureInfo.InvariantCulture))
            arrayList.Remove((object) str);
        }
      }
      string[] referencedModules = new string[arrayList.Count];
      arrayList.CopyTo((Array) referencedModules, 0);
      return referencedModules;
    }

    internal object ResolveToken(int token) => (object) this.metaData.ResolveToken(token);

    public Module Module => this.metaData.Module;

    private struct AssemblyReferenceRow
    {
      public ushort MajorVersion;
      public ushort MinorVersion;
      public ushort BuildNumber;
      public ushort RevisionNumber;
      public uint Flags;
      public int PublicKeyOrToken;
      public int Name;
      public int Culture;
      public int HashValue;

      public AssemblyReferenceRow(ModuleReader.ITableReader reader)
      {
        this.MajorVersion = reader.ReadUInt16();
        this.MinorVersion = reader.ReadUInt16();
        this.BuildNumber = reader.ReadUInt16();
        this.RevisionNumber = reader.ReadUInt16();
        this.Flags = reader.ReadUInt32();
        this.PublicKeyOrToken = reader.ReadByteArray();
        this.Name = reader.ReadString();
        this.Culture = reader.ReadString();
        this.HashValue = reader.ReadByteArray();
      }
    }

    private sealed class BinaryReader
    {
      private byte[] buffer;
      private int position;

      public BinaryReader(string fileName)
      {
        Stream stream = (Stream) new FileStream(fileName, FileMode.Open, FileAccess.Read);
        this.position = 0;
                //this.buffer = new byte[(IntPtr) (uint) stream.Length];
                this.buffer = new byte[(uint)stream.Length];
                stream.Read(this.buffer, 0, (int) stream.Length);
        stream.Close();
      }

      public BinaryReader(byte[] buffer)
      {
        this.position = 0;
        this.buffer = buffer;
      }

      public bool ReadBoolean() => this.buffer[this.position++] != (byte) 0;

      public byte ReadByte() => this.buffer[this.position++];

      public byte[] ReadBytes(int count)
      {
        byte[] destinationArray = new byte[count];
        Array.Copy((Array) this.buffer, this.position, (Array) destinationArray, 0, count);
        this.position += count;
        return destinationArray;
      }

      public char ReadChar() => (char) this.ReadUInt16();

      public double ReadDouble()
      {
        MemoryStream input = new MemoryStream(this.ReadBytes(8));
        System.IO.BinaryReader binaryReader = new System.IO.BinaryReader((Stream) input);
        double num = binaryReader.ReadDouble();
        binaryReader.Close();
        input.Close();
        return num;
      }

      public short ReadInt16() => (short) ((int) this.buffer[this.position++] | (int) this.buffer[this.position++] << 8);

      public int ReadInt32() => (int) this.buffer[this.position++] | (int) this.buffer[this.position++] << 8 | (int) this.buffer[this.position++] << 16 | (int) this.buffer[this.position++] << 24;

      public long ReadInt64() => (long) this.ReadUInt64();

      public sbyte ReadSByte() => (sbyte) this.buffer[this.position++];

      public float ReadSingle()
      {
        MemoryStream input = new MemoryStream(this.ReadBytes(4));
        System.IO.BinaryReader binaryReader = new System.IO.BinaryReader((Stream) input);
        float num = binaryReader.ReadSingle();
        binaryReader.Close();
        input.Close();
        return num;
      }

      public string ReadStringUtf8()
      {
        int position = this.position;
        int length = 0;
        while (true)
        {
          byte num1 = this.buffer[this.position++];
          if (num1 != (byte) 0)
          {
            if (((int) num1 & 128) == 0)
            {
              ++length;
            }
            else
            {
              byte num2 = this.buffer[this.position++];
              if (num2 != (byte) 0)
              {
                if (((int) num1 & 32) != 0)
                {
                  byte num3 = this.buffer[this.position++];
                  if (num3 != (byte) 0)
                  {
                    uint num4;
                    if (((int) num1 & 16) == 0)
                    {
                      num4 = (uint) (((int) num1 & 15) << 12 | ((int) num2 & 63) << 6 | (int) num3 & 63);
                    }
                    else
                    {
                      byte num5 = this.buffer[this.position++];
                      if (num5 != (byte) 0)
                        num4 = (uint) (((int) num1 & 7) << 18 | ((int) num2 & 63) << 12 | ((int) num3 & 63) << 6 | (int) num5 & 63);
                      else
                        break;
                    }
                    if (((int) num4 & -65536) != 0)
                      ++length;
                  }
                  else
                    goto label_15;
                }
                ++length;
              }
              else
                goto label_15;
            }
          }
          else
            goto label_15;
        }
        ++length;
label_15:
        this.position = position;
        int num6 = 0;
        char[] chArray1 = new char[length];
        byte num7;
        byte num8;
        byte num9;
        while (true)
        {
          num7 = this.buffer[this.position++];
          if (num7 != (byte) 0)
          {
            if (((int) num7 & 128) == 0)
            {
              chArray1[num6++] = (char) num7;
            }
            else
            {
              num8 = this.buffer[this.position++];
              if (num8 != (byte) 0)
              {
                char ch;
                if (((int) num7 & 32) == 0)
                {
                  ch = (char) (((int) num7 & 31) << 6 | (int) num8 & 63);
                }
                else
                {
                  num9 = this.buffer[this.position++];
                  if (num9 != (byte) 0)
                  {
                    uint num10;
                    if (((int) num7 & 16) == 0)
                    {
                      num10 = (uint) (((int) num7 & 15) << 12 | ((int) num8 & 63) << 6 | (int) num9 & 63);
                    }
                    else
                    {
                      byte num11 = this.buffer[this.position++];
                      if (num11 != (byte) 0)
                        num10 = (uint) (((int) num7 & 7) << 18 | ((int) num8 & 63) << 12 | ((int) num9 & 63) << 6 | (int) num11 & 63);
                      else
                        goto label_28;
                    }
                    if (((int) num10 & -65536) == 0)
                    {
                      ch = (char) num10;
                    }
                    else
                    {
                      chArray1[num6++] = (char) (num10 >> 10 | 55296U);
                      ch = (char) ((int) num10 & 1023 | 56320);
                    }
                  }
                  else
                    goto label_24;
                }
                chArray1[num6++] = ch;
              }
              else
                break;
            }
          }
          else
            goto label_34;
        }
        char[] chArray2 = chArray1;
        int index1 = num6;
        int num12 = index1 + 1;
        int num13 = (int) num7;
        chArray2[index1] = (char) num13;
        goto label_34;
label_24:
        char[] chArray3 = chArray1;
        int index2 = num6;
        num12 = index2 + 1;
        int num14 = (int) (ushort) ((uint) num7 << 8 | (uint) num8);
        chArray3[index2] = (char) num14;
        goto label_34;
label_28:
        char[] chArray4 = chArray1;
        int index3 = num6;
        int num15 = index3 + 1;
        int num16 = (int) (ushort) ((uint) num7 << 8 | (uint) num8);
        chArray4[index3] = (char) num16;
        char[] chArray5 = chArray1;
        int index4 = num15;
        num12 = index4 + 1;
        int num17 = (int) num9;
        chArray5[index4] = (char) num17;
label_34:
        return new string(chArray1);
      }

      public ushort ReadUInt16() => (ushort) ((int) this.buffer[this.position++] | (int) this.buffer[this.position++] << 8);

      public uint ReadUInt32() => (uint) ((int) this.buffer[this.position++] | (int) this.buffer[this.position++] << 8 | (int) this.buffer[this.position++] << 16 | (int) this.buffer[this.position++] << 24);

      public ulong ReadUInt64() => (ulong) this.ReadUInt32() | (ulong) this.ReadUInt32() << 32;

      public int Length => this.buffer.Length;

      public int Position
      {
        get => this.position;
        set => this.position = value;
      }
    }

    private struct Clause
    {
      public int Flags;
      public int TryOffset;
      public int TryLength;
      public int HandlerOffset;
      public int HandlerLength;
      public int Value;
    }

    private struct FieldPointerRow
    {
      public int Field;

      public FieldPointerRow(ModuleReader.ITableReader reader) => this.Field = reader.ReadToken(4);
    }

    private struct FieldRow
    {
      public ushort Flags;
      public int Name;
      public int Signature;

      public FieldRow(ModuleReader.ITableReader reader)
      {
        this.Flags = reader.ReadUInt16();
        this.Name = reader.ReadString();
        this.Signature = reader.ReadByteArray();
      }
    }

    private struct FileRow
    {
      public uint Flags;
      public int Name;
      public int HashValue;

      public FileRow(ModuleReader.ITableReader reader)
      {
        this.Flags = reader.ReadUInt32();
        this.Name = reader.ReadString();
        this.HashValue = reader.ReadByteArray();
      }
    }

    private interface ITableReader
    {
      int ReadByteArray();

      int ReadCodedToken(int type);

      int ReadGuid();

      int ReadString();

      int ReadToken(int type);

      ushort ReadUInt16();

      uint ReadUInt32();
    }

    private struct MemberReferenceRow
    {
      public int DeclaringType;
      public int Name;
      public int Signature;

      public MemberReferenceRow(ModuleReader.ITableReader reader)
      {
        this.DeclaringType = reader.ReadCodedToken(71);
        this.Name = reader.ReadString();
        this.Signature = reader.ReadByteArray();
      }
    }

    private sealed class MetaData
    {
      private IAssemblyProvider assemblyProvider;
      private Assembly[] assemblyReferenceTable;
      private ModuleReader.MetaData.StreamHeader blobHeap;
      private bool debugTokenEncoding;
      private FieldInfo[] fieldDeclarationTable;
      private ModuleReader.MetaData.StreamHeader guidHeap;
      private int metaDataOffset;
      private IDictionary methodBaseToMethodDef;
      private MethodBase[] methodDeclarationTable;
      private Module module;
      private int[] nestedTypeToEnclosingType;
      private ModuleReader.BinaryReader reader;
      private ModuleReader.MetaData.SectionHeaderTable sections;
      private ModuleReader.MetaData.StreamHeader stringHeap;
      private ModuleReader.TableManager tables;
      private Type[] typeDeclarationTable;
      private IDictionary typeNameDictionary;
      private Type[] typeReferenceTable;
      private Type[] typeSpecificationTable;
      private ModuleReader.MetaData.StreamHeader userStringHeap;

      public MetaData(
        ModuleReader.BinaryReader reader,
        Module moduleInstance,
        IAssemblyProvider assemblyProvider)
      {
        this.debugTokenEncoding = false;
        this.tables = (ModuleReader.TableManager) null;
        this.methodBaseToMethodDef = (IDictionary) new Hashtable();
        this.typeNameDictionary = (IDictionary) null;
        this.nestedTypeToEnclosingType = (int[]) null;
        this.typeDeclarationTable = (Type[]) null;
        this.typeReferenceTable = (Type[]) null;
        this.typeSpecificationTable = (Type[]) null;
        this.methodDeclarationTable = (MethodBase[]) null;
        this.fieldDeclarationTable = (FieldInfo[]) null;
        this.assemblyReferenceTable = (Assembly[]) null;
        this.reader = reader;
        this.module = moduleInstance;
        this.assemblyProvider = assemblyProvider;
        ModuleReader.MetaData.DosHeader dosHeader = new ModuleReader.MetaData.DosHeader(reader);
        ModuleReader.MetaData.CoffHeader coffHeader = new ModuleReader.MetaData.CoffHeader(reader);
        ModuleReader.MetaData.PeHeader peHeader = new ModuleReader.MetaData.PeHeader(reader);
        ModuleReader.MetaData.OptionalNtHeader optionalNtHeader = new ModuleReader.MetaData.OptionalNtHeader(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory1 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory2 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory3 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory4 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory5 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory6 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory7 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory8 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory9 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory10 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory11 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory12 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory13 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory14 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory15 = new ModuleReader.MetaData.DataDirectory(reader);
        ModuleReader.MetaData.DataDirectory dataDirectory16 = new ModuleReader.MetaData.DataDirectory(reader);
        for (int index = 0; (long) index < (long) (optionalNtHeader.NumberOfDataDirectories - 16U); ++index)
        {
          ModuleReader.MetaData.DataDirectory dataDirectory17 = new ModuleReader.MetaData.DataDirectory(reader);
        }
        this.sections = new ModuleReader.MetaData.SectionHeaderTable();
        for (int index = 0; index < (int) coffHeader.NumberOfSections; ++index)
        {
          ModuleReader.MetaData.SectionHeader sectionHeader = new ModuleReader.MetaData.SectionHeader(reader);
          this.sections[sectionHeader.Name] = sectionHeader;
        }
        reader.Position = this.sections.RvaToVa(dataDirectory15.Rva);
        ModuleReader.MetaData.CliHeader cliHeader = new ModuleReader.MetaData.CliHeader(reader);
        this.metaDataOffset = cliHeader.MetaData.Size == 0 ? -1 : this.sections.RvaToVa(cliHeader.MetaData.Rva);
        this.reader.Position = this.metaDataOffset;
        foreach (ModuleReader.MetaData.StreamHeader streamHeader in new ModuleReader.MetaData.MetaDataHeader(reader).StreamHeaders)
        {
          string name;
          if ((name = streamHeader.Name) != null)
          {
            string str = string.IsInterned(name);
            if (str != "#-" && str != "#~")
            {
              if (!(str == "#Strings"))
              {
                if (!(str == "#US"))
                {
                  if (!(str == "#GUID"))
                  {
                    if (str == "#Blob")
                    {
                      this.blobHeap = this.blobHeap == null ? streamHeader : throw new ModuleReaderException("Multiple #Blob heaps.");
                      continue;
                    }
                  }
                  else
                  {
                    this.guidHeap = this.guidHeap == null ? streamHeader : throw new ModuleReaderException("Multiple #GUID heaps.");
                    continue;
                  }
                }
                else
                {
                  this.userStringHeap = this.userStringHeap == null ? streamHeader : throw new ModuleReaderException("Multiple #US heaps.");
                  continue;
                }
              }
              else
              {
                this.stringHeap = this.stringHeap == null ? streamHeader : throw new ModuleReaderException("Multiple #Strings heaps.");
                continue;
              }
            }
            else
            {
              if (this.tables != null)
                throw new ModuleReaderException("Multiple table heaps.");
              reader.Position = this.metaDataOffset + streamHeader.Offset;
              this.tables = new ModuleReader.TableManager(reader);
              this.debugTokenEncoding = streamHeader.Name == "#-";
              continue;
            }
          }
          throw new ModuleReaderException("Invalid meta-data stream.");
        }
      }

      private bool CheckFieldInfoSignature(FieldInfo fieldInfo, ModuleReader.BinaryReader reader)
      {
        Type type = this.DecodeInt32(reader) == 6 ? this.DecodeTypeSignature(reader) : throw new ModuleReaderException("Invalid field signature.");
        if (type == null)
          throw new ModuleReaderException("Invalid field signature.");
        return type == fieldInfo.FieldType;
      }

      private bool CheckMemberInfoSignature(MemberInfo memberInfo, byte[] signature)
      {
        bool flag = false;
        ModuleReader.BinaryReader reader = new ModuleReader.BinaryReader(signature);
        if (memberInfo is FieldInfo fieldInfo)
          flag = this.CheckFieldInfoSignature(fieldInfo, reader);
        if (memberInfo is MethodBase methodBase)
          flag = this.CheckMethodBaseSignature(methodBase, reader);
        return flag;
      }

      private bool CheckMethodBaseSignature(MethodBase methodBase, ModuleReader.BinaryReader reader)
      {
        byte num1 = reader.ReadByte();
        int num2 = this.DecodeInt32(reader);
        ParameterInfo[] parameterInfoArray = (ParameterInfo[]) null;
        if (methodBase != null)
        {
          int num3 = (int) num1 & 240;
          int num4 = (int) num1 & 15;
          if (num4 > 5)
            throw new ModuleReaderException("Invalid method signature.");
          CallingConventions callingConvention = methodBase.CallingConvention;
          if (num3 == 64 && (callingConvention & CallingConventions.ExplicitThis) == (CallingConventions) 0 || num3 == 32 && (callingConvention & CallingConventions.HasThis) == (CallingConventions) 0 || num4 == 5 && (callingConvention & CallingConventions.Any) != CallingConventions.VarArgs || num4 == 0 && (callingConvention & CallingConventions.Any) != CallingConventions.Standard)
            return false;
          parameterInfoArray = methodBase.GetParameters();
          if (num2 != parameterInfoArray.Length)
            return false;
        }
        Type t2_1 = this.DecodeTypeSignature(reader);
        if (methodBase is MethodInfo methodInfo && !ModuleReader.MetaData.TypeInformation.Compare(methodInfo.ReturnType, t2_1))
          return false;
        for (int index = 0; index < num2; ++index)
        {
          if (parameterInfoArray != null)
          {
            Type t2_2 = this.DecodeTypeSignature(reader);
            if (!ModuleReader.MetaData.TypeInformation.Compare(parameterInfoArray[index].ParameterType, t2_2))
              return false;
          }
        }
        return true;
      }

      private int DecodeInt32(ModuleReader.BinaryReader reader)
      {
        int num = (int) reader.ReadByte();
        if ((num & 128) == 0)
          return num;
        return (num & 192) == 128 ? (num & 63) << 8 | (int) reader.ReadByte() : (num & 63) << 24 | (int) reader.ReadByte() << 16 | (int) reader.ReadByte() << 8 | (int) reader.ReadByte();
      }

      public Type[] DecodeLocalVariableSignature(int token)
      {
        if (token == 0)
          return new Type[0];
        if (token >> 24 != 17)
          throw new ModuleReaderException("Invalid signature token.");
        ModuleReader.BinaryReader reader = new ModuleReader.BinaryReader(this.GetByteArray(this.tables.Signature[(token & 16777215) - 1].Signature));
        int length = this.DecodeInt32(reader) == 7 ? this.DecodeInt32(reader) : throw new ModuleReaderException("Invalid local variable signature.");
        Type[] typeArray = new Type[length];
        for (int index = 0; index < length; ++index)
          typeArray[index] = this.DecodeTypeSignature(reader);
        return typeArray;
      }

      private int DecodeSignatureToken(ModuleReader.BinaryReader reader)
      {
        int num1 = this.DecodeInt32(reader);
        int[] numArray = ModuleReader.TableType.CodedTokenList(64);
        if (numArray == null)
          return -1;
        int num2 = numArray[num1 & 3];
        int num3 = (num1 >> 2) - 1;
        return num3 < 0 ? -1 : num2 << 24 | num3 + 1;
      }

      private int DecodeToken(int token)
      {
        if (this.debugTokenEncoding)
        {
          if (token == -1)
            return -1;
          int num = token >> 24;
          int index = (token & 16777215) - 1;
          if (index == -1)
            return -1;
          switch (num)
          {
            case 4:
              return this.tables.FieldPointer.Length == 0 ? token : this.tables.FieldPointer[index].Field;
            case 5:
              return token;
            case 6:
              return this.tables.MethodPointer.Length == 0 ? token : this.tables.MethodPointer[index].Method;
          }
        }
        return token;
      }

      private Type DecodeTypeSignature(ModuleReader.BinaryReader reader)
      {
        switch ((ModuleReader.MetaData.ElementType) this.DecodeInt32(reader))
        {
          case ModuleReader.MetaData.ElementType.Void:
            return typeof (void);
          case ModuleReader.MetaData.ElementType.Boolean:
            return typeof (bool);
          case ModuleReader.MetaData.ElementType.Char:
            return typeof (char);
          case ModuleReader.MetaData.ElementType.Int8:
            return typeof (sbyte);
          case ModuleReader.MetaData.ElementType.UInt8:
            return typeof (byte);
          case ModuleReader.MetaData.ElementType.Int16:
            return typeof (short);
          case ModuleReader.MetaData.ElementType.UInt16:
            return typeof (ushort);
          case ModuleReader.MetaData.ElementType.Int32:
            return typeof (int);
          case ModuleReader.MetaData.ElementType.UInt32:
            return typeof (uint);
          case ModuleReader.MetaData.ElementType.Int64:
            return typeof (long);
          case ModuleReader.MetaData.ElementType.UInt64:
            return typeof (ulong);
          case ModuleReader.MetaData.ElementType.Single:
            return typeof (float);
          case ModuleReader.MetaData.ElementType.Double:
            return typeof (double);
          case ModuleReader.MetaData.ElementType.String:
            return typeof (string);
          case ModuleReader.MetaData.ElementType.Pointer:
            Type type1 = this.DecodeTypeSignature(reader);
            if (type1 == null)
              throw new ModuleReaderException("Unable to decode type of 'Ptr' signature.");
            return type1.Assembly.GetType(type1.FullName + "*");
          case ModuleReader.MetaData.ElementType.ByReference:
            Type type2 = this.DecodeTypeSignature(reader);
            if (type2 == null)
              throw new ModuleReaderException("Unable to decode type of 'ByRef' signature.");
            return type2.Assembly.GetType(type2.FullName + "&") ?? throw new ModuleReaderException("Unable to find type of 'ByRef' signature.");
          case ModuleReader.MetaData.ElementType.ValueType:
          case ModuleReader.MetaData.ElementType.Class:
            int token = this.DecodeSignatureToken(reader);
            return token != -1 ? this.GetType(token) : throw new ModuleReaderException("Unable to decode value type or class signature.");
          case ModuleReader.MetaData.ElementType.Array:
            Type type3 = this.DecodeTypeSignature(reader);
            if (type3 == null)
              throw new ModuleReaderException("Unable to decode type of array.");
            int num = this.DecodeInt32(reader);
            int length1 = this.DecodeInt32(reader);
            int[] numArray1 = new int[length1];
            for (int index = 0; index < length1; ++index)
              numArray1[index] = this.DecodeInt32(reader);
            int length2 = this.DecodeInt32(reader);
            int[] numArray2 = new int[length2];
            for (int index = 0; index < length2; ++index)
              numArray2[index] = this.DecodeInt32(reader);
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(type3.FullName);
            if (num > 0)
            {
              stringBuilder.Append("[");
              for (int index = 0; index < num; ++index)
              {
                bool flag1 = index < length2 && numArray2[index] > 0;
                bool flag2 = index < length1;
                if (flag1 && flag2)
                  stringBuilder.Append(numArray2[index].ToString() + ".." + (object) (numArray2[index] + numArray1[index] - 1));
                if (flag1 && !flag2)
                  stringBuilder.Append(numArray2[index].ToString() + "...");
                if (!flag1 && flag2)
                  stringBuilder.Append(numArray1[index] - 1);
                if (index < num - 1)
                  stringBuilder.Append(",");
              }
              stringBuilder.Append("]");
            }
            return type3.Assembly.GetType(stringBuilder.ToString()) ?? throw new ModuleReaderException("Unable to find array type in assembly.");
          case ModuleReader.MetaData.ElementType.TypedReference:
            return typeof (TypedReference);
          case ModuleReader.MetaData.ElementType.IntPtr:
            return typeof (IntPtr);
          case ModuleReader.MetaData.ElementType.UIntPtr:
            return typeof (UIntPtr);
          case ModuleReader.MetaData.ElementType.FunctionPointer:
            this.CheckMethodBaseSignature((MethodBase) null, reader);
            return typeof (IntPtr);
          case ModuleReader.MetaData.ElementType.Object:
            return typeof (object);
          case ModuleReader.MetaData.ElementType.SzArray:
            Type type4 = this.DecodeTypeSignature(reader);
            if (type4 == null)
              throw new ModuleReaderException("Unable to decode type of single-dimensional array signature.");
            return type4.Assembly.GetType(type4.FullName + "[]");
          case ModuleReader.MetaData.ElementType.RequiredModifier:
          case ModuleReader.MetaData.ElementType.OptionalModifier:
            this.DecodeSignatureToken(reader);
            return this.DecodeTypeSignature(reader);
          case ModuleReader.MetaData.ElementType.Sentinel:
            return this.DecodeTypeSignature(reader);
          case ModuleReader.MetaData.ElementType.Pinned:
            return this.DecodeTypeSignature(reader);
          default:
            throw new ModuleReaderException("Unknown element type.");
        }
      }

      private int EncodeToken(int token)
      {
        if (this.debugTokenEncoding)
        {
          if (token == -1)
            return -1;
          switch (token >> 24)
          {
            case 4:
              ModuleReader.FieldPointerRow[] fieldPointer = this.tables.FieldPointer;
              for (int index = 0; index < fieldPointer.Length; ++index)
              {
                if (fieldPointer[index].Field == token)
                  return 67108864 | index + 1;
              }
              return token;
            case 5:
              return token;
            case 6:
              ModuleReader.MethodPointerRow[] methodPointer = this.tables.MethodPointer;
              for (int index = 0; index < methodPointer.Length; ++index)
              {
                if (methodPointer[index].Method == token)
                  return 100663296 | index + 1;
              }
              return token;
          }
        }
        return token;
      }

      private Assembly GetAssembly(int token)
      {
        if (this.assemblyReferenceTable == null)
          this.assemblyReferenceTable = new Assembly[this.tables.AssemblyReference.Length];
        if (token >> 24 != 35)
          throw new ModuleReaderException("Invalid assembly reference token.");
        int index = (token & 16777215) - 1;
        if (this.assemblyReferenceTable[index] == null)
        {
          AssemblyName assemblyReference = this.GetAssemblyReference(token);
          if (this.assemblyProvider == null)
            throw new NullReferenceException("assemblyProvider");
          this.assemblyReferenceTable[index] = this.assemblyProvider.Load(assemblyReference.FullName);
        }
        return this.assemblyReferenceTable[index];
      }

      public AssemblyName GetAssemblyReference(int token)
      {
        if (token >> 24 != 35)
          throw new ModuleReaderException("Invalid assembly reference token.");
        ModuleReader.AssemblyReferenceRow assemblyReferenceRow = this.Tables.AssemblyReference[(token & 16777215) - 1];
        AssemblyName assemblyReference = new AssemblyName();
        assemblyReference.Name = this.GetString(assemblyReferenceRow.Name);
        assemblyReference.Version = new Version((int) assemblyReferenceRow.MajorVersion, (int) assemblyReferenceRow.MinorVersion, (int) assemblyReferenceRow.BuildNumber, (int) assemblyReferenceRow.RevisionNumber);
        string name = this.GetString(assemblyReferenceRow.Culture);
        assemblyReference.CultureInfo = name.Length == 0 ? CultureInfo.InvariantCulture : new CultureInfo(name);
        byte[] byteArray = this.GetByteArray(assemblyReferenceRow.PublicKeyOrToken);
        assemblyReference.SetPublicKeyToken(byteArray);
        return assemblyReference;
      }

      public byte[] GetByteArray(int offset)
      {
        if (this.blobHeap == null)
          throw new ModuleReaderException("#Blob heap not found.");
        if (offset >= this.blobHeap.Size)
          throw new ModuleReaderException("Invalid blob heap offset.");
        this.reader.Position = this.metaDataOffset + this.blobHeap.Offset + offset;
        return this.reader.ReadBytes(this.DecodeInt32(this.reader));
      }

      private int GetDeclaringTypeToken(int token)
      {
        if (this.nestedTypeToEnclosingType == null)
        {
          this.nestedTypeToEnclosingType = new int[this.tables.Type.Length];
          foreach (ModuleReader.NestedClassRow nestedClassRow in this.tables.NestedClass)
            this.nestedTypeToEnclosingType[(nestedClassRow.Nested & 16777215) - 1] = nestedClassRow.Enclosing;
        }
        return this.nestedTypeToEnclosingType[(token & 16777215) - 1];
      }

      private FieldInfo GetFieldDeclaration(int token)
      {
        if (this.fieldDeclarationTable == null)
          this.fieldDeclarationTable = new FieldInfo[this.tables.Field.Length];
        int index = (token & 16777215) - 1;
        if (this.fieldDeclarationTable[index] == null)
        {
          ModuleReader.FieldRow fieldRow = this.tables.Field[index];
          MemberInfo memberInfo = this.GetMemberInfo(this.TypeFromMemberDefToken(token, false), this.GetString(fieldRow.Name), this.GetByteArray(fieldRow.Signature));
          this.fieldDeclarationTable[index] = memberInfo as FieldInfo;
        }
        return this.fieldDeclarationTable[index];
      }

      public Guid GetGuid(int index)
      {
        if (index == 0)
          return Guid.Empty;
        if (this.guidHeap == null)
          throw new ModuleReaderException("#GUID heap not found.");
        int num = index - 1 << 4;
        if (num >= this.guidHeap.Size)
          throw new ModuleReaderException("Invalid #GUID heap index.");
        this.reader.Position = this.metaDataOffset + this.guidHeap.Offset + num;
        return new Guid(this.reader.ReadBytes(16));
      }

      private MemberInfo GetMemberInfo(Type declaringType, string name, byte[] signature)
      {
        MemberInfo memberInfoRecursive = this.GetMemberInfoRecursive(declaringType, name, signature);
        if (memberInfoRecursive != null)
          return memberInfoRecursive;
        string str = name;
        if (declaringType != null)
          str = declaringType.FullName + "." + str;
        throw new ModuleReaderException("Member '" + str + "' cannot be resolved.");
      }

      private MemberInfo GetMemberInfoRecursive(
        Type declaringType,
        string name,
        byte[] signature)
      {
        if (signature != null && signature.Length > 0 && signature[0] == (byte) 6)
          return declaringType != null ? (MemberInfo) declaringType.GetField(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) : (MemberInfo) this.module.GetField(name);
        if (declaringType != null)
        {
          foreach (MemberInfo memberInfo in declaringType.GetMember(name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
          {
            if (memberInfo is MethodBase memberInfoRecursive && this.CheckMemberInfoSignature((MemberInfo) memberInfoRecursive, signature))
              return (MemberInfo) memberInfoRecursive;
          }
        }
        else
        {
          foreach (MethodInfo method in this.module.GetMethods())
          {
            if (name == method.Name && this.CheckMemberInfoSignature((MemberInfo) method, signature))
              return (MemberInfo) method;
          }
        }
        return declaringType != null && declaringType.BaseType != null ? this.GetMemberInfoRecursive(declaringType.BaseType, name, signature) : (MemberInfo) null;
      }

      private MemberInfo GetMemberReference(int token)
      {
        ModuleReader.MemberReferenceRow memberReferenceRow = this.tables.MemberReference[(token & 16777215) - 1];
        int declaringType = memberReferenceRow.DeclaringType;
        switch (declaringType >> 24)
        {
          case 0:
            throw new ModuleReaderException("Module definition is not supported in member references.");
          case 1:
          case 2:
          case 27:
            return this.GetMemberInfo(this.GetType(declaringType), this.GetString(memberReferenceRow.Name), this.GetByteArray(memberReferenceRow.Signature));
          case 6:
            throw new ModuleReaderException("Method definition is not supported in member references.");
          default:
            throw new ModuleReaderException("Unknown parent in member reference.");
        }
      }

      public ModuleReader.MethodBodyReader GetMethodBodyReader(uint rva)
      {
        this.reader.Position = this.sections.RvaToVa(rva);
        return new ModuleReader.MethodBodyReader(this.reader);
      }

      private MethodBase GetMethodDeclaration(int token)
      {
        if (this.methodDeclarationTable == null)
          this.methodDeclarationTable = new MethodBase[this.tables.Method.Length];
        if (token >> 24 != 6)
          throw new ModuleReaderException("Invalid method token.");
        int index = (token & 16777215) - 1;
        if (this.methodDeclarationTable[index] == null)
        {
          ModuleReader.MethodRow methodRow = this.tables.Method[index];
          MemberInfo memberInfo = this.GetMemberInfo(this.TypeFromMemberDefToken(token, true), this.GetString(methodRow.Name), this.GetByteArray(methodRow.Signature));
          this.methodDeclarationTable[index] = memberInfo as MethodBase;
        }
        return this.methodDeclarationTable[index];
      }

      public uint GetMethodRva(MethodBase methodBase) => this.tables.Method[(this.DecodeToken(this.GetMethodToken(methodBase)) & 16777215) - 1].Rva;

      private int GetMethodToken(MethodBase methodBase)
      {
        if (this.methodBaseToMethodDef.Contains((object) methodBase))
          return (int) this.methodBaseToMethodDef[(object) methodBase];
        Type declaringType = methodBase.DeclaringType;
        int num1 = declaringType != null ? this.GetTypeToken(declaringType) : 33554433;
        int methods = this.tables.Type[(num1 & 16777215) - 1].Methods;
        int num2 = 100663296 | this.tables.Method.Length + 1;
        int num3 = 33554432 | this.tables.Type.Length + 1;
        int num4 = num1 + 1;
        if (num4 < num3)
          num2 = this.tables.Type[(num4 & 16777215) - 1].Methods;
        for (int token = methods; token < num2; ++token)
        {
          ModuleReader.MethodRow methodRow = this.tables.Method[(this.DecodeToken(token) & 16777215) - 1];
          if (methodBase.Name == this.GetString(methodRow.Name) && this.CheckMemberInfoSignature((MemberInfo) methodBase, this.GetByteArray(methodRow.Signature)))
          {
            this.methodBaseToMethodDef[(object) methodBase] = (object) token;
            return token;
          }
        }
        throw new ModuleReaderException("Unable to find token for method.");
      }

      private Module GetModuleReference(int token)
      {
        int num = token >> 24;
        int index = (token & 16777215) - 1;
        if (num != 26)
          throw new ModuleReaderException("Invalid module reference token.");
        string name = this.GetString(this.tables.ModuleReference[index].Name);
        return this.Module.Assembly.GetModule(name) ?? throw new ModuleReaderException("Unable to load module '" + name + "'.");
      }

      public string GetString(int offset)
      {
        if (this.stringHeap == null)
          throw new ModuleReaderException("#Strings heap not found.");
        if (offset >= this.stringHeap.Size)
          throw new ModuleReaderException("Invalid #Strings heap index.");
        this.reader.Position = this.metaDataOffset + this.stringHeap.Offset + offset;
        return this.reader.ReadStringUtf8();
      }

      public Type GetType(int token)
      {
        if (token == 33554433)
          return (Type) null;
        switch (token >> 24)
        {
          case 1:
            return this.GetTypeReference(token);
          case 2:
            return this.GetTypeDeclaration(token);
          case 27:
            return this.GetTypeSpecification(token);
          default:
            throw new ModuleReaderException("Type is not a definition, reference or specification.");
        }
      }

      private Type GetTypeDeclaration(int token)
      {
        if (this.typeDeclarationTable == null)
          this.typeDeclarationTable = new Type[this.tables.Type.Length];
        int index = (token & 16777215) - 1;
        if (index == -1)
          return (Type) null;
        if (this.typeDeclarationTable[index] == null)
        {
          ModuleReader.TypeRow typeRow = this.tables.Type[index];
          int declaringTypeToken = this.GetDeclaringTypeToken(token);
          Type type1 = declaringTypeToken == 0 ? (Type) null : this.GetTypeDeclaration(declaringTypeToken);
          string name = this.GetString(typeRow.Name);
          Type type2;
          if (type1 != null)
          {
            type2 = type1.GetNestedType(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
          }
          else
          {
            string str = this.GetString(typeRow.Namespace);
            if (str.Length != 0)
              str += ".";
            type2 = this.module.GetType(str + name);
          }
          this.typeDeclarationTable[index] = type2;
        }
        return this.typeDeclarationTable[index];
      }

      private Type GetTypeReference(int token)
      {
        if (this.typeReferenceTable == null)
          this.typeReferenceTable = new Type[this.tables.TypeReference.Length];
        int index = (token & 16777215) - 1;
        if (this.typeReferenceTable[index] == null)
        {
          ModuleReader.TypeReferenceRow typeReferenceRow = this.tables.TypeReference[index];
          switch (typeReferenceRow.ResolutionScope >> 24)
          {
            case 0:
              throw new ModuleReaderException("Type references scoped in module definitions are not supported.");
            case 1:
              this.typeReferenceTable[index] = (this.GetTypeReference(typeReferenceRow.ResolutionScope) ?? throw new ModuleReaderException("Unable to resolve declaring type of type reference.")).GetNestedType(this.GetString(typeReferenceRow.Name), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
              break;
            case 26:
              Module moduleReference = this.GetModuleReference(typeReferenceRow.ResolutionScope);
              string str1 = this.GetString(typeReferenceRow.Namespace);
              if (str1.Length != 0)
                str1 += ".";
              this.typeReferenceTable[index] = moduleReference.GetType(str1 + this.GetString(typeReferenceRow.Name));
              break;
            case 35:
              Assembly assembly = this.GetAssembly(typeReferenceRow.ResolutionScope);
              if (assembly == null)
                throw new ModuleReaderException("Unable to find assembly reference.");
              string str2 = this.GetString(typeReferenceRow.Namespace);
              if (str2.Length != 0)
                str2 += ".";
              this.typeReferenceTable[index] = assembly.GetType(str2 + this.GetString(typeReferenceRow.Name));
              break;
            default:
              throw new ModuleReaderException("Unkown type reference resolution scope.");
          }
        }
        return this.typeReferenceTable[index];
      }

      private Type GetTypeSpecification(int token)
      {
        if (this.typeSpecificationTable == null)
          this.typeSpecificationTable = new Type[this.tables.TypeSpecification.Length];
        int index = (token & 16777215) - 1;
        if (this.typeSpecificationTable[index] == null)
          this.typeSpecificationTable[index] = this.DecodeTypeSignature(new ModuleReader.BinaryReader(this.GetByteArray(this.tables.TypeSpecification[index].Signature))) ?? throw new ModuleReaderException("Unable to decode type specification.");
        return this.typeSpecificationTable[index];
      }

      private int GetTypeToken(Type type)
      {
        if (this.typeNameDictionary == null)
        {
          this.typeNameDictionary = (IDictionary) new Hashtable();
          ModuleReader.TypeRow[] type1 = this.tables.Type;
          for (int index1 = 0; index1 < type1.Length; ++index1)
          {
            string key = string.Empty;
            int index2 = index1;
            if (((int) type1[index2].Flags & 2048) == 0 || this.GetString(type1[index2].Name) != "_Deleted")
            {
              int declaringTypeToken;
              do
              {
                ModuleReader.TypeRow typeRow = type1[index2];
                declaringTypeToken = this.GetDeclaringTypeToken(33554432 | index2 + 1);
                if (declaringTypeToken == 0)
                {
                  string str = this.GetString(typeRow.Namespace);
                  if (str.Length != 0)
                    str += ".";
                  key = str + this.GetString(typeRow.Name) + key;
                }
                else
                {
                  key = "+" + this.GetString(typeRow.Name) + key;
                  index2 = (declaringTypeToken & 16777215) - 1;
                }
              }
              while (declaringTypeToken != 0);
              int num = 33554432 | index1 + 1;
              this.typeNameDictionary.Add((object) key, (object) num);
            }
          }
        }
        return (int) this.typeNameDictionary[(object) type.FullName];
      }

      public string GetUserString(int offset)
      {
        if (this.userStringHeap == null)
          throw new ModuleReaderException("#US heap not found.");
        if (offset == 0)
          throw new ModuleReaderException("Invalid #US heap offset.");
        this.reader.Position = this.metaDataOffset + this.userStringHeap.Offset + offset;
        int count = this.DecodeInt32(this.reader) >> 1 << 1;
        return count == 0 ? string.Empty : new UnicodeEncoding().GetString(this.reader.ReadBytes(count));
      }

      public MemberInfo ResolveToken(int token)
      {
        switch (token >> 24)
        {
          case 1:
          case 2:
          case 27:
            return (MemberInfo) this.GetType(token);
          case 4:
            return (MemberInfo) this.GetFieldDeclaration(token);
          case 6:
            return (MemberInfo) this.GetMethodDeclaration(token);
          case 10:
            return this.GetMemberReference(token);
          case 17:
            return (MemberInfo) null;
          default:
            throw new ModuleReaderException("Token " + token.ToString("X8", (IFormatProvider) CultureInfo.InvariantCulture) + " cannot be reolved.");
        }
      }

      private Type TypeFromMemberDefToken(int token, bool methodOrField)
      {
        token = this.EncodeToken(token);
        ModuleReader.TypeRow[] type = this.tables.Type;
        for (int index = 0; index < type.Length; ++index)
        {
          ModuleReader.TypeRow typeRow1 = type[index];
          if (token >= (methodOrField ? typeRow1.Methods : typeRow1.Fields))
          {
            int token1 = 33554432 | index + 1;
            if (index == type.Length - 1)
              return this.GetType(token1);
            ModuleReader.TypeRow typeRow2 = type[index + 1];
            if (token < (methodOrField ? typeRow2.Methods : typeRow2.Fields))
              return this.GetType(token1);
          }
        }
        throw new ModuleReaderException("Type definition cannot be resolved.");
      }

      public Module Module => this.module;

      public ModuleReader.TableManager Tables => this.tables;

      private sealed class CliHeader
      {
        public ModuleReader.MetaData.DataDirectory CodeManagerTable;
        public uint EntryPointToken;
        public ModuleReader.MetaData.DataDirectory ExportAddressTableJumps;
        public uint Flags;
        public ushort MajorRuntimeVersion;
        public ModuleReader.MetaData.DataDirectory ManagedNativeHeader;
        public ModuleReader.MetaData.DataDirectory MetaData;
        public ushort MinorRuntimeVersion;
        public ModuleReader.MetaData.DataDirectory Resources;
        public uint Size;
        public ModuleReader.MetaData.DataDirectory StrongNameSignature;
        public ModuleReader.MetaData.DataDirectory VTableFixups;

        public CliHeader(ModuleReader.BinaryReader reader)
        {
          this.Size = 72U;
          this.MajorRuntimeVersion = (ushort) 2;
          this.MinorRuntimeVersion = (ushort) 0;
          this.Flags = 1U;
          this.EntryPointToken = 0U;
          this.Size = reader.ReadUInt32();
          this.MajorRuntimeVersion = reader.ReadUInt16();
          this.MinorRuntimeVersion = reader.ReadUInt16();
          this.MetaData = new ModuleReader.MetaData.DataDirectory(reader);
          this.Flags = reader.ReadUInt32();
          this.EntryPointToken = reader.ReadUInt32();
          this.Resources = new ModuleReader.MetaData.DataDirectory(reader);
          this.StrongNameSignature = new ModuleReader.MetaData.DataDirectory(reader);
          this.CodeManagerTable = new ModuleReader.MetaData.DataDirectory(reader);
          this.VTableFixups = new ModuleReader.MetaData.DataDirectory(reader);
          this.ExportAddressTableJumps = new ModuleReader.MetaData.DataDirectory(reader);
          this.ManagedNativeHeader = new ModuleReader.MetaData.DataDirectory(reader);
        }
      }

      private sealed class CoffHeader
      {
        public ushort Characteristics;
        public ushort Machine;
        public ushort NumberOfSections;
        public uint NumberOfSymbols;
        public ushort OptionalHeaderSize;
        public uint PointerToSymbolTable;
        public uint Signature;
        public uint TimeDateStamp;

        public CoffHeader(ModuleReader.BinaryReader reader)
        {
          this.Signature = 17744U;
          this.Machine = (ushort) 332;
          this.NumberOfSections = (ushort) 0;
          this.TimeDateStamp = 0U;
          this.PointerToSymbolTable = 0U;
          this.NumberOfSymbols = 0U;
          this.OptionalHeaderSize = (ushort) 224;
          this.Characteristics = (ushort) 270;
          this.Signature = reader.ReadUInt32();
          this.Machine = reader.ReadUInt16();
          this.NumberOfSections = reader.ReadUInt16();
          this.TimeDateStamp = reader.ReadUInt32();
          this.PointerToSymbolTable = reader.ReadUInt32();
          this.NumberOfSymbols = reader.ReadUInt32();
          this.OptionalHeaderSize = reader.ReadUInt16();
          this.Characteristics = reader.ReadUInt16();
          if (this.Signature != 17744U || this.Machine != (ushort) 332)
            throw new ModuleReaderException("Invalid COFF header.");
          if (this.OptionalHeaderSize != (ushort) 224)
            throw new ModuleReaderException("Invalid optional header size in COFF header.");
          if (this.PointerToSymbolTable != 0U || this.NumberOfSymbols != 0U)
            throw new ModuleReaderException("Invalid symbol table in COFF header.");
        }
      }

      private sealed class DataDirectory
      {
        public uint Rva;
        public int Size;

        public DataDirectory(ModuleReader.BinaryReader reader)
        {
          this.Rva = reader.ReadUInt32();
          this.Size = reader.ReadInt32();
        }
      }

      private sealed class DosHeader
      {
        public DosHeader(ModuleReader.BinaryReader reader)
        {
          int position = reader.Position;
          byte[] numArray = reader.ReadBytes(128);
          if (numArray[0] != (byte) 77 || numArray[1] != (byte) 90)
            throw new ModuleReaderException("Invalid DOS header.");
          int num = (int) numArray[60] | (int) numArray[61] << 8 | (int) numArray[62] << 16 | (int) numArray[63] << 24;
          reader.Position = position + num;
        }
      }

      private enum ElementType
      {
        End = 0,
        Void = 1,
        Boolean = 2,
        Char = 3,
        Int8 = 4,
        UInt8 = 5,
        Int16 = 6,
        UInt16 = 7,
        Int32 = 8,
        UInt32 = 9,
        Int64 = 10, // 0x0000000A
        UInt64 = 11, // 0x0000000B
        Single = 12, // 0x0000000C
        Double = 13, // 0x0000000D
        String = 14, // 0x0000000E
        Pointer = 15, // 0x0000000F
        ByReference = 16, // 0x00000010
        ValueType = 17, // 0x00000011
        Class = 18, // 0x00000012
        Array = 20, // 0x00000014
        TypedReference = 22, // 0x00000016
        IntPtr = 24, // 0x00000018
        UIntPtr = 25, // 0x00000019
        FunctionPointer = 27, // 0x0000001B
        Object = 28, // 0x0000001C
        SzArray = 29, // 0x0000001D
        RequiredModifier = 31, // 0x0000001F
        OptionalModifier = 32, // 0x00000020
        Internal = 33, // 0x00000021
        Sentinel = 65, // 0x00000041
        Pinned = 69, // 0x00000045
      }

      private sealed class MetaDataHeader
      {
        public int Flags;
        public ushort MajorVersion;
        public ushort MinorVersion;
        public uint Reserved;
        public uint Signature;
        public ModuleReader.MetaData.StreamHeader[] StreamHeaders;
        public string VersionString;

        public MetaDataHeader(ModuleReader.BinaryReader reader)
        {
          this.Signature = reader.ReadUInt32();
          this.MajorVersion = reader.ReadUInt16();
          this.MinorVersion = reader.ReadUInt16();
          this.Reserved = reader.ReadUInt32();
          int count = reader.ReadInt32();
          char[] chArray = new char[1];
          this.VersionString = new ASCIIEncoding().GetString(reader.ReadBytes(count)).Trim(chArray);
          while (count++ % 4 != 0)
          {
            int num = (int) reader.ReadByte();
          }
          this.Flags = (int) reader.ReadUInt16();
          if (this.Signature != 1112167234U)
            throw new ModuleReaderException("Invalid meta-data header.");
          if (this.MajorVersion != (ushort) 1 || this.MinorVersion != (ushort) 1)
            throw new ModuleReaderException("Invalid meta-data version.");
          this.StreamHeaders = new ModuleReader.MetaData.StreamHeader[(int) reader.ReadUInt16()];
          for (int index = 0; index < this.StreamHeaders.Length; ++index)
            this.StreamHeaders[index] = new ModuleReader.MetaData.StreamHeader(reader);
        }
      }

      private sealed class OptionalNtHeader
      {
        public ushort DllCharacteristics;
        public uint FileAlignment;
        public uint FileChecksum;
        public uint HeaderSize;
        public uint HeapCommitSize;
        public uint HeapReserveSize;
        public uint ImageBase;
        public uint ImageSize;
        public uint LoaderFlags;
        public ushort MajorImageVersion;
        public ushort MajorOperatingSystemVersion;
        public ushort MajorSubsystemVersion;
        public ushort MinorImageVersion;
        public ushort MinorOperatingSystemVersion;
        public ushort MinorSubsystemVersion;
        public uint NumberOfDataDirectories;
        public uint Reserved;
        public uint SectionAlignment;
        public uint StackCommitSize;
        public uint StackReserveSize;
        public ushort SubSystem;

        public OptionalNtHeader(ModuleReader.BinaryReader reader)
        {
          this.ImageBase = 4194304U;
          this.SectionAlignment = 8192U;
          this.FileAlignment = 512U;
          this.MajorOperatingSystemVersion = (ushort) 4;
          this.MinorOperatingSystemVersion = (ushort) 0;
          this.MajorImageVersion = (ushort) 0;
          this.MinorImageVersion = (ushort) 0;
          this.MajorSubsystemVersion = (ushort) 4;
          this.MinorSubsystemVersion = (ushort) 0;
          this.ImageSize = 0U;
          this.HeaderSize = 0U;
          this.FileChecksum = 0U;
          this.SubSystem = (ushort) 0;
          this.DllCharacteristics = (ushort) 0;
          this.StackReserveSize = 1048576U;
          this.StackCommitSize = 4096U;
          this.HeapReserveSize = 1048576U;
          this.HeapCommitSize = 4096U;
          this.LoaderFlags = 0U;
          this.NumberOfDataDirectories = 16U;
          this.ImageBase = reader.ReadUInt32();
          this.SectionAlignment = reader.ReadUInt32();
          this.FileAlignment = reader.ReadUInt32();
          this.MajorOperatingSystemVersion = reader.ReadUInt16();
          this.MinorOperatingSystemVersion = reader.ReadUInt16();
          this.MajorImageVersion = reader.ReadUInt16();
          this.MinorImageVersion = reader.ReadUInt16();
          this.MajorSubsystemVersion = reader.ReadUInt16();
          this.MinorSubsystemVersion = reader.ReadUInt16();
          this.Reserved = reader.ReadUInt32();
          this.ImageSize = reader.ReadUInt32();
          this.HeaderSize = reader.ReadUInt32();
          this.FileChecksum = reader.ReadUInt32();
          this.SubSystem = reader.ReadUInt16();
          this.DllCharacteristics = reader.ReadUInt16();
          this.StackReserveSize = reader.ReadUInt32();
          this.StackCommitSize = reader.ReadUInt32();
          this.HeapReserveSize = reader.ReadUInt32();
          this.HeapCommitSize = reader.ReadUInt32();
          this.LoaderFlags = reader.ReadUInt32();
          this.NumberOfDataDirectories = reader.ReadUInt32();
          if (this.FileAlignment != 512U && this.FileAlignment != 4096U)
            throw new ModuleReaderException("Invalid file alignment in NT header.");
          if (this.NumberOfDataDirectories < 16U)
            throw new ModuleReaderException("Invalid number of data directories in NT header.");
        }
      }

      private sealed class PeHeader
      {
        public int BaseOfCode;
        public int BaseOfData;
        public int CodeSize;
        public int EntryPointRva;
        public int InitializedDataSize;
        public ushort Magic;
        public byte MajorLinkerVersion;
        public byte MinorLinkerVersion;
        public int UninitializedDataSize;

        public PeHeader(ModuleReader.BinaryReader reader)
        {
          this.Magic = (ushort) 267;
          this.MajorLinkerVersion = (byte) 6;
          this.MinorLinkerVersion = (byte) 0;
          this.CodeSize = 0;
          this.InitializedDataSize = 512;
          this.UninitializedDataSize = 0;
          this.EntryPointRva = 0;
          this.BaseOfCode = 8192;
          this.BaseOfData = 0;
          this.Magic = reader.ReadUInt16();
          if (this.Magic != (ushort) 267 || this.MajorLinkerVersion < (byte) 6 || this.MinorLinkerVersion != (byte) 0)
            throw new ModuleReaderException("Invalid PE header.");
          this.MajorLinkerVersion = reader.ReadByte();
          this.MinorLinkerVersion = reader.ReadByte();
          this.CodeSize = reader.ReadInt32();
          this.InitializedDataSize = reader.ReadInt32();
          this.UninitializedDataSize = reader.ReadInt32();
          this.EntryPointRva = reader.ReadInt32();
          this.BaseOfCode = reader.ReadInt32();
          this.BaseOfData = reader.ReadInt32();
        }
      }

      private sealed class SectionHeader
      {
        public int Characteristics;
        public string Name;
        public ushort NumberOfLineNumbers;
        public ushort NumberOfRelocations;
        public int PointerToLineNumbers;
        public int PointerToRawData;
        public int PointerToRelocations;
        public int SizeOfRawData;
        public int VirtualAddress;
        public int VirtualSize;

        public SectionHeader(ModuleReader.BinaryReader reader)
        {
          char[] chArray = new char[1];
          this.Name = new ASCIIEncoding().GetString(reader.ReadBytes(8)).Trim(chArray);
          this.VirtualSize = reader.ReadInt32();
          this.VirtualAddress = reader.ReadInt32();
          this.SizeOfRawData = reader.ReadInt32();
          this.PointerToRawData = reader.ReadInt32();
          this.PointerToRelocations = reader.ReadInt32();
          this.PointerToLineNumbers = reader.ReadInt32();
          this.NumberOfRelocations = reader.ReadUInt16();
          this.NumberOfLineNumbers = reader.ReadUInt16();
          this.Characteristics = reader.ReadInt32();
        }
      }

      private sealed class SectionHeaderTable
      {
        private IDictionary table;

        public SectionHeaderTable() => this.table = (IDictionary) new Hashtable();

        public int RvaToVa(uint rva)
        {
          IDictionaryEnumerator enumerator = this.table.GetEnumerator();
          while (enumerator.MoveNext())
          {
            ModuleReader.MetaData.SectionHeader sectionHeader = (ModuleReader.MetaData.SectionHeader) enumerator.Value;
            if ((long) rva >= (long) sectionHeader.VirtualAddress && (long) rva < (long) (sectionHeader.VirtualAddress + sectionHeader.SizeOfRawData))
              return sectionHeader.PointerToRawData + ((int) rva - sectionHeader.VirtualAddress);
          }
          throw new ModuleReaderException("Invalid RVA address '0x" + rva.ToString("x8", (IFormatProvider) CultureInfo.InvariantCulture) + "'.");
        }

        public ModuleReader.MetaData.SectionHeader this[string name]
        {
          get => (ModuleReader.MetaData.SectionHeader) this.table[(object) name];
          set => this.table[(object) name] = (object) value;
        }
      }

      private sealed class StreamHeader
      {
        public string Name;
        public int Offset;
        public int Size;

        public StreamHeader(ModuleReader.BinaryReader reader)
        {
          this.Offset = reader.ReadInt32();
          this.Size = reader.ReadInt32();
          byte[] bytes = new byte[64];
          int num1 = 0;
          byte num2;
          while ((num2 = reader.ReadByte()) != (byte) 0)
            bytes[num1++] = num2;
          int num3 = num1 + 1;
          int count = num3 % 4 != 0 ? 4 - num3 % 4 : 0;
          reader.ReadBytes(count);
          char[] chArray = new char[1];
          this.Name = new UTF8Encoding().GetString(bytes).Trim(chArray);
        }
      }

      private sealed class TypeInformation
      {
        public static bool Compare(Type t1, Type t2) => t1 == t2 || t1 != null && t2 != null && !(t1.Name != t2.Name) && !(t1.FullName != t2.FullName) && !(t1.Assembly.FullName != t2.Assembly.FullName);
      }
    }

    private sealed class MethodBodyReader
    {
      private byte[] code;
      private int localVarSigToken;
      private ushort maxStack;
      private ModuleReader.MethodBodyReader.Section section;

      public MethodBodyReader(ModuleReader.BinaryReader reader)
      {
        this.maxStack = (ushort) 0;
        this.localVarSigToken = 0;
        this.code = new byte[0];
        this.section = (ModuleReader.MethodBodyReader.Section) null;
        byte num1 = reader.ReadByte();
        if (((int) num1 & 3) == 2)
        {
          this.maxStack = (ushort) 8;
          int count = (int) num1 >> 2;
          this.code = reader.ReadBytes(count);
        }
        else
        {
          if (((int) num1 & 3) != 3)
            throw new ModuleReaderException("Unknown method header format.");
          byte num2 = reader.ReadByte();
          ushort num3 = (ushort) ((uint) num1 | (uint) (((int) num2 & 15) << 8));
          this.maxStack = reader.ReadUInt16();
          int count = reader.ReadInt32();
          this.localVarSigToken = reader.ReadInt32();
          this.code = reader.ReadBytes(count);
          if (((int) num3 & 8) == 0)
            return;
          this.section = new ModuleReader.MethodBodyReader.Section(reader);
        }
      }

      public ModuleReader.Clause[] Clauses
      {
        get
        {
          ArrayList arrayList = new ArrayList();
          for (ModuleReader.MethodBodyReader.Section section = this.section; section != null; section = section.Next)
            arrayList.AddRange((ICollection) section.Clauses);
          ModuleReader.Clause[] clauses = new ModuleReader.Clause[arrayList.Count];
          arrayList.CopyTo((Array) clauses, 0);
          return clauses;
        }
      }

      public byte[] Code => this.code;

      public int LocalVarSigToken => this.localVarSigToken;

      public ushort MaxStack => this.maxStack;

      [StructLayout(LayoutKind.Sequential, Size = 1)]
      private struct Flags
      {
        public const ushort InitLocals = 16;
        public const ushort MoreSects = 8;
      }

      [StructLayout(LayoutKind.Sequential, Size = 1)]
      private struct Format
      {
        public const byte Tiny = 2;
        public const byte Fat = 3;
        public const byte Mask = 3;
      }

      private sealed class Section
      {
        private ModuleReader.Clause[] clauses;
        private ModuleReader.MethodBodyReader.Section next;

        public Section(ModuleReader.BinaryReader reader)
        {
          this.next = (ModuleReader.MethodBodyReader.Section) null;
          this.clauses = new ModuleReader.Clause[0];
          if (reader.Position % 4 != 0)
            reader.Position += 4 - reader.Position % 4;
          byte num1 = reader.ReadByte();
          if (((int) num1 & 64) == 0)
          {
            byte num2 = reader.ReadByte();
            reader.ReadBytes(2);
            this.clauses = new ModuleReader.Clause[(int) num2 / 12];
            for (int index = 0; index < this.clauses.Length; ++index)
            {
              this.clauses[index] = new ModuleReader.Clause();
              this.clauses[index].Flags = (int) reader.ReadInt16();
              this.clauses[index].TryOffset = (int) reader.ReadInt16();
              this.clauses[index].TryLength = (int) reader.ReadByte();
              this.clauses[index].HandlerOffset = (int) reader.ReadInt16();
              this.clauses[index].HandlerLength = (int) reader.ReadByte();
              this.clauses[index].Value = reader.ReadInt32();
            }
          }
          else
          {
            byte[] numArray = reader.ReadBytes(3);
            int count = (int) numArray[2] << 12 | (int) numArray[1] << 8 | (int) numArray[0];
            if (((int) num1 & 1) == 0)
            {
              reader.ReadBytes(count);
            }
            else
            {
              this.clauses = new ModuleReader.Clause[count / 24];
              for (int index = 0; index < this.clauses.Length; ++index)
              {
                this.clauses[index] = new ModuleReader.Clause();
                this.clauses[index].Flags = reader.ReadInt32();
                this.clauses[index].TryOffset = reader.ReadInt32();
                this.clauses[index].TryLength = reader.ReadInt32();
                this.clauses[index].HandlerOffset = reader.ReadInt32();
                this.clauses[index].HandlerLength = reader.ReadInt32();
                this.clauses[index].Value = reader.ReadInt32();
              }
            }
          }
          if (((int) num1 & 128) == 0)
            return;
          this.next = new ModuleReader.MethodBodyReader.Section(reader);
        }

        public ModuleReader.Clause[] Clauses => this.clauses;

        public ModuleReader.MethodBodyReader.Section Next => this.next;

        [StructLayout(LayoutKind.Sequential, Size = 1)]
        private struct Flags
        {
          public const ushort EHTable = 1;
          public const ushort OptILTable = 2;
          public const ushort FatFormat = 64;
          public const ushort MoreSects = 128;
        }
      }
    }

    private struct MethodPointerRow
    {
      public int Method;

      public MethodPointerRow(ModuleReader.ITableReader reader) => this.Method = reader.ReadToken(6);
    }

    private struct MethodRow
    {
      public uint Rva;
      public ushort ImplementationFlags;
      public ushort Flags;
      public int Name;
      public int Signature;
      public int Parameters;

      public MethodRow(ModuleReader.ITableReader reader)
      {
        this.Rva = reader.ReadUInt32();
        this.ImplementationFlags = reader.ReadUInt16();
        this.Flags = reader.ReadUInt16();
        this.Name = reader.ReadString();
        this.Signature = reader.ReadByteArray();
        this.Parameters = reader.ReadToken(8);
      }
    }

    private struct ModuleReferenceRow
    {
      public int Name;

      public ModuleReferenceRow(ModuleReader.ITableReader reader) => this.Name = reader.ReadString();
    }

    private struct NestedClassRow
    {
      public int Nested;
      public int Enclosing;

      public NestedClassRow(ModuleReader.ITableReader reader)
      {
        this.Nested = reader.ReadToken(2);
        this.Enclosing = reader.ReadToken(2);
      }
    }

    private struct SignatureRow
    {
      public int Signature;

      public SignatureRow(ModuleReader.ITableReader reader) => this.Signature = reader.ReadByteArray();
    }

    private sealed class TableManager : ModuleReader.ITableReader
    {
      private ModuleReader.AssemblyReferenceRow[] assemblyReferenceTable;
      private int byteArraySize;
      private static int[] codedTokenBits = new int[33]
      {
        0,
        1,
        1,
        2,
        2,
        3,
        3,
        3,
        3,
        4,
        4,
        4,
        4,
        4,
        4,
        4,
        4,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5,
        5
      };
      private ModuleReader.FieldPointerRow[] fieldPointerTable;
      private ModuleReader.FieldRow[] fieldTable;
      private ModuleReader.FileRow[] fileTable;
      private int guidSize;
      private ModuleReader.MemberReferenceRow[] memberReferenceTable;
      private ModuleReader.MethodPointerRow[] methodPointerTable;
      private ModuleReader.MethodRow[] methodTable;
      private ModuleReader.ModuleReferenceRow[] moduleReferenceTable;
      private ModuleReader.NestedClassRow[] nestedClassTable;
      private int[] positions;
      private ModuleReader.BinaryReader reader;
      private int[] rows;
      private ModuleReader.SignatureRow[] signatureTable;
      private int[] sizes;
      private int stringSize;
      private ModuleReader.TypeReferenceRow[] typeReferenceTable;
      private ModuleReader.TypeSpecificationRow[] typeSpecificationTable;
      private ModuleReader.TypeRow[] typeTable;

      public TableManager(ModuleReader.BinaryReader reader)
      {
        this.rows = new int[64];
        this.positions = new int[64];
        this.sizes = new int[96];
        this.typeReferenceTable = (ModuleReader.TypeReferenceRow[]) null;
        this.typeTable = (ModuleReader.TypeRow[]) null;
        this.fieldPointerTable = (ModuleReader.FieldPointerRow[]) null;
        this.fieldTable = (ModuleReader.FieldRow[]) null;
        this.methodPointerTable = (ModuleReader.MethodPointerRow[]) null;
        this.methodTable = (ModuleReader.MethodRow[]) null;
        this.memberReferenceTable = (ModuleReader.MemberReferenceRow[]) null;
        this.signatureTable = (ModuleReader.SignatureRow[]) null;
        this.moduleReferenceTable = (ModuleReader.ModuleReferenceRow[]) null;
        this.typeSpecificationTable = (ModuleReader.TypeSpecificationRow[]) null;
        this.assemblyReferenceTable = (ModuleReader.AssemblyReferenceRow[]) null;
        this.fileTable = (ModuleReader.FileRow[]) null;
        this.nestedClassTable = (ModuleReader.NestedClassRow[]) null;
        this.reader = reader;
        ModuleReader.TableManager.TableHeader tableHeader = new ModuleReader.TableManager.TableHeader(reader);
        this.stringSize = ((int) tableHeader.HeapSizes & 1) == 0 ? 2 : 4;
        this.guidSize = ((int) tableHeader.HeapSizes & 2) == 0 ? 2 : 4;
        this.byteArraySize = ((int) tableHeader.HeapSizes & 4) == 0 ? 2 : 4;
        for (int index = 0; index < 64; ++index)
          this.rows[index] = ((long) (tableHeader.MaskValid >> index) & 1L) != 0L ? this.reader.ReadInt32() : 0;
        int position = this.reader.Position;
        this.positions[0] = position;
        int num1 = position + this.rows[0] * (2 + this.SizeString() + this.SizeGuid() + this.SizeGuid() + this.SizeGuid());
        this.positions[1] = num1;
        int num2 = num1 + this.rows[1] * (this.SizeCodedToken(68) + this.SizeString() + this.SizeString());
        this.positions[2] = num2;
        int num3 = num2 + this.rows[2] * (4 + this.SizeString() + this.SizeString() + this.SizeCodedToken(64) + this.SizeToken(4) + this.SizeToken(6));
        this.positions[3] = num3;
        int num4 = num3 + this.rows[3] * this.SizeToken(4);
        this.positions[4] = num4;
        int num5 = num4 + this.rows[4] * (2 + this.SizeString() + this.SizeByteArray());
        this.positions[5] = num5;
        int num6 = num5 + this.rows[5] * this.SizeToken(6);
        this.positions[6] = num6;
        int num7 = num6 + this.rows[6] * (8 + this.SizeString() + this.SizeByteArray() + this.SizeToken(8));
        this.positions[7] = num7;
        int num8 = num7 + this.rows[7] * this.SizeToken(8);
        this.positions[8] = num8;
        int num9 = num8 + this.rows[8] * (4 + this.SizeString());
        this.positions[9] = num9;
        int num10 = num9 + this.rows[9] * (this.SizeToken(2) + this.SizeCodedToken(64));
        this.positions[10] = num10;
        int num11 = num10 + this.rows[10] * (this.SizeCodedToken(71) + this.SizeString() + this.SizeByteArray());
        this.positions[11] = num11;
        int num12 = num11 + this.rows[11] * (2 + this.SizeCodedToken(65) + this.SizeByteArray());
        this.positions[12] = num12;
        int num13 = num12 + this.rows[12] * (this.SizeCodedToken(81) + this.SizeCodedToken(66) + this.SizeByteArray());
        this.positions[13] = num13;
        int num14 = num13 + this.rows[13] * (this.SizeCodedToken(69) + this.SizeByteArray());
        this.positions[14] = num14;
        int num15 = num14 + this.rows[14] * (2 + this.SizeCodedToken(70) + this.SizeByteArray());
        this.positions[15] = num15;
        int num16 = num15 + this.rows[15] * (6 + this.SizeToken(2));
        this.positions[16] = num16;
        int num17 = num16 + this.rows[16] * (4 + this.SizeToken(4));
        this.positions[17] = num17;
        int num18 = num17 + this.rows[17] * this.SizeByteArray();
        this.positions[18] = num18;
        int num19 = num18 + this.rows[18] * (this.SizeToken(2) + this.SizeToken(20));
        this.positions[19] = num19;
        int num20 = num19 + this.rows[19] * this.SizeToken(20);
        this.positions[20] = num20;
        int num21 = num20 + this.rows[20] * (2 + this.SizeString() + this.SizeCodedToken(64));
        this.positions[21] = num21;
        int num22 = num21 + this.rows[21] * (this.SizeToken(2) + this.SizeToken(23));
        this.positions[22] = num22;
        int num23 = num22 + this.rows[22] * this.SizeToken(23);
        this.positions[23] = num23;
        int num24 = num23 + this.rows[23] * (2 + this.SizeString() + this.SizeByteArray());
        this.positions[24] = num24;
        int num25 = num24 + this.rows[24] * (2 + this.SizeToken(6) + this.SizeCodedToken(67));
        this.positions[25] = num25;
        int num26 = num25 + this.rows[25] * (this.SizeToken(2) + this.SizeCodedToken(72) + this.SizeCodedToken(72));
        this.positions[26] = num26;
        int num27 = num26 + this.rows[26] * this.SizeString();
        this.positions[27] = num27;
        int num28 = num27 + this.rows[27] * this.SizeByteArray();
        this.positions[28] = num28;
        int num29 = num28 + this.rows[28] * (2 + this.SizeCodedToken(73) + this.SizeString() + this.SizeToken(0));
        this.positions[29] = num29;
        int num30 = num29 + this.rows[29] * (4 + this.SizeToken(4));
        this.positions[30] = num30;
        int num31 = num30 + this.rows[30] * 8;
        this.positions[31] = num31;
        int num32 = num31 + this.rows[31] * 4;
        this.positions[32] = num32;
        int num33 = num32 + this.rows[32] * (16 + this.SizeByteArray() + this.SizeString() + this.SizeString());
        this.positions[33] = num33;
        int num34 = num33 + this.rows[33] * 4;
        this.positions[34] = num34;
        int num35 = num34 + this.rows[34] * 12;
        this.positions[35] = num35;
        int num36 = num35 + this.rows[35] * (12 + this.SizeByteArray() + this.SizeString() + this.SizeString() + this.SizeByteArray());
        this.positions[36] = num36;
        int num37 = num36 + this.rows[36] * (4 + this.SizeToken(35));
        this.positions[37] = num37;
        int num38 = num37 + this.rows[37] * (12 + this.SizeToken(35));
        this.positions[38] = num38;
        int num39 = num38 + this.rows[38] * (4 + this.SizeString() + this.SizeByteArray());
        this.positions[39] = num39;
        int num40 = num39 + this.rows[39] * (8 + this.SizeString() + this.SizeString() + this.SizeCodedToken(80));
        this.positions[40] = num40;
        int num41 = num40 + this.rows[40] * (8 + this.SizeString() + this.SizeCodedToken(80));
        this.positions[41] = num41;
        int num42 = num41 + this.rows[41] * (this.SizeToken(2) + this.SizeToken(2));
      }

      private int Initialize(int type)
      {
        this.reader.Position = this.positions[type];
        return this.rows[type];
      }

      public int ReadByteArray() => this.byteArraySize != 4 ? (int) this.reader.ReadUInt16() : this.reader.ReadInt32();

      public int ReadCodedToken(int tableType)
      {
        int num1 = this.SizeCodedToken(tableType) == 4 ? this.reader.ReadInt32() : (int) this.reader.ReadUInt16();
        if (num1 == 0)
          return 0;
        int[] numArray = ModuleReader.TableType.CodedTokenList(tableType);
        int codedTokenBit = ModuleReader.TableManager.codedTokenBits[numArray.Length];
        int index = num1 & ~(-1 << codedTokenBit);
        int num2 = num1 >> codedTokenBit;
        return numArray[index] << 24 | num2;
      }

      public int ReadGuid() => this.guidSize != 4 ? (int) this.reader.ReadUInt16() : this.reader.ReadInt32();

      public int ReadString() => this.stringSize != 4 ? (int) this.reader.ReadUInt16() : this.reader.ReadInt32();

      public int ReadToken(int tableType) => tableType << 24 | (this.rows[tableType] <= (int) ushort.MaxValue ? (int) this.reader.ReadUInt16() : this.reader.ReadInt32());

      public ushort ReadUInt16() => this.reader.ReadUInt16();

      public uint ReadUInt32() => this.reader.ReadUInt32();

      private int SizeByteArray() => this.byteArraySize;

      private int SizeCodedToken(int type)
      {
        int num1 = type >= 64 && type <= 96 ? this.sizes[type] : throw new ModuleReaderException("Invalid coded token.");
        if (num1 == 0)
        {
          int[] numArray = ModuleReader.TableType.CodedTokenList(type);
          int num2 = 0;
          for (int index = 0; index < numArray.Length; ++index)
          {
            if (numArray[index] != 112)
              num2 = num2 > this.rows[numArray[index]] ? num2 : this.rows[numArray[index]];
          }
          int num3 = num2 << ModuleReader.TableManager.codedTokenBits[numArray.Length];
          this.sizes[type] = num1 = num3 <= (int) ushort.MaxValue ? 2 : 4;
        }
        return num1;
      }

      private int SizeGuid() => this.guidSize;

      private int SizeString() => this.stringSize;

      private int SizeToken(int type)
      {
        int num = type < 64 ? this.sizes[type] : throw new ModuleReaderException("Invalid table token.");
        if (num == 0)
        {
          num = this.rows[type] <= (int) ushort.MaxValue ? 2 : 4;
          this.sizes[type] = num;
        }
        return num;
      }

      public ModuleReader.AssemblyReferenceRow[] AssemblyReference
      {
        get
        {
          if (this.assemblyReferenceTable == null)
          {
            int length = this.Initialize(35);
            this.assemblyReferenceTable = new ModuleReader.AssemblyReferenceRow[length];
            for (int index = 0; index < length; ++index)
              this.assemblyReferenceTable[index] = new ModuleReader.AssemblyReferenceRow((ModuleReader.ITableReader) this);
          }
          return this.assemblyReferenceTable;
        }
      }

      public ModuleReader.FieldRow[] Field
      {
        get
        {
          if (this.fieldTable == null)
          {
            int length = this.Initialize(4);
            this.fieldTable = new ModuleReader.FieldRow[length];
            for (int index = 0; index < length; ++index)
              this.fieldTable[index] = new ModuleReader.FieldRow((ModuleReader.ITableReader) this);
          }
          return this.fieldTable;
        }
      }

      public ModuleReader.FieldPointerRow[] FieldPointer
      {
        get
        {
          if (this.fieldPointerTable == null)
          {
            int length = this.Initialize(3);
            this.fieldPointerTable = new ModuleReader.FieldPointerRow[length];
            for (int index = 0; index < length; ++index)
              this.fieldPointerTable[index] = new ModuleReader.FieldPointerRow((ModuleReader.ITableReader) this);
          }
          return this.fieldPointerTable;
        }
      }

      public ModuleReader.FileRow[] File
      {
        get
        {
          if (this.fileTable == null)
          {
            int length = this.Initialize(38);
            this.fileTable = new ModuleReader.FileRow[length];
            for (int index = 0; index < length; ++index)
              this.fileTable[index] = new ModuleReader.FileRow((ModuleReader.ITableReader) this);
          }
          return this.fileTable;
        }
      }

      public ModuleReader.MemberReferenceRow[] MemberReference
      {
        get
        {
          if (this.memberReferenceTable == null)
          {
            int length = this.Initialize(10);
            this.memberReferenceTable = new ModuleReader.MemberReferenceRow[length];
            for (int index = 0; index < length; ++index)
              this.memberReferenceTable[index] = new ModuleReader.MemberReferenceRow((ModuleReader.ITableReader) this);
          }
          return this.memberReferenceTable;
        }
      }

      public ModuleReader.MethodRow[] Method
      {
        get
        {
          if (this.methodTable == null)
          {
            int length = this.Initialize(6);
            this.methodTable = new ModuleReader.MethodRow[length];
            for (int index = 0; index < length; ++index)
              this.methodTable[index] = new ModuleReader.MethodRow((ModuleReader.ITableReader) this);
          }
          return this.methodTable;
        }
      }

      public ModuleReader.MethodPointerRow[] MethodPointer
      {
        get
        {
          if (this.methodPointerTable == null)
          {
            int length = this.Initialize(5);
            this.methodPointerTable = new ModuleReader.MethodPointerRow[length];
            for (int index = 0; index < length; ++index)
              this.methodPointerTable[index] = new ModuleReader.MethodPointerRow((ModuleReader.ITableReader) this);
          }
          return this.methodPointerTable;
        }
      }

      public ModuleReader.ModuleReferenceRow[] ModuleReference
      {
        get
        {
          if (this.moduleReferenceTable == null)
          {
            int length = this.Initialize(26);
            this.moduleReferenceTable = new ModuleReader.ModuleReferenceRow[length];
            for (int index = 0; index < length; ++index)
              this.moduleReferenceTable[index] = new ModuleReader.ModuleReferenceRow((ModuleReader.ITableReader) this);
          }
          return this.moduleReferenceTable;
        }
      }

      public ModuleReader.NestedClassRow[] NestedClass
      {
        get
        {
          if (this.nestedClassTable == null)
          {
            int length = this.Initialize(41);
            this.nestedClassTable = new ModuleReader.NestedClassRow[length];
            for (int index = 0; index < length; ++index)
              this.nestedClassTable[index] = new ModuleReader.NestedClassRow((ModuleReader.ITableReader) this);
          }
          return this.nestedClassTable;
        }
      }

      public ModuleReader.SignatureRow[] Signature
      {
        get
        {
          if (this.signatureTable == null)
          {
            int length = this.Initialize(17);
            this.signatureTable = new ModuleReader.SignatureRow[length];
            for (int index = 0; index < length; ++index)
              this.signatureTable[index] = new ModuleReader.SignatureRow((ModuleReader.ITableReader) this);
          }
          return this.signatureTable;
        }
      }

      public ModuleReader.TypeRow[] Type
      {
        get
        {
          if (this.typeTable == null)
          {
            int length = this.Initialize(2);
            this.typeTable = new ModuleReader.TypeRow[length];
            for (int index = 0; index < length; ++index)
              this.typeTable[index] = new ModuleReader.TypeRow((ModuleReader.ITableReader) this);
          }
          return this.typeTable;
        }
      }

      public ModuleReader.TypeReferenceRow[] TypeReference
      {
        get
        {
          if (this.typeReferenceTable == null)
          {
            int length = this.Initialize(1);
            this.typeReferenceTable = new ModuleReader.TypeReferenceRow[length];
            for (int index = 0; index < length; ++index)
              this.typeReferenceTable[index] = new ModuleReader.TypeReferenceRow((ModuleReader.ITableReader) this);
          }
          return this.typeReferenceTable;
        }
      }

      public ModuleReader.TypeSpecificationRow[] TypeSpecification
      {
        get
        {
          if (this.typeSpecificationTable == null)
          {
            int length = this.Initialize(27);
            this.typeSpecificationTable = new ModuleReader.TypeSpecificationRow[length];
            for (int index = 0; index < length; ++index)
              this.typeSpecificationTable[index] = new ModuleReader.TypeSpecificationRow((ModuleReader.ITableReader) this);
          }
          return this.typeSpecificationTable;
        }
      }

      private sealed class TableHeader
      {
        public byte HeapSizes;
        public byte MajorVersion;
        public ulong MaskSorted;
        public ulong MaskValid;
        public byte MinorVersion;
        public int Reserved;
        public byte RowId;

        public TableHeader(ModuleReader.BinaryReader reader)
        {
          this.Reserved = reader.ReadInt32();
          this.MajorVersion = reader.ReadByte();
          this.MinorVersion = reader.ReadByte();
          this.HeapSizes = reader.ReadByte();
          this.RowId = reader.ReadByte();
          this.MaskValid = reader.ReadUInt64();
          this.MaskSorted = reader.ReadUInt64();
          if (this.MajorVersion != (byte) 1 || this.MinorVersion != (byte) 0)
            throw new ModuleReaderException("Invalid meta-data table header");
        }
      }
    }

    [StructLayout(LayoutKind.Sequential, Size = 1)]
    private struct TableType
    {
      public const int Module = 0;
      public const int TypeReference = 1;
      public const int Type = 2;
      public const int FieldPointer = 3;
      public const int Field = 4;
      public const int MethodPointer = 5;
      public const int Method = 6;
      public const int ParameterPointer = 7;
      public const int Parameter = 8;
      public const int InterfaceImplementation = 9;
      public const int MemberReference = 10;
      public const int Constant = 11;
      public const int CustomAttribute = 12;
      public const int FieldMarshal = 13;
      public const int Permission = 14;
      public const int ClassLayout = 15;
      public const int FieldLayout = 16;
      public const int Signature = 17;
      public const int EventMap = 18;
      public const int EventPointer = 19;
      public const int Event = 20;
      public const int PropertyMap = 21;
      public const int PropertyPointer = 22;
      public const int Property = 23;
      public const int MethodSemantics = 24;
      public const int MethodImplementation = 25;
      public const int ModuleReference = 26;
      public const int TypeSpecification = 27;
      public const int ImplementationMap = 28;
      public const int FieldRva = 29;
      public const int EncodingLog = 30;
      public const int EncodingMap = 31;
      public const int Assembly = 32;
      public const int AssemblyProcessor = 33;
      public const int AssemblyOperatingSystem = 34;
      public const int AssemblyReference = 35;
      public const int AssemblyReferenceProcessor = 36;
      public const int AssemblyReferenceOperatingSystem = 37;
      public const int File = 38;
      public const int ExportedType = 39;
      public const int ManifestResource = 40;
      public const int NestedClass = 41;
      public const int TypeTyPar = 42;
      public const int MethodTyPar = 43;
      public const int TypeOrTypeReference = 64;
      public const int HasConstant = 65;
      public const int CustomAttributeType = 66;
      public const int HasSemantic = 67;
      public const int ResolutionScope = 68;
      public const int HasFieldMarshal = 69;
      public const int HasDeclSecurity = 70;
      public const int MemberReferenceParent = 71;
      public const int MethodOrMethodReference = 72;
      public const int MemberForwarded = 73;
      public const int Implementation = 80;
      public const int HasCustomAttribute = 81;
      public const int UInt16 = 97;
      public const int UInt32 = 99;
      public const int String = 101;
      public const int Blob = 102;
      public const int Guid = 103;
      public const int UserString = 112;
      private static int[] typeOrTypeReference = new int[3]
      {
        2,
        1,
        27
      };
      private static int[] hasConstant = new int[3]
      {
        4,
        8,
        23
      };
      private static int[] customAttributeType = new int[5]
      {
        1,
        2,
        6,
        10,
        112
      };
      private static int[] hasSemantic = new int[2]
      {
        20,
        23
      };
      private static int[] resolutionScope = new int[4]
      {
        0,
        26,
        35,
        1
      };
      private static int[] hasFieldMarshal = new int[2]
      {
        4,
        8
      };
      private static int[] hasDeclSecurity = new int[3]
      {
        2,
        6,
        32
      };
      private static int[] memberReferenceParent = new int[5]
      {
        2,
        1,
        26,
        6,
        27
      };
      private static int[] methodOrMethodReference = new int[2]
      {
        6,
        10
      };
      private static int[] memberForwarded = new int[2]
      {
        4,
        6
      };
      private static int[] implementation = new int[3]
      {
        38,
        35,
        39
      };
      private static int[] hasCustomAttribute = new int[19]
      {
        6,
        4,
        1,
        2,
        8,
        9,
        10,
        0,
        14,
        23,
        20,
        17,
        26,
        27,
        32,
        35,
        38,
        39,
        40
      };

      public static int[] CodedTokenList(int type)
      {
        switch (type)
        {
          case 64:
            return ModuleReader.TableType.typeOrTypeReference;
          case 65:
            return ModuleReader.TableType.hasConstant;
          case 66:
            return ModuleReader.TableType.customAttributeType;
          case 67:
            return ModuleReader.TableType.hasSemantic;
          case 68:
            return ModuleReader.TableType.resolutionScope;
          case 69:
            return ModuleReader.TableType.hasFieldMarshal;
          case 70:
            return ModuleReader.TableType.hasDeclSecurity;
          case 71:
            return ModuleReader.TableType.memberReferenceParent;
          case 72:
            return ModuleReader.TableType.methodOrMethodReference;
          case 73:
            return ModuleReader.TableType.memberForwarded;
          case 80:
            return ModuleReader.TableType.implementation;
          case 81:
            return ModuleReader.TableType.hasCustomAttribute;
          default:
            throw new ModuleReaderException("Invalid reference token.");
        }
      }
    }

    private sealed class ThisParameterInfo : ParameterInfo
    {
      private Type parameterType;

      public ThisParameterInfo(Type parameterType) => this.parameterType = parameterType;

      public override string Name => "0";

      public override Type ParameterType => this.parameterType;

      public override int Position => -1;
    }

    private struct TypeReferenceRow
    {
      public int ResolutionScope;
      public int Name;
      public int Namespace;

      public TypeReferenceRow(ModuleReader.ITableReader reader)
      {
        this.ResolutionScope = reader.ReadCodedToken(68);
        this.Name = reader.ReadString();
        this.Namespace = reader.ReadString();
      }
    }

    private struct TypeRow
    {
      public uint Flags;
      public int Name;
      public int Namespace;
      public int Extends;
      public int Fields;
      public int Methods;

      public TypeRow(ModuleReader.ITableReader reader)
      {
        this.Flags = reader.ReadUInt32();
        this.Name = reader.ReadString();
        this.Namespace = reader.ReadString();
        this.Extends = reader.ReadCodedToken(64);
        this.Fields = reader.ReadToken(4);
        this.Methods = reader.ReadToken(6);
      }
    }

    private struct TypeSpecificationRow
    {
      public int Signature;

      public TypeSpecificationRow(ModuleReader.ITableReader reader) => this.Signature = reader.ReadByteArray();
    }
  }
}
