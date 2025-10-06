using Microsoft.AspNetCore.Mvc;
using MiWebApi.Models;

namespace MiWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private Cadeteria Micadeteria; //Cadeteria ya no es clase estática
    private AccesoADatosCadeteria ADCadeteria;
    private AccesoADatosCadetes ADCadetes;
    private AccesoADatosPedidos ADPedidos;
    public CadeteriaController()
    {
        ADCadeteria= new AccesoADatosCadeteria();
        ADCadetes= new AccesoADatosCadetes();
        ADPedidos= new AccesoADatosPedidos();
        
        Micadeteria = ADCadeteria.Obtener();
        Micadeteria.AgregarListaCadetes(ADCadetes.Obtener());
        Micadeteria.AgregarListaPedidos(ADPedidos.Obtener());
    }
    //A partir de aquí van todos los Action Methods (Get, Post, etc.)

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

    [HttpGet("Informe")]
    public IActionResult GetInforme()
    {
        Informe informe = Micadeteria.GenerarInforme();
        return Ok(informe);
    }

[HttpPost("DarAltaPedido")]
//  public ActionResult<string> DarAltaPedido(pedido nuevoPedido)
//  {
//  cadeteria.DarAltaPedido(nuevoPedido);
//  ADPedidos.Guardar(cadeteria.ListaPedidos())
//  return Created("Pedido dado de alta exitosamente");
//  }

    [HttpPost("AgregarPedido")]
    public ActionResult<string> AgregarPedido(Pedido pedido)
    {
        if (isPedidoInvalido(pedido))
            return BadRequest("El nombre del cliente y la direccion no puede ser vacio o nulo");
        Micadeteria.AltaPedido(pedido);
        ADPedidos.Guardar(Micadeteria.ListaPedidos); //guardo cambios
        // Devolver 201 Created con la URI del nuevo pedido y un mensaje
        return Created($"Pedidos/{pedido.Nro}", "Pedido dado de alta exitosamente");
    }

    [HttpPut("Pedidos/Asignar")]
    public IActionResult AsignarPedido(int idPedido, int idCadete)
    {
        bool realizado = Micadeteria.AsignarCadeteAPedido(idPedido, idCadete);
        if (!realizado)
            return NotFound();
        ADPedidos.Guardar(Micadeteria.ListaPedidos); //guardo cambios
        return Ok();
    }

    [HttpPut("Pedidos/CambiarEstado")]
    public IActionResult CambiarEstadoPedido(int idPedido, int NuevoEstado)
    {
        bool realizado = Micadeteria.CambiarEstadoPedido(idPedido, NuevoEstado);
        if (!realizado)
            return NotFound();
        ADPedidos.Guardar(Micadeteria.ListaPedidos);  //guardo cambios
        return Ok();
    }

    [HttpPut("Pedidos/Reasignar")]
    public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
    {
        bool realizado = Micadeteria.ReasignarPedido(idPedido, idNuevoCadete);
        if (!realizado)
            return NotFound();
        ADPedidos.Guardar(Micadeteria.ListaPedidos);  //guardo cambios
        return Ok();
    }
    
    public static bool isPedidoInvalido(Pedido pedido)
    {
        if (pedido == null || pedido.DatosCliente == null)
            return true;

        string nomCliente = pedido.DatosCliente.NombreCliente;
        string dirCliente = pedido.DatosCliente.Direccion;

        return string.IsNullOrEmpty(nomCliente) || string.IsNullOrEmpty(dirCliente);
    }
}


