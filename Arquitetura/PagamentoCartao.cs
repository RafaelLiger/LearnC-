namespace Arquitetura;

public class PagamentoCartao:IPagamento
{
    public void Processar()
{
    Console.WriteLine("Pagamento realizado via cartão de credito.");
}
}