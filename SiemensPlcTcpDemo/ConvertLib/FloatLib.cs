using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    using System;

    public static class FloatLib
    {
        public static float GetFloatFromByteArray(byte[] data, int start)
        {
            byte[] bytes = new byte[4];
            Array.Copy(data, start, bytes, 0, 4);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return BitConverter.ToSingle(bytes, 0);
        }
    }
}