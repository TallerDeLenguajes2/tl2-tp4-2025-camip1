// using System.Text.Json;

// namespace MiWebApi.Models
// {
//     public static class AccesoADatosJSON
//     {
//        private static string rutaCadeteria = "data/Cadeteria.json";
//         private static string rutaCadetes = "data/Cadetes.json";
//         private static string rutaPedidos = "data/Pedidos.json";

//         public static Cadeteria CargarCadeteria()
//         {
//             Cadeteria cadeteria;

//             // Cargar datos generales de la cadetería
//             if (File.Exists(rutaCadeteria))
//             {
//                 string jsonCadeteria = File.ReadAllText(rutaCadeteria);
//                 cadeteria = JsonSerializer.Deserialize<Cadeteria>(jsonCadeteria);
//             }
//             else
//             {
//                 cadeteria = new Cadeteria("MiCadeteria", "0000-0000");
//             }

//             // Cargar lista de cadetes
//             if (File.Exists(rutaCadetes))
//             {
//                 string jsonCadetes = File.ReadAllText(rutaCadetes);
//                 cadeteria.ListaCadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes);
//             }

//             // Cargar lista de pedidos
//             if (File.Exists(rutaPedidos))
//             {
//                 string jsonPedidos = File.ReadAllText(rutaPedidos);
//                 cadeteria.ListaPedidos = JsonSerializer.Deserialize<List<Pedido>>(jsonPedidos);
//             }

//             return cadeteria;
//         }
//     }
// }