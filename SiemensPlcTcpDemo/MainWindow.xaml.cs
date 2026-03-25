using SiemensPlcTcpDemo;
using SiemensPlcTcpDemo.ConvertLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SiemensPlcTcpDemo
{
    public partial class MainWindow : Window
    {
        private Socket tcpClient;
        private CancellationTokenSource CTS;
        private static readonly object objLock = new object();
        private const int receiveCount = 64;
        private const int sendCount = 32;
        private byte[] sendBuffer;

        public MainWindow()
        {
            InitializeComponent();
            BindEvent();
        }

        // 事件绑定（为写入区域的标签添加双击事件）
        private void BindEvent()
        {
            var writeLabels = new[]
            {
                labWrite_R0, labWrite_R1, labWrite_R2, labWrite_R3, labWrite_R4,
                labWrite_I0, labWrite_I1, labWrite_I2, labWrite_I3, labWrite_I4,
                labWrite_B0, labWrite_B1, labWrite_B2, labWrite_B3, labWrite_B4
            };
            foreach (var label in writeLabels)
            {
                if (label.Tag != null && !string.IsNullOrEmpty(label.Tag.ToString()))
                {
                    label.MouseDoubleClick += CommonModify_DoubleClick;
                }
            }
        }

        // 从控件的Tag中解析绑定信息
        private OperateResult<Variable> GetBindVariableFromTag(string tag)
        {
            if (tag.Contains(";"))
            {
                string[] info = tag.Split(';');
                if (info.Length == 2 && info[1].Contains("."))
                {
                    string[] str = info[1].Split('.');
                    if (str.Length == 2)
                    {
                        Variable bindVariable = new Variable
                        {
                            DataType = (DataType)Convert.ToInt32(info[0]),
                            Start = Convert.ToInt32(str[0]),
                            Offset = Convert.ToInt32(str[1])
                        };
                        return OperateResult<Variable>.CreateSuccessResult(bindVariable);
                    }
                }
            }
            return OperateResult<Variable>.CreateFailResult<Variable>("Tag格式不正确：" + tag);
        }

        // 连接按钮
        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            tcpClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                tcpClient.Connect(IPAddress.Parse(txtAddress.Text), int.Parse(txtPort.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("PLC连接失败: " + ex.Message, "建立连接");
                return;
            }
            CTS = new CancellationTokenSource();
            Task.Run(() => ReceiveFromPLC(), CTS.Token);
            MessageBox.Show("PLC连接成功", "建立连接");
            lblStatus.Content = "已连接";
            lblStatus.Foreground = Brushes.Green;
        }

        // 断开连接按钮
        private void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CTS != null)
                {
                    CTS.Cancel();
                    CTS.Dispose();
                    CTS = null;
                }
                if (tcpClient != null)
                {
                    if (tcpClient.Connected)
                        tcpClient.Shutdown(SocketShutdown.Both);
                    tcpClient.Close();
                    tcpClient = null;
                }
                lblStatus.Content = "未连接";
                lblStatus.Foreground = Brushes.Red;
                MessageBox.Show("已断开连接", "提示");
            }
            catch (Exception ex)
            {
                MessageBox.Show("断开连接时发生错误：" + ex.Message, "错误");
            }
        }

        // 接收数据线程
        private void ReceiveFromPLC()
        {
            while (!CTS.IsCancellationRequested)
            {
                byte[] buffer = new byte[1024];
                int length = -1;
                lock (objLock)
                {
                    try
                    {
                        length = tcpClient.Receive(buffer, SocketFlags.None);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("PLC 数据接收失败: " + ex.Message);
                        break;
                    }
                }

                if (length == receiveCount)
                {
                    byte[] data = buffer.Take(length).ToArray();
                    Dispatcher.Invoke(() => ReceiveAndUpdate(data));
                }
            }
        }

        // 接收数据并更新界面
        private void ReceiveAndUpdate(byte[] data)
        {
            // 保存发送缓冲区（数据包的后 sendCount 字节）
            sendBuffer = data.Skip(receiveCount - sendCount).Take(sendCount).ToArray();

            // 获取所有需要显示的标签（读区域和写区域）
            var allLabels = new[]
            {
                labRead_R0, labRead_R1, labRead_R2, labRead_R3, labRead_R4,
                labRead_I0, labRead_I1, labRead_I2, labRead_I3, labRead_I4,
                labRead_B0, labRead_B1, labRead_B2, labRead_B3, labRead_B4,
                labWrite_R0, labWrite_R1, labWrite_R2, labWrite_R3, labWrite_R4,
                labWrite_I0, labWrite_I1, labWrite_I2, labWrite_I3, labWrite_I4,
                labWrite_B0, labWrite_B1, labWrite_B2, labWrite_B3, labWrite_B4
            };

            foreach (var label in allLabels)
            {
                if (label.Tag != null && !string.IsNullOrEmpty(label.Tag.ToString()))
                {
                    var tagResult = GetBindVariableFromTag(label.Tag.ToString());
                    if (tagResult.IsSuccess)
                    {
                        UpdateLabel(label, tagResult.Content, data);
                    }
                }
            }
        }

        // 更新单个标签的显示
        private void UpdateLabel(Label label, Variable variable, byte[] data)
        {
            switch (variable.DataType)
            {
                case DataType.Bool:
                    bool val = BitLib.GetBitFromByteArray(data, variable.Start, variable.Offset);
                    label.Background = val ? Brushes.LimeGreen : Brushes.Red;
                    label.Content = ""; // 可选显示文本
                    break;
                case DataType.Byte:
                    label.Content = ByteLib.GetByteFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.Short:
                    label.Content = ShortLib.GetShortFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.UShort:
                    label.Content = ((ushort)ShortLib.GetShortFromByteArray(data, variable.Start)).ToString();
                    break;
                case DataType.Int:
                    label.Content = IntLib.GetIntFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.UInt:
                    label.Content = UIntLib.GetUIntFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.Float:
                    label.Content = FloatLib.GetFloatFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.Double:
                    label.Content = DoubleLib.GetDoubleFromByteArray(data, variable.Start).ToString();
                    break;
                case DataType.String:
                    label.Content = StringLib.GetStringFromByteArray(data, variable.Start);
                    break;
                default:
                    break;
            }
        }

        // 双击修改参数
        private void CommonModify_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Label label)
            {
                var tagResult = GetBindVariableFromTag(label.Tag.ToString());
                if (!tagResult.IsSuccess) return;

                var variable = tagResult.Content;
                string current = variable.DataType == DataType.Bool
                    ? (label.Background == Brushes.LimeGreen ? "True" : "False")
                    : label.Content.ToString();

                FrmParamSet frmParamSet = new FrmParamSet(current, variable.DataType);
                if (frmParamSet.ShowDialog() == true)
                {
                    object setValue = frmParamSet.SetValue;

                    if (sendBuffer == null || sendBuffer.Length == 0)
                    {
                        MessageBox.Show("尚未接收到PLC数据，无法修改参数", "提示");
                        return;
                    }

                    lock (objLock)
                    {
                        try
                        {
                            // 修正偏移量：减去接收区长度
                            int start = variable.Start - (receiveCount - sendCount);
                            if (start < 0 || start >= sendBuffer.Length)
                            {
                                MessageBox.Show($"偏移量 {start} 无效，请检查Tag设置", "参数修改");
                                return;
                            }

                            byte[] dataToSend = ByteArrayLib.BuildSendBuffer(sendBuffer, setValue, start, variable.Offset, variable.DataType);
                            tcpClient.Send(dataToSend);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("参数修改失败：" + ex.Message, "参数修改");
                        }
                    }
                }
            }
        }
    }
}