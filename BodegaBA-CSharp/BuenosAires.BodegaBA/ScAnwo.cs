using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuenosAires.BodegaBA.WsAnwoReference;
using BuenosAires.Model;
using Newtonsoft.Json;

namespace BuenosAires.BodegaBA
{
    public class ScAnwo
    {
        public class AnwoItem
        {
            public string nroserieanwo { get; set; }
            public string nomprodanwo { get; set; }
            public int precioanwo { get; set; }
            public string reservado { get; set; }
        }

        public class RespuestaAnwo
        {
            public List<AnwoItem> Productos { get; set; }

            public static RespuestaAnwo DesdeJson(string json)
            {
                var productos = JsonConvert.DeserializeObject<List<AnwoItem>>(json);
                return new RespuestaAnwo { Productos = productos };
            }
        }

        public string JsonAnwo = "";
        public List<AnwoItem> ListaProductos { get; set; } = new List<AnwoItem>();
        public string Mensaje = "";
        public bool HayErrores = false;

        private WsAnwoClient GetWs()
        {
            var ws = new WsAnwoClient();
            ws.InnerChannel.OperationTimeout = new TimeSpan(1, 0, 0);
            return ws;
        }

        public void ConsultarProductosDisponibles()
        {
            var resp = GetWs().ConsultarProductosDisponibles();
            this.JsonAnwo = resp.JsonAnwo;
            this.Mensaje = resp.Mensaje;
            this.HayErrores = resp.HayErrores;

            if (!string.IsNullOrWhiteSpace(resp.JsonAnwo))
            {
                var deserializado = RespuestaAnwo.DesdeJson(resp.JsonAnwo);
                this.ListaProductos = deserializado.Productos;
            }
        }

        public void ReservarProducto(string nroSerieAnwo)
        {
            var resp = GetWs().ReservarProducto(nroSerieAnwo);
            this.JsonAnwo = resp.JsonAnwo;
            this.Mensaje = resp.Mensaje;
            this.HayErrores = resp.HayErrores;

            // ✅ Aquí NO deserializamos como lista
        }
    }
}
