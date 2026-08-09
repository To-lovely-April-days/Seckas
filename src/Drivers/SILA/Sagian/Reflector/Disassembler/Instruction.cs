 
using System.Reflection.Emit;

namespace Reflector.Disassembler
{
  public sealed class Instruction
  {
    private OpCode code;
    private ModuleReader moduleReader;
    private int offset;
    private object operand;
    private byte[] operandData;

    internal Instruction(
      ModuleReader moduleReader,
      int offset,
      OpCode code,
      object operand,
      byte[] operandData)
    {
      this.moduleReader = moduleReader;
      this.offset = offset;
      this.code = code;
      this.operand = operand;
      this.operandData = operandData;
    }

    public byte[] GetOperandData() => this.operandData;

    public OpCode Code => this.code;

    public int Offset => this.offset;

    public object Operand
    {
      get
      {
        switch (this.code.OperandType)
        {
          case OperandType.InlineField:
          case OperandType.InlineMethod:
          case OperandType.InlineSig:
          case OperandType.InlineTok:
          case OperandType.InlineType:
            return this.moduleReader.ResolveToken((int) this.operand);
          default:
            return this.operand;
        }
      }
    }
  }
}
