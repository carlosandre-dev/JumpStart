class Conta
{
    private decimal _saldo;
    private List<Lancamento> _extrato = new List<Lancamento>();
    private decimal _limiteChequeEspecial;

    public int Numero { get; }
    public string Nome { get; set; }
    public DateTime DataNascimento { get; set; }
    public Endereco Endereco { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }
    public string CPF { get; }
    public decimal Saldo => SaldoDisponivel();
    public decimal LimiteChequeEspecial => _limiteChequeEspecial;
    public IReadOnlyList<Lancamento> Extrato => _extrato.AsReadOnly();

    public Conta(int numeroConta, string cpf)
    {
        if (numeroConta <= 0)
            throw new ArgumentException("Número da conta deve ser positivo.", nameof(numeroConta));

        Numero = numeroConta;
        CPF = cpf ?? throw new ArgumentException("CPF é obrigatório.", nameof(cpf));
        _saldo = 0;
        _limiteChequeEspecial = 0;
    }

    public void AumentarLimiteChequeEspecial(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentException("Valor de aumento deve ser positivo.", nameof(valor));

        _limiteChequeEspecial += valor;
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor de depósito deve ser positivo.");

        _saldo += valor;

        AdicionarLancamento("Depósito", valor, TipoLancamento.Deposito);
    }

    public void Sacar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor de saque deve ser positivo.");

        if (valor > SaldoDisponivel())
            throw new InvalidOperationException("Saldo insuficiente.");

        _saldo -= valor;

        AdicionarLancamento("Saque", valor, TipoLancamento.Saque);
    }

    public void Transferir(Conta destino, decimal valor)
    {
        if (destino == null)
            throw new ArgumentNullException(nameof(destino));

        Sacar(valor);
        destino.Depositar(valor);
    }

    private void AdicionarLancamento(string descricao, decimal valor, TipoLancamento tipo)
    {
        Lancamento lancamento = new Lancamento
        (
            descricao: descricao,
            valor: valor,
            data: DateTime.Now,
            tipo: tipo
        );

        _extrato.Add(lancamento);
    }

    private decimal SaldoDisponivel()
    {
        return _saldo + _limiteChequeEspecial;
    }
}