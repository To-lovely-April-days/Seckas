using Modbus.Device;
using Modbus.Serial;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO.Ports;
using System.Linq;

namespace Centrifuge.Driver
{
    public class ModBus
    {
        /// <summary>
        /// 串口实例
        /// </summary>
        public SerialPort serialPort = new SerialPort();

        /// <summary>
        /// IModbusSerialMaster实例
        /// </summary>
        public ModbusSerialMaster modbusSerialMaster;
       

        public ModBus(string PortName)
        {
            serialPort.PortName = PortName;
            serialPort.BaudRate = 9600;
            serialPort.Parity = Parity.Even;
            serialPort.DataBits = 7;
            serialPort.StopBits = StopBits.One;
        
            serialPort.Open();

            var masterAdapter = new SerialPortAdapter(serialPort);
            modbusSerialMaster = ModbusSerialMaster.CreateAscii(masterAdapter);
        }

        /// <summary>
        /// 写入单个线圈
        /// </summary>
        public void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value)
        {
            modbusSerialMaster.WriteSingleCoil(slaveAddress, coilAddress, value);
        }

        /// <summary>
        /// 批量写入线圈
        /// </summary>
        public void WriteArrayCoil(string str,byte slaveAddress, ushort coilAddress)
        {
            List<string> strList = str.Split(' ').ToList();

            List<bool> result = new List<bool>();

            strList.ForEach(m => result.Add(m.Equals("true", StringComparison.OrdinalIgnoreCase) || m.Equals("1", StringComparison.OrdinalIgnoreCase)));

            modbusSerialMaster.WriteMultipleCoils(slaveAddress, coilAddress, result.ToArray());
        }

        /// <summary>
        /// 写入单个寄存器
        /// </summary>
        /// <param name="str"></param>
        public void WriteSingleRegister(string str, byte slaveAddress, ushort registerAddress)
        {
            ushort result = Convert.ToUInt16(str);

            modbusSerialMaster.WriteSingleRegister(slaveAddress, registerAddress, result);
        }

        /// <summary>
        /// 批量写入寄存器
        /// </summary>
        public void WriteArrayRegister(string str, byte slaveAddress, ushort startAddress)
        {
            List<string> strList = str.Split(' ').ToList();

            List<ushort> result = new List<ushort>();

            strList.ForEach(m => result.Add(Convert.ToUInt16(m)));

            modbusSerialMaster.WriteMultipleRegisters(slaveAddress, startAddress, result.ToArray());
        }

        /// <summary>
        /// 读取输出线圈
        /// </summary>
        /// <returns></returns>
        public bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return modbusSerialMaster.ReadCoils(slaveAddress, startAddress, numberOfPoints);
        }

        /// <summary>
        /// 读取输入线圈
        /// </summary>
        /// <returns></returns>
        public bool[] ReadInputs(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return modbusSerialMaster.ReadInputs(slaveAddress, startAddress, numberOfPoints);
        }

        /// <summary>
        /// 读取保持型寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="coilAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public ushort[] ReadHoldingRegisters(byte slaveAddress, ushort coilAddress, ushort numberOfPoints)
        {
            return modbusSerialMaster.ReadHoldingRegisters(slaveAddress, coilAddress, numberOfPoints);
        }

        /// <summary>
        /// 读取输入寄存器
        /// </summary>
        /// <returns></returns>
        public ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return modbusSerialMaster.ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);
        }
    }
}
