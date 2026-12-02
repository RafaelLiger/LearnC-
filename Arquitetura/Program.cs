using Arquitetura;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    
    static void Main(string[] args)
    {    
    // Cria o container de serviços.
        var services = new ServiceCollection();

        // Registra a implementação da interface.
        services.AddScoped<IPagamento, PagamentoCartao>();

        // Constrói o provedor de dependências.
        var serviceProvider = services.BuildServiceProvider();

        // Solicita a criação de Pedido pelo container.
        // O container fornece PagamentoPix automaticamente.
        var pedido = ActivatorUtilities.CreateInstance<Pedido>(serviceProvider);

        // Executa o método.
        pedido.Finalizar();
    }
}
