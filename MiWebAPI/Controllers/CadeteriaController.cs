using Microsoft.AspNetCore.Mvc;
using MiWebApi.Models;

namespace MiWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private Cadeteria Micadeteria = new Cadeteria("Cadeteria Y", "3813242423");

    [HttpGet("Pedidos")]
    public IActionResult GetPedidos() {
        return Ok(Micadeteria.ListaPedidos);
    }

    [HttpGet("Cadetes")]
    public IActionResult GetCadetes()
    {
        return Ok(Micadeteria.ListaCadetes);
    }
    // [HttpGet("Informe")]
    // public IActionResult GetInforme()
    // {
    //     return Ok(Micadeteria.MostrarInforme());
    // }

    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido(Pedido pedido)
    {
        Micadeteria.AltaPedido(pedido);
        return Ok();
    }

    [HttpPut("Pedidos/Asignar")]
    public IActionResult AsignarPedido(int idPedido, int idCadete)
    {
       var pedido = Micadeteria.ListaPedidos.FirstOrDefault(p => p.Numero == idPedido);
            var cadete = Micadeteria.ListaCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido == null || cadete == null)
                return NotFound();
            pedido.AsignarCadete(cadete);
            return Ok();
    }

    [HttpPut("Pedidos/CambiarEstado")]
    public IActionResult CambiarEstadoPedido(int idPedido, string nuevoEstado)
    {
        var pedido = Micadeteria.ListaPedidos.FirstOrDefault(p => p.Numero == idPedido);
        if (pedido == null)
            return NotFound();

        pedido.CambiarEstado(nuevoEstado);
        return Ok();
    }

    [HttpPut("Pedidos/Reasignar")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        var pedido = Micadeteria.ListaPedidos.FirstOrDefault(p => p.Numero == idPedido);
        var cadete = Micadeteria.ListaCadetes.FirstOrDefault(c => c.Id == idNuevoCadete);

        if (pedido == null || cadete == null)
            return NotFound();

        pedido.AsignarCadete(cadete);
        return Ok();
    }
    
}
