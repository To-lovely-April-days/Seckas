
using Reflector.Disassembler;
using System;
using System.Reflection;

namespace Sagian.TestingFramework.Reporting
{
  internal sealed class AssemblyProvider : IAssemblyProvider
  {
    public Assembly Load(string assemblyName) => Assembly.Load(assemblyName);

    public Assembly[] GetAssemblies() => throw new NotImplementedException();
  }
}
