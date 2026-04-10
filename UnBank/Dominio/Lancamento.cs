
enum TipoLancamento
{
    Saque,
    Deposito
}

class Lancamento
{
    public string Descricao { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime Data { get; private set; }
    public TipoLancamento Tipo { get; private set; }

    public Lancamento(string descricao, decimal valor, DateTime data, TipoLancamento tipo)
    {
        Descricao = descricao;
        Valor = valor;
        Data = data;
        Tipo = tipo;
    }
}