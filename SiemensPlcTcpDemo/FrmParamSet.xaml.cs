using System;
using System.Windows;

namespace SiemensPlcTcpDemo
{
    public partial class FrmParamSet : Window
    {
        public object SetValue { get; private set; }
        private DataType dataType;

        public FrmParamSet(string currentValue, DataType type)
        {
            InitializeComponent();
            txtCurrent.Text = currentValue;
            txtDataType.Text = type.ToString();
            dataType = type;
        }

        private void BtnSure_Click(object sender, RoutedEventArgs e)
        {
            string set = txtSet.Text.Trim();
            try
            {
                switch (dataType)
                {
                    case DataType.Bool:
                        SetValue = set.ToUpper() == "TRUE" || set == "1";
                        break;
                    case DataType.Byte:
                        SetValue = Convert.ToByte(set);
                        break;
                    case DataType.Short:
                        SetValue = Convert.ToInt16(set);
                        break;
                    case DataType.UShort:
                        SetValue = Convert.ToUInt16(set);
                        break;
                    case DataType.Int:
                        SetValue = Convert.ToInt32(set);
                        break;
                    case DataType.UInt:
                        SetValue = Convert.ToUInt32(set);
                        break;
                    case DataType.Float:
                        SetValue = Convert.ToSingle(set);
                        break;
                    case DataType.Double:
                        SetValue = Convert.ToDouble(set);
                        break;
                    default:
                        SetValue = set;
                        break;
                }
            }
            catch
            {
                MessageBox.Show("参数设定值与类型不匹配", "参数设置");
                return;
            }
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}