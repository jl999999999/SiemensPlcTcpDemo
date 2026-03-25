using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    public static class UShortLib
    {
        public static ushort GetUShortFromByteArray(byte[] data, int startIndex)
        {
            if (startIndex + 1 >= data.Length) return 0;
            return (ushort)((data[startIndex] << 8) | data[startIndex + 1]);
        }

        public static byte[] GetBytesFromUShort(ushort value)
        {
            return new byte[] { (byte)(value >> 8), (byte)(value & 0xFF) };
        }
    }
}