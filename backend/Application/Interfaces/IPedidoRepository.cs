using Domain.Entities;

namespace Application.Interfaces;
public interface IPedidoRepository
{
    Task<List<Pedido>> GetAll();
    Task<Pedido?> GetById(int id);
    Task<bool> ExistsNumero(string numero);
    Task Create(Pedido pedido);
    Task<Pedido?> GetLastPedido();
    Task Update(Pedido pedido);
    Task Delete(int id);
}
