using System;

class Aluno
{
    //Atributos
    private double Nota1, Nota2;

    //Média
    private double Media()
    {
        return (Nota1 + Nota2) / 2;
    }

    public void Mensagem()
    {
        Console.WriteLine("Infomre a primeira nota");
        Nota1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Infomre a segunda nota");
        Nota2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("A média é "+Media());
    }

    
}