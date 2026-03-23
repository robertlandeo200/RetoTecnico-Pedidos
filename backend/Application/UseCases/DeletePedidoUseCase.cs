using Application.Interfaces;
using Application.DTO;

namespace Application.UseCases;

public class DeletePedidoUseCase
{
    private readonly IPedidoRepository _repo;

    public DeletePedidoUseCase(IPedidoRepository repo)
    {
        _repo = repo;
    }

    public async Task Execute(int id)
    {
        await _repo.Delete(id);
    }
}