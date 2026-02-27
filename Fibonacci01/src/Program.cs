using System;
using System.Diagnostics;
using System.Numerics;
using Fibonacci01.Class;

public class FibonacciTest
{
    public static void Main()
    {
        Console.WriteLine("ANÁLISE EMPÍRICA FIBONACCI\n");

        Console.Write("Digite o valor de N: ");
        int n = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"\n{"Algoritmo",-15} {"Resultado",-18} {"Tempo (ms)",-15} {"Memória (KB)",-15}");
        Console.WriteLine(new string('-', 63));

        Medir("Condicional", () => FibonacciClass.ViaCondicional(n));
        Medir("Iteração", () => FibonacciClass.ViaIteracao(n));

        if (n <= 45)
            Medir("Recursão", () => FibonacciClass.ViaRecursao(n));
        else
            Console.WriteLine($"{"Recursão",-15} {"N>45 inviável",-18}");
    }

    static void Medir(string nome, Func<BigInteger> algoritmo)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();

        long memAntes = GC.GetTotalMemory(true);
        Stopwatch sw = Stopwatch.StartNew();

        BigInteger resultado = algoritmo();

        sw.Stop();
        long memDepois = GC.GetTotalMemory(false);

        string res = resultado.ToString();
        if (res.Length > 16) res = res[..13] + "...";

        double ms = sw.Elapsed.TotalMilliseconds;
        double kb = Math.Max(0, memDepois - memAntes) / 1024.0;

        Console.WriteLine($"{nome,-15} {res,-18} {ms,-15:F4} {kb,-15:F2}");
    }
}