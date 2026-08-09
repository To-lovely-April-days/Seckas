using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servo.Shuttle.Driver.Comon
{
    public interface IComserial
    {
        int ReadBuf(byte[] buf, int offset, int count);
        void WriteBuf(byte[] buf, int offSet, int count);
        string ReadLine();
        void WriteLine(string str);
        string Com_port { get; set; }
        int Com_Speed { get; set; }
        int Read_Timeout { get; set; }
        int Write_Timeout { get; set; }
        string NewLine { get; set; }
        bool Open();
        bool Close();
        bool IsOpen();
    }
}
