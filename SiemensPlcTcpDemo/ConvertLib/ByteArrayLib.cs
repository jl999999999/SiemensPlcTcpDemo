using System;
using System.Collections.Generic;
using System.Text;

namespace SiemensPlcTcpDemo.ConvertLib
{
    public static class ByteArrayLib
    {
        public static byte[] BuildSendBuffer(byte[] sendBuffer, object setValue, int start, int offset, DataType dataType)
        {
            if (sendBuffer == null) throw new ArgumentNullException(nameof(sendBuffer));
            if (start < 0 || start >= sendBuffer.Length)
                throw new ArgumentOutOfRangeException(nameof(start), "起始索引超出缓冲区范围");

            byte[] newBuffer = (byte[])sendBuffer.Clone();

            switch (dataType)
            {
                case DataType.Bool:
                    bool boolVal = (bool)setValue;
                    if (boolVal)
                        newBuffer[start] |= (byte)(1 << offset);
                    else
                        newBuffer[start] &= (byte)~(1 << offset);
                    break;

                case DataType.Short:
                    if (start + 2 > newBuffer.Length)
                        throw new ArgumentException("Short类型写入时超出缓冲区边界");
                    byte[] shortBytes = BitConverter.GetBytes((short)setValue);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(shortBytes);
                    Array.Copy(shortBytes, 0, newBuffer, start, 2);
                    break;

                case DataType.Int:
                    if (start + 4 > newBuffer.Length)
                        throw new ArgumentException("Int类型写入时超出缓冲区边界");
                    byte[] intBytes = BitConverter.GetBytes((int)setValue);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(intBytes);
                    Array.Copy(intBytes, 0, newBuffer, start, 4);
                    break;

                case DataType.Float:
                    if (start + 4 > newBuffer.Length)
                        throw new ArgumentException("Float类型写入时超出缓冲区边界");
                    byte[] floatBytes = BitConverter.GetBytes((float)setValue);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(floatBytes);
                    Array.Copy(floatBytes, 0, newBuffer, start, 4);
                    break;

                case DataType.Double:
                    if (start + 8 > newBuffer.Length)
                        throw new ArgumentException("Double类型写入时超出缓冲区边界");
                    byte[] doubleBytes = BitConverter.GetBytes((double)setValue);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(doubleBytes);
                    Array.Copy(doubleBytes, 0, newBuffer, start, 8);
                    break;

                case DataType.String:
                    byte[] strBytes = System.Text.Encoding.ASCII.GetBytes((string)setValue);
                    int copyLen = Math.Min(strBytes.Length, newBuffer.Length - start);
                    if (copyLen <= 0 && strBytes.Length > 0)
                        throw new ArgumentException("字符串写入时缓冲区剩余空间不足");
                    Array.Copy(strBytes, 0, newBuffer, start, copyLen);
                    break;

                default:
                    throw new NotSupportedException($"数据类型 {dataType} 暂不支持修改");
            }
            return newBuffer;
        }
    }
}
