using Application.Interfaces;
using Domain.Entities;

namespace Application.UseCases;

public class GetPedidoByIdUseCase
{
    private readonly IPedidoRepository _repository;

    public GetPedidoByIdUseCase(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Pedido?> Execute(int id)
    {
        return await _repository.GetById(id);
    }
}