using System.Text.Json.Serialization;

namespace MiWebApi.Models
{
    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;

        [JsonConstructor]
        public Cadete(int Id, string Nombre, string Direccion, string Telefono)
        {
            id = Id;
            nombre = Nombre;
            direccion = Direccion;
            telefono = Telefono;
        }

        public int Id { get => id; }
        public string Nombre { get => nombre; }
        public string Direccion { get => direccion; }
        public string Telefono { get => telefono; }
    }
}