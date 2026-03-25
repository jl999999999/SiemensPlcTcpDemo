using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    using System;

    public static class ShortLib
    {
        public static short GetShortFromByteArray(byte[] data, int start)
        {
            byte[] bytes = new byte[2];
            Array.Copy(data, start, bytes, 0, 2);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return BitConverter.ToInt16(bytes, 0);
        }
    }
}