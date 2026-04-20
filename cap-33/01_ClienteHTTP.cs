// ==================================================
// Capítulo 70: Cliente HTTP Básico
// Ejemplo 1: Consultar Recurso Externo
// ==================================================
// Muestra cómo realizar una petición HTTP GET simple desde EPLAN.
// Esto permite leer datos JSON de APIs externas (ERP, web, intranet).
//
// Referencia necesaria para System.Net.Http:
// #r "System.Net.Http.dll"

using System;
using System.Net.Http; // Requiere referencia a System.Net.Http
using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class C70_ClienteHTTP
{
    [Start]
    public void ConsultarAPI()
    {
        // Importante: HTTP es asíncrono por naturaleza, pero EPLAN Scripts
        // corren en un hilo UI síncrono. Debemos esperar el resultado (.Result)
        // con precaución para no congelar la UI indefinidamente.
        try 
        {
            Consultar("https://api.github.com/zen"); // API pública de prueba
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error de conexión: " + ex.Message);
        }
    }

    private void Consultar(string url)
    {
        // HttpClient es desechable (IDisposable)
        using (var client = new HttpClient())
        {
            // Es buena práctica añadir un User-Agent
            client.DefaultRequestHeaders.Add("User-Agent", "EPLAN-Script-Client");
            
            // Hacemos el GET síncrono (.Result)
            HttpResponseMessage respuesta = client.GetAsync(url).Result;

            if (respuesta.IsSuccessStatusCode)
            {
                string contenido = respuesta.Content.ReadAsStringAsync().Result;
                MessageBox.Show("Respuesta de API:\n\n" + contenido, "Github Zen");
            }
            else
            {
                MessageBox.Show("Error HTTP: " + respuesta.StatusCode);
            }
        }
    }
}
