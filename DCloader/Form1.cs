using System;
using System.IO.Ports;
using System.Windows.Forms;
using System.Drawing;
// 測試 Git 是否能偵測這次變更
namespace DCloader
{
    public partial class Form1 : Form
    {
        private Loader loader;
        private System.Timers.Timer readTimer;
        private System.Windows.Forms.Timer countdownTimer;
        private bool isLoadOn = false;
        private int remainingSeconds = 0;
        private int initialTimeInSeconds = 0; // 初始輸入秒數
        private bool isPaused = false; // 判斷是否是暫停狀態
        private bool isShutdownTriggered = false;


        public Form1()
        {
            InitializeComponent();
            this.Text = "DC Loader 34000 控制介面";  // ✅ 修改這行為你要的標題
            LoadAvailablePorts();
            InitializeUI();
        }

        private void LoadAvailablePorts()
        {
            cmbPort.Items.AddRange(SerialPort.GetPortNames());
            if (cmbPort.Items.Count > 0)
                cmbPort.SelectedIndex = 0;
        }

        private void InitializeUI()
        {
            btnToggleConnection.Text = "通訊連接";
            btnToggleConnection.BackColor = Color.LightSkyBlue;
            btnToggleConnection.Click += BtnToggleConnection_Click;

            btnToggleLoad.Text = "啟動負載";
            btnToggleLoad.BackColor = Color.LightPink;
            btnToggleLoad.Click += BtnToggleLoad_Click;

            lblVoltage.Text = "目標電壓: -- V";
            lblCurrent.Text = "目標電流: -- A";
            lblCountdown.Text = "剩餘時間： --:--:--";

            countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        private void BtnToggleConnection_Click(object sender, EventArgs e)
        {
            if (loader == null || !loader.IsConnected)
            {
                //RefreshAvailablePorts();
                ConnectLoader();
            }
            else
            {
                DisconnectLoader();
            }
        }

        private void ConnectLoader()
        {
            if (cmbPort.SelectedItem == null)
            {
                MessageBox.Show("請選擇 COM 埠!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                loader = new ProdigitLoader(cmbPort.SelectedItem.ToString());
                loader.Connect();

                // 🔹 **正確訂閱事件**
                loader.OnVoltageCurrentRead += UpdateVoltageAndCurrentUI;

                btnToggleConnection.Text = "通訊斷開";
                btnToggleConnection.BackColor = Color.LightGreen;

                readTimer = new System.Timers.Timer(1000);
                readTimer.Elapsed += (s, e) =>
                {
                    if (loader is ProdigitLoader prodigitLoader)
                    {
                        prodigitLoader.ReadVoltageAndCurrent(); // 🔹 **正確呼叫**
                    }
                };
                readTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"連接失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void DisconnectLoader()
        {
            loader?.Disconnect();
            readTimer?.Stop();

            btnToggleConnection.Text = "通訊連接";
            btnToggleConnection.BackColor = Color.LightPink;
            lblVoltage.Text = "目標電壓: -- V";
            lblCurrent.Text = "目標電流: -- A";

            // 🔹 **通訊斷開時，清除剩餘時間**
            remainingSeconds = 0;
            initialTimeInSeconds = 0;
            lblCountdown.Text = "剩餘時間: --:--:--";
            isPaused = false; // **重置暫停狀態**
        }

        private void BtnToggleLoad_Click(object sender, EventArgs e)
        {
            if (loader == null || !loader.IsConnected)
            {
                MessageBox.Show("請先連接 RS232!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtCurrentInput.Text, out decimal currentValue))
            {
                MessageBox.Show("請輸入有效的電流值! (格式: 1.00000)", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isLoadOn) // 啟動負載
            {
                try
                {
                    // 🔹 **確保 loader 是 ProdigitLoader 類型，才能正確呼叫 SetCurrent()**
                    if (loader is ProdigitLoader prodigitLoader)
                    {
                        prodigitLoader.SetCurrent(currentValue);
                    }
                    else
                    {
                        MessageBox.Show("無法設定電流，Loader 物件類型錯誤!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    loader.Load();
                    isLoadOn = true;
                    btnToggleLoad.Text = "停止負載";
                    btnToggleLoad.BackColor = Color.LightSkyBlue;

                    if (!isPaused)
                    {
                        string timeInput = txtTimeInput.Text.Trim();

                        if (string.IsNullOrEmpty(timeInput))
                        {
                            initialTimeInSeconds = 0;
                            remainingSeconds = 0;
                            lblCountdown.Text = "無時間限制";
                        }
                        else
                        {
                            if (!int.TryParse(timeInput, out int inputSeconds) || inputSeconds < 0)
                            {
                                MessageBox.Show("請輸入正確的時間 (0 - 9999 秒)!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtTimeInput.Clear();
                                StopLoadAndResetUI();
                                return;
                            }

                            if (inputSeconds > 9999)
                            {
                                MessageBox.Show("輸入時間超過最大值 9999 秒，請重新輸入!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtTimeInput.Clear();
                                StopLoadAndResetUI();
                                return;
                            }

                            initialTimeInSeconds = inputSeconds;
                            remainingSeconds = initialTimeInSeconds;
                        }
                    }

                    if (remainingSeconds > 0)
                    {
                        countdownTimer.Start();
                        lblCountdown.Text = FormatTime(remainingSeconds);
                    }
                    else
                    {
                        lblCountdown.Text = "無時間限制";
                    }

                    isPaused = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"設定負載失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                loader.Unload();
                isLoadOn = false;
                btnToggleLoad.Text = "啟動負載";
                btnToggleLoad.BackColor = Color.LightPink;
                countdownTimer.Stop();

                if (remainingSeconds == 0)
                {
                    ResetToConnectedState();
                }
                else
                {
                    isPaused = true;
                }
            }
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                lblCountdown.Text = FormatTime(remainingSeconds);
            }

            if (remainingSeconds <= 0) // 倒數歸零時自動停止負載
            {
                loader.Unload();
                isLoadOn = false;
                btnToggleLoad.Text = "啟動負載";
                btnToggleLoad.BackColor = Color.LightPink;
                countdownTimer.Stop();

                ResetToConnectedState(); // **時間歸零後，恢復初始狀態**
            }
        }

        private void UpdateVoltageAndCurrentUI(string voltageStr, string currentStr)
        {
            Invoke(new Action(() =>
            {
                lblVoltage.Text = $"目標電壓: {voltageStr} V";
                lblCurrent.Text = $"目標電流: {currentStr} A";

                // ⚠️ 若未啟動負載，不用判斷
                if (!isLoadOn) return;

                // 🧪 嘗試解析電壓與電流
                bool voltageOk = decimal.TryParse(voltageStr, out decimal actualVoltage);
                bool currentOk = decimal.TryParse(currentStr, out decimal actualCurrent);

                if (!voltageOk || !currentOk) return;

                // ✨ 取得截止電壓（允許空白）
                decimal shutdownVoltage = 0;
                if (decimal.TryParse(txtShutdownVoltage.Text.Trim(), out decimal sv))
                    shutdownVoltage = sv;

                // ✨ 取得截止電流（允許空白）
                decimal shutdownCurrent = 0;
                if (decimal.TryParse(txtShutdownCurrent.Text.Trim(), out decimal sc))
                    shutdownCurrent = sc;

                // ⚠️ 判斷是否觸發截止條件
                if ((shutdownVoltage > 0 && actualVoltage < shutdownVoltage) ||
                    (shutdownCurrent > 0 && actualCurrent < shutdownCurrent))
                {
                    // 停止負載
                    loader.Unload();
                    isLoadOn = false;
                    btnToggleLoad.Text = "啟動負載";
                    btnToggleLoad.BackColor = Color.LightPink;
                    countdownTimer.Stop();
                    isShutdownTriggered = true;
                    remainingSeconds = 0;
                    initialTimeInSeconds = 0;
                    isPaused = false;
                    lblCountdown.Text = "剩餘時間: --:--:--";

                    MessageBox.Show("已達截止條件，自動停止負載。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (remainingSeconds == 0 || isShutdownTriggered)
                    {
                        ResetToConnectedState();
                        isShutdownTriggered = false; // ✅ 用完即清除
                    }
                    else
                    {
                        isPaused = true;
                    }
                }
            }));
        }

        private void StopLoadAndResetUI()
        {
            if (isLoadOn)
            {
                loader.Unload();
                isLoadOn = false;
            }

            btnToggleLoad.Text = "啟動負載";
            btnToggleLoad.BackColor = Color.LightPink;
            lblCountdown.Text = "剩餘時間: --:--:--";

            countdownTimer.Stop();
            remainingSeconds = 0;
            initialTimeInSeconds = 0;
            isPaused = false;
        }
        private void ResetToConnectedState()
        {
            // 🔹 **確保負載關閉**
            loader.Unload();

            // 🔹 **重置 UI 控件**
            btnToggleLoad.Text = "啟動負載";
            btnToggleLoad.BackColor = Color.LightPink;
            lblCountdown.Text = "剩餘時間: --:--:--";

            // 🔹 **重置變數**
            remainingSeconds = 0;
            initialTimeInSeconds = 0;
            isPaused = false;
        }
        private string FormatTime(int totalSeconds)
        {
            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int seconds = totalSeconds % 60;
            return $"剩餘時間：{hours:D2}:{minutes:D2}:{seconds:D2}";
        }

        private void txtCurrentInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
