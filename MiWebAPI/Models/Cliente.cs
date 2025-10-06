namespace MiWebApi.Models
{
    public class Cliente
    {
        // Propiedades públicas con get/set
        public string NombreCliente { get; set; }
        public string TelefonoCliente { get; set; }
        public string Direccion { get; set; }
        public string DatosReferenciaDireccion { get; set; }

        // Constructor por defecto requerido por System.Text.Json
        public Cliente() { }

        // Constructor opcional para instanciación manual
        public Cliente(string nombre, string direccion, string telefono, string referencia)
        {
            NombreCliente = nombre;
            Direccion = direccion;
            TelefonoCliente = telefono;
            DatosReferenciaDireccion = referencia;
        }
    }
}
