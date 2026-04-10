const int NumeroContaInicial = 1001;

var contas = new List<Conta>();

/*

- Alterar o código para usar o List - OK
- Aterar a forma de pesquisa = Ok
- Alterar a forma de Listagem - Ok
- Alterar para usar uma classe - OK

- Com a classe
  - Criar a opções de Saque e Depósito - Ok
  - Criar a opção de Transferência entre contas - Ok
  - Criar a opção de Consulta de Saldo 
  - Criar a opção de Listar Contas com saldo
  - Criar o Limite da Conta (cheque especial), nem toda conta tem cheque especial - OK
  - Extrato da conta (listar os últimos movimentos, data, valor e tipo - depósito, saque ou transferência) - Meio OK
  - Um cliente pode ter mais de uma conta, conta corrennte e conta de investimento, cada conta tem um número diferente
  - A conta de investimento só recebe depósito via transferência da conta corrente
  - A conta pode ser de cliente pessoa física ou jurídica, cada um tem um tipo de cadastro diferente, 
    pessoa física tem nome, cpf, data de nascimento, endereço, telefone e email. Pessoa jurídica tem nome da empresa, cnpj, endereço, telefone e email
  - Aplicar DRY no código do Program
*/

while (true)
{
    Console.Clear();

    EscreverCentralizado("=== UnBank ===");
    Console.WriteLine();

    string[] opcoes = [
        "1 - Abrir Conta",
        "2 - Consultar Conta",
        "3 - Listar Contas",
        "4 - Depositar",
        "5 - Sacar",
        "6 - Transferir",
        "7 - Consultar Extrato",
        "8 - Aumentar Limite Cheque Especial",
        "9 - Sair"
    ];
    EscreverBlocoCentralizado(opcoes);

    Console.WriteLine();
    EscreverCentralizado("Escolha uma opção: ", quebraLinha: false);

    var tecla = Console.ReadKey(intercept: true);

    switch (tecla.KeyChar)
    {
        case '1':
            AbrirConta();
            break;
        case '2':
            ConsultarConta();
            break;
        case '3':
            ListarContas();
            break;
        case '4':
            Depositar();
            break;
        case '5':
            Sacar();
            break;
        case '7':
            ConsultarExtrato();
            break;
        case '8':
            AumentarLimiteChequeEspecial();
            break;
        case '9':
            Console.Clear();
            EscreverCentralizado("Obrigado por usar o UnBank. Até logo!");
            return;
        default:
            Console.Beep();
            break;
    }
}

