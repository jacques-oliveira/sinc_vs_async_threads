using System;
using System.Threading;
using System.Threading.Tasks;

public class ContadorPalavras
{
    public void ContarPalavras()
    {
        for (int i = 0; i < 10; i++)
        {
            Random rand = new Random();
            char[] alfa = { 'x', 'Y', 'z', 'W' };
            int num = rand.Next(0, 4);

            Console.WriteLine($"Palavra: {alfa[num]}");
            Thread.Sleep(1000);
        }
    }

    public async Task ContarPalavrasAsync()
    {
        for (int i = 0; i < 10; i++)
        {
            Random rand = new Random();
            char[] alfa = { 'x', 'Y', 'z', 'W' };
            int num = rand.Next(0, 3);

            Console.WriteLine($"Palavra: {alfa[num]}");
            await Task.Delay(1000);
        }
    }
}