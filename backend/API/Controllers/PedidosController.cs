using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases;
using Domain.Entities;
using Application.DTO;

namespace API.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly CreatePedidoUseCase _createPedido;
    private readonly GetPedidosUseCase _getPedidos;
    private readonly UpdatePedidoUseCase _updatePedido;
    private readonly DeletePedidoUseCase _deletePedido;
    private readonly GetPedidoByIdUseCase _getPedidoByIdUseCase;
    

    public PedidosController(
        CreatePedidoUseCase createPedido,
        GetPedidosUseCase getPedidos,
        GetPedidoByIdUseCase getPedidoByIdUseCase,
        UpdatePedidoUseCase updatePedido,
        DeletePedidoUseCase deletePedido)
    {
        _createPedido = createPedido;
        _getPedidos = getPedidos;
        _getPedidoByIdUseCase = getPedidoByIdUseCase;
        _updatePedido = updatePedido;
        _deletePedido = deletePedido;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pedidos = await _getPedidos.Execute();
        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pedido = await _getPedidoByIdUseCase.Execute(id);

        if (pedido == null)
            return NotFound(new { message = "Pedido no encontrado" });

        return Ok(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePedidoRequest request)
    {
        var result = await _createPedido.Execute(request.Cliente, request.Total);
        return Ok(result);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePedidoRequest request)
    {
        try
        {
            await _updatePedido.Execute(id, request);
            return Ok(new { message = "Pedido actualizado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _deletePedido.Execute(id);
            return Ok(new { message = "Pedido eliminado correctamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}