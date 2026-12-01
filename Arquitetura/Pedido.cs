namespace Arquitetura;
public class Pedido
{
    // Campo que armazenará a referência da dependência.
    private readonly IPagamento _pagamento;

    // O construtor recebe a dependência.
    // Não precisamos criar PagamentoPix utilizando new aqui.
    public Pedido(IPagamento pagamento)
    {
        _pagamento = pagamento;
    }

    public void Finalizar()
    {
        // Utilizamos a dependência recebida.
        _pagamento.Processar();
    }
}