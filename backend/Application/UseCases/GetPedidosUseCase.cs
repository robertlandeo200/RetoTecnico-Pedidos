using Application.Interfaces;
using Domain.Entities;
using Application.DTO;

namespace Application.UseCases;

public class GetPedidosUseCase
{
    private readonly IPedidoRepository _repository;

    public GetPedidosUseCase(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Pedido>> Execute()
    {
        return await _repository.GetAll();
    }
}