using System;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace SerialPortAssistant
{
    /// <summary>
    /// 串口助手主窗体类
    /// 功能：实现串口数据的发送与接收，支持 ASCII 和 Hex 模式切换
    /// 版本：v1.0
    /// </summary>
    public partial class Form1 : Form
    {
        #region 私有字段

        /// <summary>
        /// 串口对象 - 核心通信组件
        /// </summary>
        private SerialPort _serialPort = null;

        /// <summary>
        /// 接收字节计数器
        /// </summary>
        private long _receiveByteCount = 0;

        /// <summary>
        /// 发送字节计数器
        /// </summary>
        private long _sendByteCount = 0;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数：初始化窗体组件
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        #endregion

        #region 窗体事件

        /// <summary>
        /// 窗体加载事件：初始化串口参数和扫描可用端口
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // 初始化串口对象
            _serialPort = new SerialPort();

            // 扫描并填充可用串口
            ScanAvailablePorts();

            // 设置默认参数选项
            SetDefaultParameters();

            // 初始化界面状态（未连接状态）
            UpdateUIState(false);
        }

        /// <summary>
        /// 窗体关闭事件：确保串口正确关闭，释放资源
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                }

                if (_serialPort != null)
                {
                    _serialPort.Dispose();
                    _serialPort = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"关闭串口时发生异常：{ex.Message}", "警告",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region 按钮点击事件

        /// <summary>
        /// 刷新端口按钮点击事件
        /// </summary>
        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            ScanAvailablePorts();
        }

        /// <summary>
        /// 打开/关闭串口按钮点击事件
        /// </summary>
        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            if (_serialPort.IsOpen)
            {
                CloseSerialPort();
            }
            else
            {
                OpenSerialPort();
            }
        }

        /// <summary>
        /// 发送按钮点击事件
        /// </summary>
        private void btnSend_Click(object sender, EventArgs e)
        {
            SendData();
        }

        /// <summary>
        /// 清空接收区按钮点击事件
        /// </summary>
        private void btnClearReceive_Click(object sender, EventArgs e)
        {
            txtReceive.Clear();
            _receiveByteCount = 0;
            UpdateReceiveCount();
        }

        /// <summary>
        /// 清空发送区按钮点击事件
        /// </summary>
        private void btnClearSend_Click(object sender, EventArgs e)
        {
            txtSend.Clear();
            _sendByteCount = 0;
            UpdateSendCount();
        }

        #endregion

        #region 串口核心操作方法

        /// <summary>
        /// 打开串口：从界面读取参数并尝试打开串口连接
        /// </summary>
        private void OpenSerialPort()
        {
            try
            {
                if (cmbPortName.SelectedIndex == -1)
                {
                    MessageBox.Show("请先选择一个串口！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 配置串口参数
                _serialPort.PortName = cmbPortName.SelectedItem.ToString();
                _serialPort.BaudRate = int.Parse(cmbBaudRate.SelectedItem.ToString());
                _serialPort.DataBits = int.Parse(cmbDataBits.SelectedItem.ToString());

                // 设置停止位
                switch (cmbStopBits.SelectedItem.ToString())
                {
                    case "1": _serialPort.StopBits = StopBits.One; break;
                    case "1.5": _serialPort.StopBits = StopBits.OnePointFive; break;
                    case "2": _serialPort.StopBits = StopBits.Two; break;
                    default: _serialPort.StopBits = StopBits.One; break;
                }

                // 设置校验位
                switch (cmbParity.SelectedItem.ToString())
                {
                    case "None": _serialPort.Parity = Parity.None; break;
                    case "Odd": _serialPort.Parity = Parity.Odd; break;
                    case "Even": _serialPort.Parity = Parity.Even; break;
                    case "Mark": _serialPort.Parity = Parity.Mark; break;
                    case "Space": _serialPort.Parity = Parity.Space; break;
                    default: _serialPort.Parity = Parity.None; break;
                }

                // 设置超时
                _serialPort.ReadTimeout = 3000;
                _serialPort.WriteTimeout = 3000;

                // 绑定数据接收事件
                _serialPort.DataReceived += SerialPort_DataReceived;

                // 打开串口
                _serialPort.Open();

                // 更新界面状态
                UpdateUIState(true);

                MessageBox.Show($"串口 {_serialPort.PortName} 已成功打开！", "成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("串口被占用，请检查是否有其他程序正在使用该串口！", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("串口不存在或已被拔出，请检查硬件连接！", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开串口失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 关闭串口：安全地关闭串口连接
        /// </summary>
        private void CloseSerialPort()
        {
            try
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Close();
                UpdateUIState(false);

                MessageBox.Show("串口已关闭。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"关闭串口失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 发送数据：支持 ASCII 和十六进制两种模式
        /// </summary>
        private void SendData()
        {
            if (!_serialPort.IsOpen)
            {
                MessageBox.Show("请先打开串口！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSend.Text))
            {
                MessageBox.Show("发送内容不能为空！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                byte[] sendBytes;

                if (chkSendHex.Checked)
                {
                    // 十六进制模式发送
                    sendBytes = HexStringToBytes(txtSend.Text.Trim());
                    if (sendBytes == null || sendBytes.Length == 0)
                    {
                        MessageBox.Show("十六进制格式不正确！\n正确格式示例：AA BB CC 或 AABBCC",
                            "格式错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    // ASCII 字符串模式发送
                    sendBytes = Encoding.UTF8.GetBytes(txtSend.Text);
                }

                _serialPort.Write(sendBytes, 0, sendBytes.Length);
                _sendByteCount += sendBytes.Length;
                UpdateSendCount();
            }
            catch (TimeoutException)
            {
                MessageBox.Show("发送超时！请检查串口连接是否正常。", "超时",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("串口已断开，请重新连接！", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateUIState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送数据失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 串口数据接收事件（后台线程触发）
        /// 【重要】必须使用 BeginInvoke 更新 UI
        /// </summary>
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // 短暂延时，等待数据接收完整
                System.Threading.Thread.Sleep(50);

                int bytesToRead = _serialPort.BytesToRead;
                if (bytesToRead <= 0) return;

                byte[] buffer = new byte[bytesToRead];
                int actualRead = _serialPort.Read(buffer, 0, bytesToRead);

                if (actualRead < bytesToRead)
                {
                    byte[] actualBuffer = new byte[actualRead];
                    Array.Copy(buffer, actualBuffer, actualRead);
                    buffer = actualBuffer;
                }

                _receiveByteCount += actualRead;

                // 使用 BeginInvoke 跨线程更新 UI
                this.BeginInvoke(new Action(() =>
                {
                    DisplayReceivedData(buffer);
                    UpdateReceiveCount();
                }));
            }
            catch (InvalidOperationException)
            {
                // 串口已关闭，忽略
            }
            catch (Exception ex)
            {
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        txtReceive.AppendText($"[接收错误] {ex.Message}\r\n");
                    }));
                }
                catch { }
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 扫描当前系统所有可用的 COM 端口
        /// </summary>
        private void ScanAvailablePorts()
        {
            cmbPortName.Items.Clear();
            string[] portNames = SerialPort.GetPortNames();

            if (portNames.Length > 0)
            {
                cmbPortName.Items.AddRange(portNames);
                cmbPortName.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("未检测到可用的串口设备！\n请检查设备是否已正确连接。",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// 设置默认参数值
        /// </summary>
        private void SetDefaultParameters()
        {
            cmbBaudRate.SelectedIndex = cmbBaudRate.Items.IndexOf("9600");
            if (cmbBaudRate.SelectedIndex == -1) cmbBaudRate.SelectedIndex = 3;

            cmbDataBits.SelectedIndex = cmbDataBits.Items.IndexOf("8");
            if (cmbDataBits.SelectedIndex == -1) cmbDataBits.SelectedIndex = 3;

            cmbStopBits.SelectedIndex = 0;
            cmbParity.SelectedIndex = 0;
        }

        /// <summary>
        /// 更新界面控件状态
        /// </summary>
        private void UpdateUIState(bool isConnected)
        {
            if (isConnected)
            {
                btnOpenClose.Text = "关闭串口";
                btnOpenClose.BackColor = Color.LightCoral;
                lblStatus.Text = "状态：已打开";
                lblStatus.ForeColor = Color.Green;

                cmbPortName.Enabled = false;
                cmbBaudRate.Enabled = false;
                cmbDataBits.Enabled = false;
                cmbStopBits.Enabled = false;
                cmbParity.Enabled = false;
                btnRefreshPorts.Enabled = false;
                btnSend.Enabled = true;
            }
            else
            {
                btnOpenClose.Text = "打开串口";
                btnOpenClose.BackColor = Color.LightGreen;
                lblStatus.Text = "状态：已关闭";
                lblStatus.ForeColor = Color.Red;

                cmbPortName.Enabled = true;
                cmbBaudRate.Enabled = true;
                cmbDataBits.Enabled = true;
                cmbStopBits.Enabled = true;
                cmbParity.Enabled = true;
                btnRefreshPorts.Enabled = true;
                btnSend.Enabled = false;
            }
        }

        /// <summary>
        /// 显示接收到的数据（支持 Hex 和 ASCII 模式）
        /// </summary>
        private void DisplayReceivedData(byte[] data)
        {
            string displayText;

            if (chkReceiveHex.Checked)
            {
                displayText = BytesToHexString(data);
            }
            else
            {
                displayText = Encoding.UTF8.GetString(data);
            }

            txtReceive.AppendText(displayText);
            txtReceive.SelectionStart = txtReceive.TextLength;
            txtReceive.ScrollToCaret();
        }

        /// <summary>
        /// 更新接收字节计数
        /// </summary>
        private void UpdateReceiveCount()
        {
            lblReceiveCount.Text = $"接收：{_receiveByteCount} 字节";
        }

        /// <summary>
        /// 更新发送字节计数
        /// </summary>
        private void UpdateSendCount()
        {
            lblSendCount.Text = $"发送：{_sendByteCount} 字节";
        }

        #endregion

        #region 数据转换工具方法

        /// <summary>
        /// 字节数组转十六进制字符串
        /// 例如：{0xAA, 0xBB} -> "AA BB "
        /// </summary>
        private string BytesToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder(bytes.Length * 3);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("X2"));
                sb.Append(" ");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 十六进制字符串转字节数组
        /// 支持格式：AA BB CC / AABBCC / AA-BB-CC / 0xAA 0xBB
        /// </summary>
        private byte[] HexStringToBytes(string hexString)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(hexString))
                    return null;

                hexString = hexString.Replace(" ", "")
                                     .Replace("-", "")
                                     .Replace("0x", "")
                                     .Replace("0X", "")
                                     .Trim();

                if (hexString.Length % 2 != 0)
                    hexString = "0" + hexString;

                foreach (char c in hexString)
                {
                    if (!Uri.IsHexDigit(c))
                        return null;
                }

                byte[] bytes = new byte[hexString.Length / 2];
                for (int i = 0; i < bytes.Length; i++)
                {
                    bytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
                }

                return bytes;
            }
            catch
            {
                return null;
            }
        }

        #endregion
    }
}
