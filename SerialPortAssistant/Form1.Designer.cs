namespace SerialPortAssistant
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            // ============================================================
            // 串口设置区控件
            // ============================================================
            this.grpSerialSettings = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPortName = new System.Windows.Forms.ComboBox();
            this.lblBaudRate = new System.Windows.Forms.Label();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.lblDataBits = new System.Windows.Forms.Label();
            this.cmbDataBits = new System.Windows.Forms.ComboBox();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.cmbStopBits = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.cmbParity = new System.Windows.Forms.ComboBox();
            this.btnRefreshPorts = new System.Windows.Forms.Button();

            // ============================================================
            // 操作控制区控件
            // ============================================================
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.btnOpenClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // ============================================================
            // 接收区控件
            // ============================================================
            this.grpReceive = new System.Windows.Forms.GroupBox();
            this.txtReceive = new System.Windows.Forms.TextBox();
            this.btnClearReceive = new System.Windows.Forms.Button();
            this.chkReceiveHex = new System.Windows.Forms.CheckBox();
            this.lblReceiveCount = new System.Windows.Forms.Label();

            // ============================================================
            // 发送区控件
            // ============================================================
            this.grpSend = new System.Windows.Forms.GroupBox();
            this.txtSend = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnClearSend = new System.Windows.Forms.Button();
            this.chkSendHex = new System.Windows.Forms.CheckBox();
            this.lblSendCount = new System.Windows.Forms.Label();

            this.grpSerialSettings.SuspendLayout();
            this.grpControl.SuspendLayout();
            this.grpReceive.SuspendLayout();
            this.grpSend.SuspendLayout();
            this.SuspendLayout();

            // ============================================================
            // grpSerialSettings - 串口设置分组框
            // ============================================================
            this.grpSerialSettings.Controls.Add(this.btnRefreshPorts);
            this.grpSerialSettings.Controls.Add(this.lblPort);
            this.grpSerialSettings.Controls.Add(this.cmbPortName);
            this.grpSerialSettings.Controls.Add(this.lblBaudRate);
            this.grpSerialSettings.Controls.Add(this.cmbBaudRate);
            this.grpSerialSettings.Controls.Add(this.lblDataBits);
            this.grpSerialSettings.Controls.Add(this.cmbDataBits);
            this.grpSerialSettings.Controls.Add(this.lblStopBits);
            this.grpSerialSettings.Controls.Add(this.cmbStopBits);
            this.grpSerialSettings.Controls.Add(this.lblParity);
            this.grpSerialSettings.Controls.Add(this.cmbParity);
            this.grpSerialSettings.Location = new System.Drawing.Point(12, 12);
            this.grpSerialSettings.Name = "grpSerialSettings";
            this.grpSerialSettings.Size = new System.Drawing.Size(220, 280);
            this.grpSerialSettings.TabIndex = 0;
            this.grpSerialSettings.TabStop = false;
            this.grpSerialSettings.Text = "串口设置";

            // lblPort - 端口号标签
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(15, 30);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(50, 13);
            this.lblPort.Text = "端口号：";

            // cmbPortName - 端口号下拉框
            this.cmbPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPortName.FormattingEnabled = true;
            this.cmbPortName.Location = new System.Drawing.Point(80, 27);
            this.cmbPortName.Name = "cmbPortName";
            this.cmbPortName.Size = new System.Drawing.Size(120, 21);
            this.cmbPortName.TabIndex = 1;

            // btnRefreshPorts - 刷新端口按钮
            this.btnRefreshPorts.Location = new System.Drawing.Point(80, 55);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(120, 25);
            this.btnRefreshPorts.TabIndex = 2;
            this.btnRefreshPorts.Text = "刷新端口";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);

            // lblBaudRate - 波特率标签
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.Location = new System.Drawing.Point(15, 92);
            this.lblBaudRate.Name = "lblBaudRate";
            this.lblBaudRate.Size = new System.Drawing.Size(50, 13);
            this.lblBaudRate.Text = "波特率：";

            // cmbBaudRate - 波特率下拉框
            this.cmbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Items.AddRange(new object[] {
                "1200", "2400", "4800", "9600", "19200",
                "38400", "57600", "115200", "230400", "460800", "921600"
            });
            this.cmbBaudRate.Location = new System.Drawing.Point(80, 89);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(120, 21);
            this.cmbBaudRate.TabIndex = 3;

            // lblDataBits - 数据位标签
            this.lblDataBits.AutoSize = true;
            this.lblDataBits.Location = new System.Drawing.Point(15, 127);
            this.lblDataBits.Name = "lblDataBits";
            this.lblDataBits.Size = new System.Drawing.Size(50, 13);
            this.lblDataBits.Text = "数据位：";

            // cmbDataBits - 数据位下拉框
            this.cmbDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDataBits.FormattingEnabled = true;
            this.cmbDataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            this.cmbDataBits.Location = new System.Drawing.Point(80, 124);
            this.cmbDataBits.Name = "cmbDataBits";
            this.cmbDataBits.Size = new System.Drawing.Size(120, 21);
            this.cmbDataBits.TabIndex = 4;

            // lblStopBits - 停止位标签
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Location = new System.Drawing.Point(15, 162);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(50, 13);
            this.lblStopBits.Text = "停止位：";

            // cmbStopBits - 停止位下拉框
            this.cmbStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStopBits.FormattingEnabled = true;
            this.cmbStopBits.Items.AddRange(new object[] { "1", "1.5", "2" });
            this.cmbStopBits.Location = new System.Drawing.Point(80, 159);
            this.cmbStopBits.Name = "cmbStopBits";
            this.cmbStopBits.Size = new System.Drawing.Size(120, 21);
            this.cmbStopBits.TabIndex = 5;

            // lblParity - 校验位标签
            this.lblParity.AutoSize = true;
            this.lblParity.Location = new System.Drawing.Point(15, 197);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(50, 13);
            this.lblParity.Text = "校验位：";

            // cmbParity - 校验位下拉框
            this.cmbParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParity.FormattingEnabled = true;
            this.cmbParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            this.cmbParity.Location = new System.Drawing.Point(80, 194);
            this.cmbParity.Name = "cmbParity";
            this.cmbParity.Size = new System.Drawing.Size(120, 21);
            this.cmbParity.TabIndex = 6;

            // ============================================================
            // grpControl - 操作控制分组框
            // ============================================================
            this.grpControl.Controls.Add(this.btnOpenClose);
            this.grpControl.Controls.Add(this.lblStatus);
            this.grpControl.Location = new System.Drawing.Point(12, 300);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(220, 100);
            this.grpControl.TabIndex = 1;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "操作控制";

            // btnOpenClose - 打开/关闭串口按钮
            this.btnOpenClose.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenClose.Location = new System.Drawing.Point(15, 25);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(185, 40);
            this.btnOpenClose.TabIndex = 0;
            this.btnOpenClose.Text = "打开串口";
            this.btnOpenClose.UseVisualStyleBackColor = true;
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);

            // lblStatus - 串口状态标签
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(15, 73);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(80, 13);
            this.lblStatus.Text = "状态：已关闭";

            // ============================================================
            // grpReceive - 接收区分组框
            // ============================================================
            this.grpReceive.Controls.Add(this.txtReceive);
            this.grpReceive.Controls.Add(this.btnClearReceive);
            this.grpReceive.Controls.Add(this.chkReceiveHex);
            this.grpReceive.Controls.Add(this.lblReceiveCount);
            this.grpReceive.Location = new System.Drawing.Point(250, 12);
            this.grpReceive.Name = "grpReceive";
            this.grpReceive.Size = new System.Drawing.Size(520, 230);
            this.grpReceive.TabIndex = 2;
            this.grpReceive.TabStop = false;
            this.grpReceive.Text = "数据接收区";

            // txtReceive - 接收数据文本框
            this.txtReceive.Location = new System.Drawing.Point(10, 20);
            this.txtReceive.Multiline = true;
            this.txtReceive.Name = "txtReceive";
            this.txtReceive.ReadOnly = true;
            this.txtReceive.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceive.Size = new System.Drawing.Size(500, 170);
            this.txtReceive.TabIndex = 0;
            this.txtReceive.BackColor = System.Drawing.Color.White;

            // btnClearReceive - 清空接收按钮
            this.btnClearReceive.Location = new System.Drawing.Point(10, 197);
            this.btnClearReceive.Name = "btnClearReceive";
            this.btnClearReceive.Size = new System.Drawing.Size(80, 25);
            this.btnClearReceive.TabIndex = 1;
            this.btnClearReceive.Text = "清空接收";
            this.btnClearReceive.UseVisualStyleBackColor = true;
            this.btnClearReceive.Click += new System.EventHandler(this.btnClearReceive_Click);

            // chkReceiveHex - 十六进制接收复选框
            this.chkReceiveHex.AutoSize = true;
            this.chkReceiveHex.Location = new System.Drawing.Point(110, 200);
            this.chkReceiveHex.Name = "chkReceiveHex";
            this.chkReceiveHex.Size = new System.Drawing.Size(100, 17);
            this.chkReceiveHex.TabIndex = 2;
            this.chkReceiveHex.Text = "十六进制显示";
            this.chkReceiveHex.UseVisualStyleBackColor = true;

            // lblReceiveCount - 接收计数标签
            this.lblReceiveCount.AutoSize = true;
            this.lblReceiveCount.Location = new System.Drawing.Point(350, 201);
            this.lblReceiveCount.Name = "lblReceiveCount";
            this.lblReceiveCount.Size = new System.Drawing.Size(100, 13);
            this.lblReceiveCount.Text = "接收：0 字节";

            // ============================================================
            // grpSend - 发送区分组框
            // ============================================================
            this.grpSend.Controls.Add(this.txtSend);
            this.grpSend.Controls.Add(this.btnSend);
            this.grpSend.Controls.Add(this.btnClearSend);
            this.grpSend.Controls.Add(this.chkSendHex);
            this.grpSend.Controls.Add(this.lblSendCount);
            this.grpSend.Location = new System.Drawing.Point(250, 250);
            this.grpSend.Name = "grpSend";
            this.grpSend.Size = new System.Drawing.Size(520, 150);
            this.grpSend.TabIndex = 3;
            this.grpSend.TabStop = false;
            this.grpSend.Text = "数据发送区";

            // txtSend - 发送数据文本框
            this.txtSend.Location = new System.Drawing.Point(10, 20);
            this.txtSend.Multiline = true;
            this.txtSend.Name = "txtSend";
            this.txtSend.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSend.Size = new System.Drawing.Size(500, 85);
            this.txtSend.TabIndex = 0;

            // btnSend - 发送按钮
            this.btnSend.Location = new System.Drawing.Point(10, 113);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(80, 28);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // btnClearSend - 清空发送按钮
            this.btnClearSend.Location = new System.Drawing.Point(100, 113);
            this.btnClearSend.Name = "btnClearSend";
            this.btnClearSend.Size = new System.Drawing.Size(80, 28);
            this.btnClearSend.TabIndex = 2;
            this.btnClearSend.Text = "清空发送";
            this.btnClearSend.UseVisualStyleBackColor = true;
            this.btnClearSend.Click += new System.EventHandler(this.btnClearSend_Click);

            // chkSendHex - 十六进制发送复选框
            this.chkSendHex.AutoSize = true;
            this.chkSendHex.Location = new System.Drawing.Point(200, 118);
            this.chkSendHex.Name = "chkSendHex";
            this.chkSendHex.Size = new System.Drawing.Size(100, 17);
            this.chkSendHex.TabIndex = 3;
            this.chkSendHex.Text = "十六进制发送";
            this.chkSendHex.UseVisualStyleBackColor = true;

            // lblSendCount - 发送计数标签
            this.lblSendCount.AutoSize = true;
            this.lblSendCount.Location = new System.Drawing.Point(350, 119);
            this.lblSendCount.Name = "lblSendCount";
            this.lblSendCount.Size = new System.Drawing.Size(100, 13);
            this.lblSendCount.Text = "发送：0 字节";

            // ============================================================
            // Form1 - 主窗体设置
            // ============================================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 411);
            this.Controls.Add(this.grpSerialSettings);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpReceive);
            this.Controls.Add(this.grpSend);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "串口助手 v1.0 - Serial Port Assistant";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpSerialSettings.ResumeLayout(false);
            this.grpSerialSettings.PerformLayout();
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.grpReceive.ResumeLayout(false);
            this.grpReceive.PerformLayout();
            this.grpSend.ResumeLayout(false);
            this.grpSend.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // ============================================================
        // 控件声明区域
        // ============================================================

        // 串口设置区
        private System.Windows.Forms.GroupBox grpSerialSettings;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPortName;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.ComboBox cmbDataBits;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cmbStopBits;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cmbParity;
        private System.Windows.Forms.Button btnRefreshPorts;

        // 操作控制区
        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Button btnOpenClose;
        private System.Windows.Forms.Label lblStatus;

        // 接收区
        private System.Windows.Forms.GroupBox grpReceive;
        private System.Windows.Forms.TextBox txtReceive;
        private System.Windows.Forms.Button btnClearReceive;
        private System.Windows.Forms.CheckBox chkReceiveHex;
        private System.Windows.Forms.Label lblReceiveCount;

        // 发送区
        private System.Windows.Forms.GroupBox grpSend;
        private System.Windows.Forms.TextBox txtSend;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnClearSend;
        private System.Windows.Forms.CheckBox chkSendHex;
        private System.Windows.Forms.Label lblSendCount;
    }
}
