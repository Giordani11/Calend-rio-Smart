bool menuPrincipal = true;

List <string> calendarioEventos = new List<string>();

while(menuPrincipal)
{
    Console.Clear();
    Console.WriteLine("CALENDÁRIO");
    Console.WriteLine();
    Console.WriteLine("Escolha uma opção:");
    Console.WriteLine();
    Console.WriteLine("1 - Ver Compromissos");
    Console.WriteLine("2 - Agendar Compromissos");
    Console.WriteLine("3 - Editar Compromissos");
    Console.WriteLine("4 - Apagar Compromissos");
    Console.WriteLine("5 - Sair");
    string escolhaPrincipal = Console.ReadLine() ?? "";

    switch(escolhaPrincipal)
    {
        case "1":
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("SEUS COMPROMISSOS");
        Console.ResetColor();
        Console.WriteLine();

        if(calendarioEventos.Count == 0)
        {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Nenhum compromisso agendado até o momento. :(");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("Aperte qualquer tecla para retornar.");
                Console.ReadKey();
        }

        else
        {
            Console.WriteLine("Seus Compromissos:");
            Console.WriteLine("");
        foreach (string agendamentos in calendarioEventos)
                {
                    Console.WriteLine(agendamentos);
                }
        }
        Console.WriteLine();
        Console.WriteLine("Aperte qualquer tecla para retornar.");
        Console.ReadKey();
        break;

        case "2":
        Console.Clear();
        Console.WriteLine("Qual a data do seu compromisso?");
        string dataCompromisso = Console.ReadLine() ??"";
        Console.WriteLine("Como deseja chamar o nome do compromisso?");
        string nomeCompromisso = Console.ReadLine() ??"";
        string combinacaoDatas = dataCompromisso + " - " + nomeCompromisso;
        Console.Clear();
        calendarioEventos.Add(combinacaoDatas);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Evento criado!");
        Console.ResetColor();
        Console.WriteLine("Aperte qualquer tecla para retornar.");
        Console.ReadKey();
        break;

        case "3":
        Console.Clear();
        if(calendarioEventos.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Não existem compromissos marcados no momento.");
                Console.ResetColor();
                Console.WriteLine("Aperte qualquer tecla para retornar.");
                Console.ReadKey();
            }
        else
        {
            for(int i = 0;    i < calendarioEventos.Count;    i++)
                {
                Console.WriteLine(i + " - " + calendarioEventos[i]);
                }
            
            Console.WriteLine("Qual evento deseja editar?");
            int Iescolhido = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("Qual a nova data?");
            string dataNova = Console.ReadLine() ??"";
            Console.WriteLine("Qual é o novo nome?");
            string nomeNovo = Console.ReadLine() ??"";

            string compromissoNovo = dataNova + " - " + nomeNovo;
            calendarioEventos[Iescolhido] = compromissoNovo;

            Console.WriteLine("Compromisso editado!");
            Console.WriteLine("Aperte qualquer tecla para retornar.");
            Console.ReadKey();
        }
        break;

        case "4":
        Console.Clear();
        if(calendarioEventos.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Não existem compromissos marcados no momento.");
                Console.ResetColor();
                Console.WriteLine("Aperte qualquer tecla para retornar.");
                Console.ReadKey();
            }

        else
            {
            for(int i = 0;    i < calendarioEventos.Count;    i++)
                {
                Console.WriteLine(i + " - " + calendarioEventos[i]);
                }
            
            Console.WriteLine("Qual evento deseja apagar?");
            int Iapagar = int.Parse(Console.ReadLine() ?? "0");

            calendarioEventos.RemoveAt(Iapagar);

            Console.WriteLine("Compromisso apagado!");
            Console.WriteLine("Aperte qualquer tecla para retornar.");
            Console.ReadKey();      
            }
        break;

        case "5":
        Console.Clear();
        Console.WriteLine("Compromissos salvos!");
        
        File.WriteAllLines("calendario.txt", calendarioEventos);

        menuPrincipal = false;
        break;
    }
}