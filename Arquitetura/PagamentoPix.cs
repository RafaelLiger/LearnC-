namespace Arquitetura;
// Implementa a interface IPagamento.
public class PagamentoPix : IPagamento
{
    public void Processar()
    {
        Console.WriteLine("Pagamento via Pix realizado!");
    }
}