namespace DCloader
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.btnToggleConnection = new System.Windows.Forms.Button();
            this.lblVoltage = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblCurrentInput = new System.Windows.Forms.Label();
            this.txtCurrentInput = new System.Windows.Forms.TextBox();
            this.btnToggleLoad = new System.Windows.Forms.Button();
            this.lblTimeInput = new System.Windows.Forms.Label();
            this.txtTimeInput = new System.Windows.Forms.TextBox();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.txtShutdownVoltage = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtShutdownCurrent = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPort.Location = new System.Drawing.Point(51, 42);
            this.lblPort.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(201, 38);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "選擇COM埠：";
            // 
            // cmbPort
            // 
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(199, 41);
            this.cmbPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(180, 39);
            this.cmbPort.TabIndex = 1;
            // 
            // btnToggleConnection
            // 
            this.btnToggleConnection.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleConnection.Location = new System.Drawing.Point(421, 41);
            this.btnToggleConnection.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnToggleConnection.Name = "btnToggleConnection";
            this.btnToggleConnection.Size = new System.Drawing.Size(146, 39);
            this.btnToggleConnection.TabIndex = 2;
            this.btnToggleConnection.Text = "通訊連接\" (未連線時紅色) / \"通訊斷開\" (連線時綠色)";
            this.btnToggleConnection.UseVisualStyleBackColor = true;
            // 
            // lblVoltage
            // 
            this.lblVoltage.AutoSize = true;
            this.lblVoltage.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVoltage.Location = new System.Drawing.Point(51, 132);
            this.lblVoltage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(220, 38);
            this.lblVoltage.TabIndex = 3;
            this.lblVoltage.Text = "目標電壓:       V";
            // 
            // lblCurrent
            // 
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrent.Location = new System.Drawing.Point(434, 132);
            this.lblCurrent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(220, 38);
            this.lblCurrent.TabIndex = 4;
            this.lblCurrent.Text = "目標電流:       A";
            // 
            // lblCurrentInput
            // 
            this.lblCurrentInput.AutoSize = true;
            this.lblCurrentInput.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentInput.Location = new System.Drawing.Point(51, 310);
            this.lblCurrentInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentInput.Name = "lblCurrentInput";
            this.lblCurrentInput.Size = new System.Drawing.Size(200, 38);
            this.lblCurrentInput.TabIndex = 5;
            this.lblCurrentInput.Text = "抽載電流(A)：";
            // 
            // txtCurrentInput
            // 
            this.txtCurrentInput.Location = new System.Drawing.Point(199, 305);
            this.txtCurrentInput.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCurrentInput.Name = "txtCurrentInput";
            this.txtCurrentInput.Size = new System.Drawing.Size(148, 38);
            this.txtCurrentInput.TabIndex = 6;
            this.txtCurrentInput.TextChanged += new System.EventHandler(this.txtCurrentInput_TextChanged);
            // 
            // btnToggleLoad
            // 
            this.btnToggleLoad.Font = new System.Drawing.Font("Microsoft JhengHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnToggleLoad.Location = new System.Drawing.Point(199, 463);
            this.btnToggleLoad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnToggleLoad.Name = "btnToggleLoad";
            this.btnToggleLoad.Size = new System.Drawing.Size(368, 77);
            this.btnToggleLoad.TabIndex = 7;
            this.btnToggleLoad.Text = "啟動負載\" (紅色) / \"停止負載\" (綠色)";
            this.btnToggleLoad.UseVisualStyleBackColor = true;
            // 
            // lblTimeInput
            // 
            this.lblTimeInput.AutoSize = true;
            this.lblTimeInput.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeInput.Location = new System.Drawing.Point(434, 310);
            this.lblTimeInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTimeInput.Name = "lblTimeInput";
            this.lblTimeInput.Size = new System.Drawing.Size(209, 38);
            this.lblTimeInput.TabIndex = 8;
            this.lblTimeInput.Text = "抽載時間(秒)：";
            // 
            // txtTimeInput
            // 
            this.txtTimeInput.Location = new System.Drawing.Point(581, 310);
            this.txtTimeInput.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTimeInput.Name = "txtTimeInput";
            this.txtTimeInput.Size = new System.Drawing.Size(148, 38);
            this.txtTimeInput.TabIndex = 9;
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountdown.Location = new System.Drawing.Point(434, 386);
            this.lblCountdown.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(250, 38);
            this.lblCountdown.TabIndex = 10;
            this.lblCountdown.Text = "剩餘時間：--:--:--";
            // 
            // txtShutdownVoltage
            // 
            this.txtShutdownVoltage.Location = new System.Drawing.Point(199, 225);
            this.txtShutdownVoltage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtShutdownVoltage.Name = "txtShutdownVoltage";
            this.txtShutdownVoltage.Size = new System.Drawing.Size(148, 38);
            this.txtShutdownVoltage.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(51, 225);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 38);
            this.label1.TabIndex = 11;
            this.label1.Text = "截止電壓(V)：";
            this.label1.TextChanged += new System.EventHandler(this.label1_TextChanged);
            // 
            // txtShutdownCurrent
            // 
            this.txtShutdownCurrent.Location = new System.Drawing.Point(581, 222);
            this.txtShutdownCurrent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtShutdownCurrent.Name = "txtShutdownCurrent";
            this.txtShutdownCurrent.Size = new System.Drawing.Size(148, 38);
            this.txtShutdownCurrent.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(434, 222);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 38);
            this.label2.TabIndex = 13;
            this.label2.Text = "截止電流(A)：";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 579);
            this.Controls.Add(this.txtShutdownCurrent);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtShutdownVoltage);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.txtTimeInput);
            this.Controls.Add(this.lblTimeInput);
            this.Controls.Add(this.btnToggleLoad);
            this.Controls.Add(this.txtCurrentInput);
            this.Controls.Add(this.lblCurrentInput);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.lblVoltage);
            this.Controls.Add(this.btnToggleConnection);
            this.Controls.Add(this.cmbPort);
            this.Controls.Add(this.lblPort);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button btnToggleConnection;
        private System.Windows.Forms.Label lblVoltage;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblCurrentInput;
        private System.Windows.Forms.TextBox txtCurrentInput;
        public System.Windows.Forms.Button btnToggleLoad;
        private System.Windows.Forms.Label lblTimeInput;
        private System.Windows.Forms.TextBox txtTimeInput;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.TextBox txtShutdownVoltage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtShutdownCurrent;
        private System.Windows.Forms.Label label2;
    }
}

