using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace JSL
{
    public static class Codes
    {
        public enum CodeType
        {
            Unknown,
            LibraryItemLong,
        }

        public static CodeType GetCodeType(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length < 6)
            {
                return CodeType.Unknown;
            }

            string[] parts = code.Split('-');
            if (parts.Length != 3)
            {
                return CodeType.Unknown;
            }

            ushort actualChecksum = ushort.TryParse(parts[2], out ushort parsedChecksum) ? parsedChecksum : (ushort)0;
            ushort expectedChecksum = ComputeChecksum(parts[1]);
            if (actualChecksum != expectedChecksum)
            {
                return CodeType.Unknown;
            }

            if (parts[0] == "JSLL")
            {
                return CodeType.LibraryItemLong;
            }

            return CodeType.Unknown;
        }

        public static string ToCode(CodeType type, byte[] item)
        {
            if (type != CodeType.LibraryItemLong)
            {
                throw new ArgumentException("Unsupported code type", nameof(type));
            }

            string content;
            using (var output = new MemoryStream())
            {
                using (var gzip = new GZipStream(output, CompressionLevel.Optimal))
                {
                    gzip.Write(item, 0, item.Length);
                }

                content = Convert.ToBase64String(output.ToArray());
            }

            return $"JSLL-{content}-{ComputeChecksum(content)}";
        }

        public static byte[] FromCode(string code, out CodeType type)
        {
            type = GetCodeType(code); // also checks the checksum

            if (type != CodeType.LibraryItemLong)
            {
                throw new ArgumentException("Invalid code");
            }

            using (var input = new MemoryStream(Convert.FromBase64String(code.Split('-')[1])))
            {
                using (var gzip = new GZipStream(input, CompressionMode.Decompress))
                {
                    using (var output = new MemoryStream())
                    {
                        gzip.CopyTo(output);
                        return output.ToArray();
                    }
                }
            }
        }

        private static ushort ComputeChecksum(string content)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(content);
            return Crc16.ComputeChecksum(bytes);
        }
    }
}
