//VARIAVEIS
double n1, n2, n3, frequencia, mediaParcial, NotaFinal, MediaComFinal;


// ENTRADA DE DADOS

Console.Write("Digite a PRIMEIRA nota: ");
n1 = double.Parse(Console.ReadLine());

Console.Write("Digite a SEGUNDA nota: ");
n2 = double.Parse(Console.ReadLine());  

Console.Write("Digite a TERCEIRA nota: ");
n3 = double.Parse(Console.ReadLine());

Console.Write("Digite a FREQUENCIA (%) do aluno: ");
frequencia  = double.Parse(Console.ReadLine());

//PROCESSAMENTO
mediaParcial = (n1 + n2 + n3) / 3;

Console.ResetColor();
Console.WriteLine($"\nMedia Parcial: {mediaParcial:F1}");
Console.WriteLine($"Frequencia {frequencia}%\n");

// SELECAO
if (frequencia < 75)
{
    //Frequencia menor que 75 nem cheque a nota
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("REPROVADO POR FALTAS");
}
else if (mediaParcial >= 7.0)
{
    //Frequencia OK, Nota OK
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("APROVADO DIRETO, PARABENS!");
}
else
{
    //Frequencia OK, nota abaixo de 7.0 -> prova final

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("ALUNO EM RECUPERAÇÃO (PROVA FINAL)");

    //Coleta a nota da prova final
    Console.WriteLine("Digite a nota da prova final: ");
    NotaFinal = double.Parse(Console.ReadLine());

    //Nova Media Considerando a prova final
    MediaComFinal = (mediaParcial + NotaFinal) / 2;

    if (MediaComFinal >= 5.0)
    { Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"APROVADO NA FINAL com media {MediaComFinal:F1}!Parabens!");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"REPROVADO NA FINAL com media {MediaComFinal:F1}.");
    }
}
Console.ResetColor();
Console.ReadKey(); 