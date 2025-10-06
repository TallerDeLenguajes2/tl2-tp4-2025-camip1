using System.Text.Json;

namespace MiWebApi.Models
{
    public class AccesoADatosCadeteria
    {
        private string rutaCadeteria = "data/Cadeteria.json";
        public Cadeteria Obtener()
        {
            if (!File.Exists(rutaCadeteria))
                return new Cadeteria("MiCadeteria", "0000-0000");

            string json = File.ReadAllText(rutaCadeteria);
            return JsonSerializer.Deserialize<Cadeteria>(json);
        }
    }
}