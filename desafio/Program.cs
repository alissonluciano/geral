using System;

class Program {
    static void Main() {
        int[] vetor = [10,24,13,22,44];
        bool encontrado = false;

        Console.Write("Digite o número que deseja buscar: ");
        int busca = int.Parse(Console.ReadLine());

        for (int i = 0; i < vetor.Length; i++) {
            if (vetor[i] == busca) {
                Console.WriteLine("Encontrado na posição {i}");
                encontrado = true;
                break;
            }
        }

        if (!encontrado) {
            Console.WriteLine("Não encontrado");
        }
    }
}