void AumentarLimiteChequeEspecial()
{
    ExibirCabecalho("Aumentar Limite Cheque Especial");
    Console.WriteLine("  (Pressione ESC para voltar ao menu)");
    Console.WriteLine();

    Console.Write("  Número da conta: ");
    string? entrada = LerEntrada();
    if (entrada == null) return;

    if (!int.TryParse(entrada, out int numeroConta))
    {
        Console.WriteLine();
        Console.WriteLine("  Número inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numeroConta);
    if (conta == null)
    {
        Console.WriteLine();
        Console.WriteLine("  Conta não encontrada.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    Console.Write("  Valor a aumentar no limite: ");
    string? valorTexto = LerEntrada();
    if (valorTexto == null) return;

    if (!decimal.TryParse(valorTexto, out decimal valor) || valor <= 0)
    {
        Console.WriteLine();
        Console.WriteLine("  Valor inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    try
    {
        conta.AumentarLimiteChequeEspecial(valor);
        Console.WriteLine();
        Console.WriteLine($"  Limite de cheque especial aumentado em {valor:C} com sucesso!");
        Console.WriteLine($"  O limite atual é {conta.LimiteChequeEspecial:C}");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"  Erro: {ex.Message}");
    }

    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void ConsultarExtrato()
{
    ExibirCabecalho("Consultar Extrato");
    Console.WriteLine("  (Pressione ESC para voltar ao menu)");
    Console.WriteLine();

    Console.Write("  Número da conta: ");
    string? entrada = LerEntrada();
    if (entrada == null) return;

    if (!int.TryParse(entrada, out int numeroConta))
    {
        Console.WriteLine();
        Console.WriteLine("  Número inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numeroConta);
    if (conta == null)
    {
        Console.WriteLine();
        Console.WriteLine("  Conta não encontrada.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    if (conta.Extrato.Count == 0)
    {
        Console.WriteLine();
        Console.WriteLine("  Nenhum lançamento encontrado.");
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine($"  Extrato da Conta nº {conta.Numero}");
        Console.WriteLine($"  {"Data",-20} {"Tipo",-10} {"Valor",-15} {"Descrição"}");
        Console.WriteLine($"  {new string('-', 20)} {new string('-', 10)} {new string('-', 15)} {new string('-', 30)}");

        foreach (var lancamento in conta.Extrato)
        {
            string tipoTexto = lancamento.Tipo == TipoLancamento.Deposito ? "Depósito" : "Saque";
            Console.WriteLine($"  {lancamento.Data:dd/MM/yyyy HH:mm:ss} {tipoTexto,-10} {lancamento.Valor,15:C} {lancamento.Descricao}");
        }
    }

    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void Sacar()
{
    ExibirCabecalho("Sacar");
    Console.WriteLine("  (Pressione ESC para voltar ao menu)");
    Console.WriteLine();

    Console.Write("  Número da conta: ");
    string? entrada = LerEntrada();
    if (entrada == null) return;

    if (!int.TryParse(entrada, out int numeroConta))
    {
        Console.WriteLine();
        Console.WriteLine("  Número inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numeroConta);
    if (conta == null)
    {
        Console.WriteLine();
        Console.WriteLine("  Conta não encontrada.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    Console.Write("  Valor a sacar: ");
    string? valorTexto = LerEntrada();
    if (valorTexto == null) return;

    if (!decimal.TryParse(valorTexto, out decimal valor) || valor <= 0)
    {
        Console.WriteLine();
        Console.WriteLine("  Valor inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    try
    {
        conta.Sacar(valor);
        Console.WriteLine();
        Console.WriteLine($"  Saque de {valor:C} realizado com sucesso!");
        Console.WriteLine($"  O saldo da conta é {conta.Saldo:C}");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"  Erro: {ex.Message}");
    }

    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void Depositar()
{
    ExibirCabecalho("Depositar");
    Console.WriteLine("  (Pressione ESC para voltar ao menu)");
    Console.WriteLine();

    Console.Write("  Número da conta: ");
    string? entrada = LerEntrada();
    if (entrada == null) return;

    if (!int.TryParse(entrada, out int numeroConta))
    {
        Console.WriteLine();
        Console.WriteLine("  Número inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numeroConta);
    if (conta == null)
    {
        Console.WriteLine();
        Console.WriteLine("  Conta não encontrada.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    Console.Write("  Valor a depositar: ");
    string? valorTexto = LerEntrada();
    if (valorTexto == null) return;

    if (!decimal.TryParse(valorTexto, out decimal valor) || valor <= 0)
    {
        Console.WriteLine();
        Console.WriteLine("  Valor inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    try
    {
        conta.Depositar(valor);
        Console.WriteLine();
        Console.WriteLine($"  Depósito de {valor:C} realizado com sucesso!");
        Console.WriteLine($"  O saldo da conta é {conta.Saldo:C}");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"  Erro: {ex.Message}");
    }

    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void EscreverBlocoCentralizado(string[] linhas)
{
    int maiorLinha = 0;
    foreach (var linha in linhas)
        if (linha.Length > maiorLinha)
            maiorLinha = linha.Length;

    int margem = Math.Max(0, (Console.WindowWidth - maiorLinha) / 2);
    foreach (var linha in linhas)
    {
        Console.SetCursorPosition(margem, Console.CursorTop);
        Console.WriteLine(linha);
    }
}

void EscreverCentralizado(string texto, bool quebraLinha = true)
{
    int posicao = Math.Max(0, (Console.WindowWidth - texto.Length) / 2);
    Console.SetCursorPosition(posicao, Console.CursorTop);
    if (quebraLinha)
        Console.WriteLine(texto);
    else
        Console.Write(texto);
}

void ExibirCabecalho(string titulo)
{
    Console.Clear();
    EscreverCentralizado(titulo);
    Console.WriteLine();
}

void AbrirConta()
{
    ExibirCabecalho("Abrir Conta");
    Console.WriteLine("  (Pressione ESC a qualquer momento para cancelar)");
    Console.WriteLine();

    Console.Write("  Nome: ");
    string? nome = LerEntrada();
    if (nome == null) return;

    Console.Write("  Data de Nascimento (dd/MM/yyyy): ");
    DateTime dataNascimento;
    while (true)
    {
        string? dataTexto = LerEntrada();
        if (dataTexto == null) return;
        if (DateTime.TryParseExact(dataTexto, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dataNascimento))
            break;
        Console.Write("  Data inválida. Informe novamente (dd/MM/yyyy): ");
    }

    Console.WriteLine();
    Console.WriteLine("  --- Endereço ---");

    Console.Write("  Rua: ");
    string? rua = LerEntrada();
    if (rua == null) return;

    Console.Write("  Complemento: ");
    string? complemento = LerEntrada();
    if (complemento == null) return;

    Console.Write("  Bairro: ");
    string? bairro = LerEntrada();
    if (bairro == null) return;

    Console.Write("  Cidade: ");
    string? cidade = LerEntrada();
    if (cidade == null) return;

    Console.Write("  Estado (UF): ");
    string? estado = LerEntrada();
    if (estado == null) return;

    var endereco = new Endereco
    {
        Rua = rua,
        Complemento = complemento,
        Bairro = bairro,
        Cidade = cidade,
        Estado = estado
    };

    Console.WriteLine();
    Console.Write("  Telefone: ");
    string? telefone = LerEntrada();
    if (telefone == null) return;

    Console.Write("  Email: ");
    string? email = LerEntrada();
    if (email == null) return;

    Console.Write("  CPF: ");
    string? cpf = LerEntrada();
    if (cpf == null) return;

    var conta = new Conta(NumeroContaInicial + contas.Count, cpf);
    conta.Nome = nome;
    conta.DataNascimento = dataNascimento;
    conta.Endereco = endereco;
    conta.Telefone = telefone;
    conta.Email = email;

    contas.Add(conta);

    Console.WriteLine();
    Console.WriteLine($"  Conta nº {conta.Numero} criada com sucesso!");
    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void ConsultarConta()
{
    ExibirCabecalho("Consultar Conta");
    Console.WriteLine("  (Pressione ESC para voltar ao menu)");
    Console.WriteLine();

    Console.Write("  Número da conta: ");
    string? entrada = LerEntrada();
    if (entrada == null) return;

    if (!int.TryParse(entrada, out int numeroConta))
    {
        Console.WriteLine();
        Console.WriteLine("  Número inválido.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    var conta = contas.FirstOrDefault(c => c.Numero == numeroConta);
    if (conta == null)
    {
        Console.WriteLine();
        Console.WriteLine("  Conta não encontrada.");
        Console.WriteLine();
        Console.Write("  Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey(intercept: true);
        return;
    }

    Console.WriteLine();
    Console.WriteLine($"  Conta nº:      {conta.Numero}");
    Console.WriteLine($"  Nome:          {conta.Nome}");
    Console.WriteLine($"  Nascimento:    {conta.DataNascimento:dd/MM/yyyy}");
    Console.WriteLine($"  CPF:           {conta.CPF}");
    Console.WriteLine($"  Telefone:      {conta.Telefone}");
    Console.WriteLine($"  Email:         {conta.Email}");
    Console.WriteLine();
    Console.WriteLine("  --- Endereço ---");
    Console.WriteLine($"  Rua:           {conta.Endereco.Rua}");
    Console.WriteLine($"  Complemento:   {conta.Endereco.Complemento}");
    Console.WriteLine($"  Bairro:        {conta.Endereco.Bairro}");
    Console.WriteLine($"  Cidade:        {conta.Endereco.Cidade}");
    Console.WriteLine($"  Estado:        {conta.Endereco.Estado}");
    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

void ListarContas()
{
    ExibirCabecalho("Listar Contas");

    if (contas.Count == 0)
    {
        Console.WriteLine("  Nenhuma conta cadastrada.");
    }
    else
    {
        Console.WriteLine($"  {"Conta",-10} {"Nome",-30} {"CPF",-15} {"Telefone",-15}");
        Console.WriteLine($"  {new string('-', 10)} {new string('-', 30)} {new string('-', 15)} {new string('-', 15)}");

        foreach (var conta in contas)
        {
            Console.WriteLine($"  {conta.Numero,-10} {conta.Nome,-30} {conta.CPF,-15} {conta.Telefone,-15}");
        }

        Console.WriteLine();
        Console.WriteLine($"  Total de contas: {contas.Count}");
    }

    Console.WriteLine();
    Console.Write("  Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey(intercept: true);
}

string? LerEntrada()
{
    var texto = new System.Text.StringBuilder();
    while (true)
    {
        var tecla = Console.ReadKey(intercept: true);

        if (tecla.Key == ConsoleKey.Escape)
            return null;

        if (tecla.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            return texto.ToString();
        }

        if (tecla.Key == ConsoleKey.Backspace)
        {
            if (texto.Length > 0)
            {
                texto.Remove(texto.Length - 1, 1);
                Console.Write("\b \b");
            }
        }
        else if (!char.IsControl(tecla.KeyChar))
        {
            texto.Append(tecla.KeyChar);
            Console.Write(tecla.KeyChar);
        }
    }
}




