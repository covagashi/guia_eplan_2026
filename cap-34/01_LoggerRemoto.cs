// ==================================================
// Capítulo 71: Logger Remoto (POST)
// Ejemplo 1: Enviar Eventos a Servidor
// ==================================================
// Este script simula un sistema de telemetría.
// Envía un JSON con información de un evento a un servidor remoto.
// Requiere un servidor escuchando (ej. Python/NodeJS).
//
// Referencia necesaria para System.Net.Http:
// #r "System.Net.Http.dll"

using System;
using System.Net.Http;
using System.Text; // Para Encoding
using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class C71_LoggerRemoto
{
    // URL de destino (ej. un servicio de log como Logstash o servidor propio)
    // Para probar, puedes usar 'https://httpbin.org/post' que devuelve lo que envías.
    const string SERVER_URL = "https://httpbin.org/post";

    [Start]
    public void EnviarLog()
    {
        string mensaje = "El usuario ejecutó el script de exportación PDF.";
        string json = string.Format("{{\"evento\":\"ScriptExecuted\", \"msg\":\"{0}\", \"timestamp\":\"{1}\"}}", mensaje, DateTime.Now);

        EnviarPost(json);
    }

    private void EnviarPost(string jsonData)
    {
        using (var client = new HttpClient())
        {
            try 
            {
                // Contenido JSON
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                // POST síncrono
                var response = client.PostAsync(SERVER_URL, content).Result;

                if (response.IsSuccessStatusCode)
                {
                    // Solo para debug, en producción seríamos silenciosos
                    MessageBox.Show("Log enviado correctamente a la nube.");
                }
                else
                {
                    MessageBox.Show("Fallo al enviar log: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de red: " + ex.Message);
            }
        }
    }
}
