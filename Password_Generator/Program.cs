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
            int length;
            StringBuilder sb = new StringBuilder(capacity:16);
            
            Console.WriteLine("Enter the length of Password: ");
            while (!int.TryParse(Console.ReadLine() ?? string.Empty, out length) || length < 8)
            {
                Console.WriteLine("Should be a number and at least length of 8 characters!");
            }
            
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