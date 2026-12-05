using System.Security.Cryptography;
using System.Text;

namespace Password_Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string lower   = "abcdefghijklmnopqrstuvwxyz";
            const string upper   = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits  = "0123456789";
            const string symbols = "!@#$%^&*()-_=+[]{};:,.<>?/|~";

            const string pool = lower + upper + digits + symbols;
            int length = 16;
            StringBuilder sb = new StringBuilder(capacity:16);
            

            for (int i = 0; i < length; i++)
            {
                var index = RandomNumberGenerator.GetInt32(pool.Length);
                sb.Append(pool[index]);
            }
            
            // string password = sb.ToString();
            // Console.WriteLine(password);
            Console.WriteLine($"Here is your new Password: {sb}");
        }
    }
}