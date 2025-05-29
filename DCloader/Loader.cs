using System;
using System.IO.Ports;

namespace DCloader
{
    public abstract class Loader
    {
        protected SerialPort serialPort;

        public bool IsConnected => serialPort != null && serialPort.IsOpen;

        // 🔹 **確保事件為 `public` 或 `protected`，允許子類別使用**
        public event Action<string, string> OnVoltageCurrentRead;

        public Loader(string portName, int baudRate = 9600)
        {
            serialPort = new SerialPort
            {
                PortName = portName,
                BaudRate = baudRate,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Handshake = Handshake.RequestToSend,
                ReadTimeout = 1000
            };
        }

        public virtual void Connect()
        {
            if (!IsConnected)
            {
                serialPort.Open();
            }
        }

        public virtual void Disconnect()
        {
            if (IsConnected)
            {
                try
                {
                    serialPort.WriteLine("LOAD OFF"); // 確保負載機關閉
                }
                catch { }

                serialPort.Close();
            }
        }

        public abstract void Load();
        public abstract void Unload();

        // 🔹 **讓子類別可呼叫事件**
        protected void TriggerVoltageCurrentRead(string voltage, string current)
        {
            OnVoltageCurrentRead?.Invoke(voltage, current);
        }
    }
}
