using Microsoft.AspNetCore.Mvc;
using MiWebApi.Models;

namespace MiWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private static Cadeteria Micadeteria = new Cadeteria("Cadeteria Y", "3813242423");

    [HttpGet("Pedidos")]
    public IActionResult GetPedidos()
    {
        var pedidos = Micadeteria.ListaPedidos;
        return Ok(pedidos);
    }

    [HttpGet("Cadetes")]
    public IActionResult GetCadetes()
    {
        var cadetes = Micadeteria.ListaCadetes;
        return Ok(cadetes);
    }

    // [HttpGet("Informe")]
    // public IActionResult GetInforme()
    // {
    //     return Ok(informe);
    // }

    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido(Pedido pedido)
    {
        if (isPedidoInvalido(pedido))
            return BadRequest("El nombre del cliente y la direccion no puede ser vacio o nulo");
        Micadeteria.AltaPedido(pedido);
        return Ok(pedido);
    }

    [HttpPut("Pedidos/Asignar")]
    public IActionResult AsignarPedido(int idPedido, int idCadete)
    {
        bool realizado = Micadeteria.AsignarCadeteAPedido(idPedido, idCadete);
        if (!realizado)
            return NotFound();
        return Ok();
    }

    [HttpPut("Pedidos/CambiarEstado")]
    public IActionResult CambiarEstadoPedido(int idPedido, int NuevoEstado)
    {
        bool realizado = Micadeteria.CambiarEstadoPedido(idPedido, NuevoEstado);
        if (!realizado)
            return NotFound();
        return Ok();
    }

    [HttpPut("Pedidos/Reasignar")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        bool realizado = Micadeteria.ReasignarPedido(idPedido, idNuevoCadete);
        if (!realizado)
            return NotFound();
        return Ok();
    }

    public static bool isPedidoInvalido(Pedido pedido) {
        string nomCliente = pedido.DatosCliente.NombreCliente;
        string dirCliente = pedido.DatosCliente.Direccion;
        if (string.IsNullOrEmpty(nomCliente) && string.IsNullOrEmpty(dirCliente))
            return true;
        return false;
    }
}


