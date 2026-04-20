// ==================================================
// Capítulo 73: EPLAN Remoting
// Ejemplo 1: Aplicación Externa de Consola
// ==================================================
// IMPORTANTE: Este código NO es un script para ejecutar DENTRO de EPLAN.
// Es el código fuente para una APLICACIÓN DE CONSOLA (.exe) independiente
// que controla EPLAN desde fuera.
//
// Requisitos:
// - Referencia a Eplan.EplApi.RemoteClient.dll
// - Visual Studio para compilarlo como .exe

using System;
using System.Collections.Generic;
using System.Linq;
using Eplan.EplApi.RemoteClient; // Namespace clave

namespace EplanControllerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Buscando instancias de EPLAN activas...");

            EplanRemoteClient remote = new EplanRemoteClient();
            List<EplanServerData> instancias = new List<EplanServerData>();
            
            // 1. Descubrimiento: Qué EPLANes hay corriendo?
            remote.GetActiveEplanServersOnLocalMachine(out instancias);

            if (instancias.Count == 0)
            {
                Console.WriteLine("No se encontró ningún EPLAN abierto.");
                return;
            }

            // Seleccionamos la última versión abierta
            var target = instancias.OrderBy(x => x.EplanVersion).Last();
            Console.WriteLine(string.Format("Conectando a EPLAN {0} en puerto {1}...", target.EplanVersion, target.ServerPort));

            try
            {
                // 2. Conexión
                // SynchronousMode = true espera a que la acción termine antes de devolver control
                remote.SynchronousMode = true;
                
                // Conectamos (Host, Puerto, Timeout)
                remote.Connect("localhost", target.ServerPort.ToString(), TimeSpan.FromSeconds(5));

                // 3. Ejecución Remota
                Console.WriteLine("Ejecutando acción de prueba...");
                
                // Podemos llamar cualquier acción CLI. Por ejemplo: exportar lista de páginas
                // Nota: Los parámetros se pasan como string, igual que en CLI
                // Sintaxis: Accion /Param:Valor
                remote.ExecuteAction("check");

                Console.WriteLine("Acción completada.");

                // 4. Desconexión
                remote.Disconnect();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error de comunicación: " + ex.Message);
            }
        }
    }
}
