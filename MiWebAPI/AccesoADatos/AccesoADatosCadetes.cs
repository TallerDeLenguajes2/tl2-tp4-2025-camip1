using System.Text.Json;

namespace MiWebApi.Models
{
    public class AccesoADatosCadetes
    {
        private string rutaCadetes = "data/Cadetes.json";

        public List<Cadete> Obtener()
        {
            if (!File.Exists(rutaCadetes))
            {
                return new List<Cadete>();
            }
            else
            {
                string jsonCadetes = File.ReadAllText(rutaCadetes);
                return JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes) ?? new List<Cadete>();

            }
        }
    }
}