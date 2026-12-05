using System.Security.Cryptography;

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
            string password = "";

            for (int i = 0; i < length; i++)
            {
                var index = RandomNumberGenerator.GetInt32(pool.Length);
                password += pool[index];
            }
            
            Console.WriteLine($"Here is your new Password: {password}");
            
        }
    }
}