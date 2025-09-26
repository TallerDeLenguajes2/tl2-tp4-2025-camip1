using System.IO;
using System.Text.Json;

namespace MiWebApi.Models
{
    public interface IAccesoADatos
    {
        Cadeteria CargaDatos(string rutaCadeteria, string rutaCadetes);
    }
}