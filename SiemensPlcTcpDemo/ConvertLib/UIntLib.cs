using System;

namespace SiemensPlcTcpDemo.ConvertLib
{

public static class UIntLib
    {
        public static uint GetUIntFromByteArray(byte[] data, int start)
        {
            byte[] bytes = new byte[4];
            Array.Copy(data, start, bytes, 0, 4);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);
            return BitConverter.ToUInt32(bytes, 0);
        }
    }
}