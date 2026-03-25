using System;

namespace SiemensPlcTcpDemo.ConvertLib
{
    public static class BitLib
    {
        public static bool GetBitFromByteArray(byte[] data, int start, int offset) => (data[start] >> offset & 1) == 1;
    }
}