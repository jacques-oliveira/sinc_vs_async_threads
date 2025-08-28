using System;
using System.Threading;
using System.Threading.Tasks;

public class ContadorNumeros
{

    public void ContarNumeros()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine($"Número: {i}");
            Thread.Sleep(1000);
        }
    }

    public async Task ContarNumerosAsync()
    {
        for (int i = 0; i < 20; i++)
        {
            Console.WriteLine($"Número: {i}");
            await Task.Delay(1000);
        }
    }
}