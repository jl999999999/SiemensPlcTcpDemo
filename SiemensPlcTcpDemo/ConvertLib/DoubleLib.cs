using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    using System;

    public static class DoubleLib
    {
        public static double GetDoubleFromByteArray(byte[] data, int start)
        {
            byte[] bytes = new byte[8];
            Array.Copy(data, start, bytes, 0, 8);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return BitConverter.ToDouble(bytes, 0);
        }
    }
}