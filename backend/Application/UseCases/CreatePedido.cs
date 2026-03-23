using Application.Interfaces;
using Domain.Entities;
using Application.DTO;

namespace Application.UseCases;

public class CreatePedidoUseCase
{
    private readonly IPedidoRepository _repository;

    public CreatePedidoUseCase(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Pedido> Execute(string cliente, decimal total)
    {
        if (total <= 0)
            throw new Exception("El total debe ser mayor a 0");

        var lastPedido = await _repository.GetLastPedido();

        int nextNumber = 1;

        if (lastPedido != null)
        {
            var lastNumber = int.Parse(lastPedido.NumeroPedido.Replace("PED-", ""));
            nextNumber = lastNumber + 1;
        }

        var numeroPedido = $"PED-{nextNumber.ToString("D3")}";

        var pedido = new Pedido
        {
            Cliente = cliente,
            Total = total,
            Estado = "Registrado",
            Fecha = DateTime.UtcNow,
            NumeroPedido = numeroPedido
        };

        await _repository.Create(pedido);

        return pedido;
    }
}