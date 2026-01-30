using System;
using System.Net.Http;
using System.Text;
using BuenosAires.Model;
using BuenosAires.Model.Utiles;
using Newtonsoft.Json;

namespace BuenosAires.ServiceLayer
{
    public class WsAnwo : IWsAnwo
    {
        public Respuesta ConsultarProductosDisponibles()
        {
            var resp = new Respuesta();
            resp.Accion = "consultar_productos_disponibles";
            resp.Mensaje = "";
            resp.JsonAnwo = "";

            string apiUrl = "http://127.0.0.1:8001/BuenosAiresApiRest/consultar_productos_disponibles";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = client.GetAsync(apiUrl).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        resp.JsonAnwo = response.Content.ReadAsStringAsync().Result;
                        return resp;
                    }
                    else
                    {
                        resp.HayErrores = true;
                        resp.Mensaje = $"Error en la API ANWO: {(int)response.StatusCode} - {response.ReasonPhrase}";
                        return resp;
                    }
                }
            }
            catch (Exception ex)
            {
                resp.HayErrores = true;
                resp.Mensaje = Util.MensajeError(resp.Accion, "WsAnwo.ConsultarProductosDisponibles", ex);
                return resp;
            }
        }

        public Respuesta ReservarProducto(string nroSerieAnwo)
        {
            var resp = new Respuesta();
            resp.Accion = "reservar_producto";
            resp.Mensaje = "";

            string apiUrl = "http://127.0.0.1:8001/BuenosAiresApiRest/reservar_producto";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var body = new
                    {
                        nro_serie = nroSerieAnwo
                    };

                    var json = JsonConvert.SerializeObject(body);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        resp.JsonAnwo = response.Content.ReadAsStringAsync().Result;
                        resp.Mensaje = $"Producto {nroSerieAnwo} reservado correctamente";
                        return resp;
                    }
                    else
                    {
                        resp.HayErrores = true;
                        resp.Mensaje = $"Error en la API ANWO al reservar: {(int)response.StatusCode} - {response.ReasonPhrase}";
                        return resp;
                    }
                }
            }
            catch (Exception ex)
            {
                resp.HayErrores = true;
                resp.Mensaje = Util.MensajeError(resp.Accion, "WsAnwo.ReservarProducto", ex);
                return resp;
            }
        }
    }
}
