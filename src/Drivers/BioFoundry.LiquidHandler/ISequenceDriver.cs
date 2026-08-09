
using System.Collections.Generic;

namespace BioFoundry.LiquidHandler
{
    public interface ISequenceDriver
    {
        void LoadAndRunProtocol(string protocolName, double timeoutInMin);

        void LoadProtocol(string protocolName, double timeoutInMin);

        void RunProtocol(double timeoutInMin);

        void SetVariables(Dictionary<string, string> variableValueDictionary);

        Dictionary<string, string> GetVariables(List<string> variablesToGet);

        void ContinueOnProtocolError(double timeoutInMin);

        void Stop();

        void ShutDown();

        void Pause(bool isPaused);
    }
}
