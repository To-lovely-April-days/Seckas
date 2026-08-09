 
using System;

namespace Reflector.Disassembler
{
  public sealed class MethodBody
  {
    private int codeSize;
    private ExceptionHandler[] exceptions;
    private Instruction[] instructions;
    private int localVarSigToken;
    private int maxStack;
    private ModuleReader moduleReader;

    internal MethodBody(
      ModuleReader moduleReader,
      int codeSize,
      int maxStack,
      int localVarSigToken,
      ExceptionHandler[] exceptions,
      Instruction[] instructions)
    {
      this.moduleReader = moduleReader;
      this.codeSize = codeSize;
      this.maxStack = maxStack;
      this.localVarSigToken = localVarSigToken;
      this.exceptions = exceptions;
      this.instructions = instructions;
    }

    public ExceptionHandler[] GetExceptions() => this.exceptions;

    public Instruction[] GetInstructions() => this.instructions;

    public Type[] GetLocals() => this.moduleReader.DecodeLocalVariableSignature(this.localVarSigToken);

    public int CodeSize => this.codeSize;

    public int MaxStack => this.maxStack;
  }
}
