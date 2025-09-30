using System;

public class Program
{
    public static void Main(string[] args)
    {
        /*Faça uma matriz quadrada com tamanho inserido pelo usuário, e some a diagonal principal*/
        Console.WriteLine("Insira a quantidade de linhas e colunas da sua matriz");
        int tam = Convert.ToInt32(Console.ReadLine());
        Random n = new Random();
        int[,] matriz = new int[tam , tam];
        int somaDiagonal = 0;

        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                matriz[i, j] = n.Next(1, 50);
                //separa 4 espaços para o elemento, como 4 é positivo,
                //ele alinha à direita colocando espaços em branco à esquerda.
                Console.Write($"{matriz[i, j],4}");
                if (i == j) 
                {
                    somaDiagonal += matriz[i, j];
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine($"A soma da diagonal principal é: {somaDiagonal}");
    }
}