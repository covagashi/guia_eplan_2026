// ==================================================
// Capítulo 72: Cliente HTTP para Realtime (Puente)
// Ejemplo 1: Enviar mensajes a un Hub (Simulado)
// ==================================================
// La mayoría de los scripts de EPLAN no pueden cargar fácilmente las librerías
// de SignalR (.NET Standard/Core).
// La solución robusta es enviar los datos vía HTTP POST a un servidor intermedio
// que luego los retransmite vía WebSockets/SignalR a los clientes web.
//
// Referencia necesaria para System.Net.Http:
// #r "System.Net.Http.dll"

using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Eplan.EplApi.Scripting;
using Eplan.EplApi.Base;

public class C72_SignalR_Bridge
{
    // URL de nuestro servidor intermedio (API Controller)
    private const string ApiUrl = "http://localhost:5000/api/broadcast";

    [Start]
    public void NotificarEvento()
    {
        try
        {
            // Simulamos un evento de larga duración
            Log("Iniciando proceso pesado...");
            System.Threading.Thread.Sleep(500); // Trabajo simulado
            
            Broadcast("PROGRESO", "Iniciando compilación");
            System.Threading.Thread.Sleep(500);
            
            Broadcast("PROGRESO", "Generando gráficos");
            System.Threading.Thread.Sleep(500);
            
            Broadcast("EXITO", "Proceso 100% completado");
            Log("Proceso finalizado.");
        }
        catch (Exception ex)
        {
            Broadcast("ERROR", ex.Message);
        }
    }

    // Método helper para enviar el POST
    private void Broadcast(string tipo, string mensaje)
    {
        using (var client = new HttpClient())
        {
            try 
            {
                // JSON simple
                string json = "{\"type\":\"" + tipo + "\", \"message\":\"" + mensaje + "\"}";
                
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                // timeout corto para no bloquear EPLAN si el servidor está caído
                client.Timeout = TimeSpan.FromSeconds(2);
                
                // Enviar y olvidar (o esperar confirmación mínima)
                var result = client.PostAsync(ApiUrl, content).Result;
            }
            catch(Exception)
            {
                // Si falla el servidor de realtime, EPLAN no debe detenerse.
                // Ignoramos el error silenciosamente o lo logueamos internamente.
            }
        }
    }

    private void Log(string msg)
    {
        new BaseException(msg, MessageLevel.Message).FixMessage();
    }
}
