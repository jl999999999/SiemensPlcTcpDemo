using System.Text;

namespace SiemensPlcTcpDemo.ConvertLib
{
    using System.Text;

    public static class StringLib
    {
        public static string GetStringFromByteArray(byte[] data, int start)
        {
            return Encoding.ASCII.GetString(data, start, data.Length - start).TrimEnd('\0');
        }
    }
}