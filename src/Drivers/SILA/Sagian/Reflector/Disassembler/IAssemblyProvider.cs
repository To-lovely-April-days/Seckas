 

using System.Reflection;

namespace Reflector.Disassembler
{
  public interface IAssemblyProvider
  {
    Assembly[] GetAssemblies();

    Assembly Load(string assemblyName);
  }
}
