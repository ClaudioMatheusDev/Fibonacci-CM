using System;
using System.Numerics;

namespace Fibonacci01.Class
{
    public class FibonacciClass
    {
        public static BigInteger ViaCondicional(int n)
        {
            BigInteger primeiro = 0;
            BigInteger segundo = 1;
            BigInteger proximo = 0;

            for (int i = 0; i < n; i++)
            {
                if (i == 0)
                    proximo = 0;
                else if (i == 1)
                    proximo = 1;
                else
                {
                    proximo = primeiro + segundo;
                    primeiro = segundo;
                    segundo = proximo;
                }
            }

            return proximo;
        }
        public static BigInteger ViaIteracao(int n)
        {
            if (n <= 1)
                return n;

            BigInteger a = 0;
            BigInteger b = 1;
            BigInteger temp;

            for (int i = 2; i <= n; i++)
            {
                temp = a + b;
                a = b;
                b = temp;
            }

            return b;
        }

      
        public static BigInteger ViaRecursao(int n)
        {
            if (n <= 1)
                return n;

            return ViaRecursao(n - 1) + ViaRecursao(n - 2);
        }
    }
}