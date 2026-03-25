using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    using System;

    public static class IntLib
    {
        public static int GetIntFromByteArray(byte[] data, int start)
        {
            byte[] bytes = new byte[4];
            Array.Copy(data, start, bytes, 0, 4);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }
    }
}