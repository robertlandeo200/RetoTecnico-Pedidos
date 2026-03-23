using Microsoft.EntityFrameworkCore;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pedido>> GetAll()
    {
    return await _context.Pedidos
        .OrderByDescending(p => p.Fecha)
        .ToListAsync();
    }

    public async Task<Pedido?> GetById(int id)
    {
        return await _context.Pedidos.FindAsync(id);
    }

    public async Task Create(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
    }
    public async Task<Pedido?> GetLastPedido()
    {
        return await _context.Pedidos
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsNumero(string numeroPedido)
    {
        return await _context.Pedidos
            .AnyAsync(p => p.NumeroPedido == numeroPedido);
    }
    public async Task Update(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var pedido = await _context.Pedidos.FindAsync(id);

        if (pedido == null)
            throw new Exception("Pedido no encontrado");

        _context.Pedidos.Remove(pedido);
        await _context.SaveChangesAsync();
    }
}