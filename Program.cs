using System;

namespace MyApp
{
    public class Cracker
    {
        static string passGen(int len)
        {
            var rand = new Random();

            string password = "";
            for (int i = 0; i < len; i++)
            {
                password += (char)rand.Next(33, 127);
            }

            return (password);
        }

        static int[] addOne(int[] passwordArr)
        {
            if (passwordArr == null || passwordArr.Length == 0)
                return new int[] { 1 };

            for (int i = passwordArr.Length - 1; i >= 0; i--)
            {
                passwordArr[i]++;
                if (passwordArr[i] <= 94)
                    return passwordArr;

                passwordArr[i] = 0;
            }

            return new int[passwordArr.Length + 1];
        }

        //ascii between 32 and 127 so 95 characters so 95 base > 94 characters
        static void Crack(string pswd)
        {
            int[] pass = [];
            UInt128 count = 0;
            string tempPass = null;

            while (true)
            {
                count++;
                pass = addOne(pass);
                tempPass = "";
                //deconstruct 
                for(int i = 0; i < pass.Length; i++)
                {
                    tempPass += "" + (char)(pass[i] + 32);
                }

                if( tempPass == pswd)
                {
                    Console.WriteLine("Guessed on> " + count + "< attempt, password was " + tempPass);
                    break;
                }                
            }
        }

        public static void Main(string[] args)
        {
            string pswd = passGen(4); //EDIT HERE
            Console.WriteLine("Password og: " + pswd);
            Crack(pswd);
        }
    }
}