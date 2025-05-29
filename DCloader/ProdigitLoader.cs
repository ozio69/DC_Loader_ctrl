using System;
using System.Threading;

namespace DCloader
{
    public class ProdigitLoader : Loader
    {
        public ProdigitLoader(string portName) : base(portName) { }

        public override void Load()
        {
            if (!IsConnected) return;

            try
            {
                serialPort.WriteLine("LOAD ON");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Load 啟動失敗: {ex.Message}");
            }
        }

        public override void Unload()
        {
            if (!IsConnected) return;

            try
            {
                serialPort.WriteLine("LOAD OFF");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unload 失敗: {ex.Message}");
            }
        }

        // 🔹 **新增 SetCurrent 方法**
        public void SetCurrent(decimal currentValue)
        {
            if (!IsConnected) return;

            string formattedCurrent = currentValue.ToString("F5");

            try
            {
                serialPort.WriteLine("PRESET CC");
                Thread.Sleep(300);

                serialPort.WriteLine($"CURR:HIGH {formattedCurrent}");
                Thread.Sleep(300);

                serialPort.WriteLine("CURR:HIGH?");
                Thread.Sleep(200);
                string currentResponse = serialPort.ReadLine().Trim();

                if (decimal.TryParse(currentResponse, out decimal readCurrent))
                {
                    decimal lowerBound = currentValue * 0.9m;
                    decimal upperBound = currentValue * 1.1m;

                    if (readCurrent < lowerBound || readCurrent > upperBound)
                    {
                        throw new Exception($"電流設定失敗! 目標: {formattedCurrent} A, 實際: {readCurrent} A");
                    }
                }
                else
                {
                    throw new Exception($"電流設定失敗! 負載機回應: {currentResponse}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SetCurrent 錯誤: {ex.Message}");
            }
        }
        // 🔹 **確保 ReadVoltageAndCurrent() 方法存在且為 `public`**
        public void ReadVoltageAndCurrent()
        {
            if (!IsConnected) return;

            try
            {
                serialPort.WriteLine("MEAS:VOLT?");
                Thread.Sleep(100);
                string voltage = serialPort.ReadLine().Trim();

                serialPort.WriteLine("MEAS:CURR?");
                Thread.Sleep(100);
                string current = serialPort.ReadLine().Trim();

                // 🔹 **使用基類的 `TriggerVoltageCurrentRead()` 來觸發事件**
                TriggerVoltageCurrentRead(voltage, current);
            }
            catch
            {
                TriggerVoltageCurrentRead("--", "--");
            }
        }
    }
}
