using Application.Interfaces;
using Application.DTO;

namespace Application.UseCases;

public class UpdatePedidoUseCase
{
    private readonly IPedidoRepository _repo;

    public UpdatePedidoUseCase(IPedidoRepository repo)
    {
        _repo = repo;
    }

    public async Task Execute(int id, UpdatePedidoRequest request)
    {
        var pedido = await _repo.GetById(id);

        if (pedido == null)
            throw new Exception("Pedido no encontrado");

        if (request.Total <= 0)
            throw new Exception("El total debe ser mayor a 0");

        pedido.Cliente = request.Cliente;
        pedido.Total = request.Total;

        await _repo.Update(pedido);
    }
}