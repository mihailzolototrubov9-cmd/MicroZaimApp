using System.Security.Cryptography;
using System.Text;

namespace MicroZaimApp
{
    public static class SecurityHelper
    {
        public static string ComputeSha256(string raw)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                var sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static string CaesarEncrypt(string text, int shift = 3)
        {
            if (string.IsNullOrEmpty(text)) return text;
            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                if (c >= '0' && c <= '9')
                    chars[i] = (char)('0' + (c - '0' + shift) % 10);
                else if (c >= 'А' && c <= 'Я')
                    chars[i] = (char)('А' + (c - 'А' + shift) % 32);
                else if (c >= 'а' && c <= 'я')
                    chars[i] = (char)('а' + (c - 'а' + shift) % 32);
            }
            return new string(chars);
        }

        public static string CaesarDecrypt(string text, int shift = 3)
        {
            if (string.IsNullOrEmpty(text)) return text;
            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                char c = chars[i];
                if (c >= '0' && c <= '9')
                    chars[i] = (char)('0' + (c - '0' - shift + 10) % 10);
                else if (c >= 'А' && c <= 'Я')
                    chars[i] = (char)('А' + (c - 'А' - shift + 32) % 32);
                else if (c >= 'а' && c <= 'я')
                    chars[i] = (char)('а' + (c - 'а' - shift + 32) % 32);
            }
            return new string(chars);
        }
    }
}
