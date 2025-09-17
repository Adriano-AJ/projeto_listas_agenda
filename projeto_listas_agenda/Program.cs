using projeto_listas_agenda;

class Program
{
    static void Main(string[] args)
    {
        Contatos agenda = new Contatos();
        int opcao = 0;

        InicializarContatos(agenda);

        do
        {
            Console.WriteLine("\n===== MENU AGENDA =====");
            Console.WriteLine("1 - Adicionar Contato");
            Console.WriteLine("2 - Listar Contatos");
            Console.WriteLine("3 - Pesquisar Contato");
            Console.WriteLine("4 - Alterar Contato");
            Console.WriteLine("5 - Remover Contato");
            Console.WriteLine("6 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    AdicionarContato(agenda);
                    break;
                case 2:
                    ListarContatos(agenda);
                    break;
                case 3:
                    PesquisarContato(agenda);
                    break;
                case 4:
                    AlterarContato(agenda);
                    break;
                case 5:
                    RemoverContato(agenda);
                    break;
                case 6:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 6);
    }
    static void InicializarContatos(Contatos agenda)
    {
        for (int i = 1; i <= 10; i++)
        {
            Data dt = new Data(i, i % 12 + 1, 1990 + i);
            Contato contato = new Contato($"email{i}@teste.com", $"Contato {i}", dt);
            contato.adicionarTelefone(new Telefone("Celular", $"1199999{i:0000}", true));
            agenda.Adicionar(contato);
        }
    }
    static void AdicionarContato(Contatos agenda)
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Data de nascimento (dd/mm/aaaa): ");
        string[] data = Console.ReadLine().Split('/');
        Data dt = new Data(int.Parse(data[0]), int.Parse(data[1]), int.Parse(data[2]));

        Contato contato = new Contato(email, nome, dt);

        Console.Write("Telefone principal: ");
        string numero = Console.ReadLine();
        contato.adicionarTelefone(new Telefone("Celular", numero, true));

        agenda.Adicionar(contato);
        Console.WriteLine("Contato adicionado com sucesso!");
    }

    static void ListarContatos(Contatos agenda)
    {
        foreach (Contato c in agenda.Agenda)
        {
            Console.WriteLine("\n----------------");
            Console.WriteLine(c);
        }
    }

    static void PesquisarContato(Contatos agenda)
    {
        Console.Write("Digite o email do contato: ");
        string email = Console.ReadLine();
        Contato temp = new Contato { Email = email };

        Contato encontrado = agenda.Pesquisar(temp);

        if (!string.IsNullOrEmpty(encontrado.Email))
            Console.WriteLine(encontrado);
        else
            Console.WriteLine("Contato não encontrado.");
    }

    static void AlterarContato(Contatos agenda)
    {
        Console.Write("Digite o email do contato que deseja alterar: ");
        string email = Console.ReadLine();
        Contato temp = new Contato { Email = email };

        Contato encontrado = agenda.Pesquisar(temp);
        if (string.IsNullOrEmpty(encontrado.Email))
        {
            Console.WriteLine("Contato não encontrado.");
            return;
        }

        Console.Write("Novo nome: ");
        encontrado.Nome = Console.ReadLine();

        Console.Write("Nova data de nascimento (dd/mm/aaaa): ");
        string[] data = Console.ReadLine().Split('/');
        encontrado.DtNasc = new Data(int.Parse(data[0]), int.Parse(data[1]), int.Parse(data[2]));

        agenda.Alterar(encontrado);
        Console.WriteLine("Contato alterado com sucesso!");
    }

    static void RemoverContato(Contatos agenda)
    {
        Console.Write("Digite o email do contato que deseja remover: ");
        string email = Console.ReadLine();
        Contato temp = new Contato { Email = email };

        if (agenda.Remover(temp))
            Console.WriteLine("Contato removido com sucesso!");
        else
            Console.WriteLine("Contato não encontrado.");
    }
}
