 
namespace Reflector.Disassembler
{
  public class ExceptionHandler
  {
    private System.Type catchType;
    private int filterOffset;
    private int handlerLength;
    private int handlerOffset;
    private int tryLength;
    private int tryOffset;
    private ExceptionHandlerType type;

    internal ExceptionHandler(
      ExceptionHandlerType type,
      int tryOffset,
      int tryLength,
      int handlerOffset,
      int handlerLength)
    {
      this.type = type;
      this.tryOffset = tryOffset;
      this.tryLength = tryLength;
      this.handlerOffset = handlerOffset;
      this.handlerLength = handlerLength;
    }

    internal ExceptionHandler(
      ExceptionHandlerType type,
      int tryOffset,
      int tryLength,
      int handlerOffset,
      int handlerLength,
      int filterOffset)
      : this(type, tryOffset, tryLength, handlerOffset, handlerLength)
    {
      this.filterOffset = filterOffset;
    }

    internal ExceptionHandler(
      ExceptionHandlerType type,
      int tryOffset,
      int tryLength,
      int handlerOffset,
      int handlerLength,
      System.Type catchType)
      : this(type, tryOffset, tryLength, handlerOffset, handlerLength)
    {
      this.catchType = catchType;
    }

    public System.Type CatchType => this.catchType;

    public int FilterOffset => this.filterOffset;

    public int HandlerLength => this.handlerLength;

    public int HandlerOffset => this.handlerOffset;

    public int TryLength => this.tryLength;

    public int TryOffset => this.tryOffset;

    public ExceptionHandlerType Type => this.type;
  }
}
