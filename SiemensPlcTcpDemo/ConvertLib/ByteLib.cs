using System;
using System.Collections.Generic;
using System.Text;

namespace SiemensPlcTcpDemo.ConvertLib
{
    public static class ByteLib
    {
        public static byte GetByteFromByteArray(byte[] data, int start) => data[start];
    }
}
