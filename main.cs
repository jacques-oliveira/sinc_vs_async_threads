using System;
using System.Threading.Tasks;

class Program
{
    public async static Task Main(string[] args)
    {
        Console.WriteLine("Hello World");

        ContadorNumeros cn = new ContadorNumeros();
        ContadorPalavras cp = new ContadorPalavras();

        cn.ContarNumeros();
        cp.ContarPalavras();

        var tarefaNumeros = cn.ContarNumerosAsync();
        var tarefaPalavras = cp.ContarPalavrasAsync();

        await Task.WhenAll(tarefaNumeros, tarefaPalavras);
        Console.WriteLine("Todas tarefas concluídas");
    }
}