// ==================================================
// Capítulo 35: SimpleProgress - Progreso simple
// Ejemplo 1: Barra de progreso básica
// ==================================================
// Adaptado para propósitos educativos
//
// Este script demuestra cómo usar la clase Progress para mostrar
// una barra de progreso simple durante operaciones largas

using System.Threading;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class ProgresoSimpleBasico
{
    [Start]
    public void Function()
    {
        // ==================================================
        // CONFIGURACIÓN
        // ==================================================

        // Número de pasos que simulará la operación
        int totalPasos = 10;

        // ==================================================
        // PASO 1: CREAR Y CONFIGURAR PROGRESS
        // ==================================================

        // Crear instancia de Progress con un identificador
        Progress progreso = new Progress("ProgresoBasico");

        // Definir cuántos pasos tendrá la operación completa
        // Esto debe coincidir con el número de veces que llames Step()
        progreso.SetNeededSteps(totalPasos);

        // Establecer el título de la ventana de progreso
        progreso.SetTitle("Procesando operación");

        // Mostrar la ventana inmediatamente (no esperar)
        // Útil para operaciones que sabes que tardarán varios segundos
        progreso.ShowImmediately();

        // ==================================================
        // PASO 2: EJECUTAR OPERACIÓN CON PROGRESO
        // ==================================================

        try
        {
            // Iterar los pasos de la operación
            for (int i = 0; i < totalPasos; i++)
            {
                // Actualizar el texto que ve el usuario
                // Debe ser descriptivo del paso actual
                progreso.SetActionText("Procesando paso " + (i + 1).ToString() + " de " + totalPasos.ToString());

                // Avanzar la barra de progreso 1 paso
                progreso.Step(1);

                // ==================================================
                // AQUÍ VA TU OPERACIÓN REAL
                // ==================================================
                // Ejemplos:
                // - Procesar un archivo
                // - Exportar una página
                // - Actualizar un componente
                // - Generar un reporte
                //
                // Para este ejemplo, simulamos trabajo con Thread.Sleep()
                Thread.Sleep(500); // Simula 500ms de trabajo
            }

            // ==================================================
            // PASO 3: CONFIRMAR FINALIZACIÓN
            // ==================================================

            MessageBox.Show(
                "Operación completada exitosamente.\n\n" +
                "Se procesaron " + totalPasos.ToString() + " pasos.",
                "Completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        finally
        {
            // ==================================================
            // PASO 4: CERRAR PROGRESO (CRÍTICO)
            // ==================================================

            // SIEMPRE cerrar el progreso en un bloque finally
            // Esto garantiza que la ventana se cierre incluso si hay errores
            // true = cerrar la ventana de progreso
            progreso.EndPart(true);

            // Si no llamas EndPart(true), la ventana quedará abierta
            // y EPLAN podría bloquearse
        }
    }
}

// ==================================================
// NOTAS IMPORTANTES:
// ==================================================
//
// 1. SetNeededSteps() define el total de pasos
//    - Debe coincidir con el número de veces que llamas Step()
//    - Si defines 10 pasos pero solo llamas Step() 5 veces,
//      la barra quedará al 50%
//
// 2. Step(1) avanza la barra 1 paso
//    - Puedes avanzar más de 1 paso: Step(5)
//    - Útil si algunas iteraciones valen más que otras
//
// 3. SetActionText() actualiza el texto visible
//    - Llamar en cada iteración para mostrar progreso actual
//    - Ser específico: "Exportando archivo.pdf" mejor que "Procesando..."
//
// 4. ShowImmediately() muestra la ventana al instante
//    - Si lo omites, la ventana aparece después de un delay
//    - Útil para evitar "parpadeo" en operaciones rápidas
//    - Úsalo cuando sepas que la operación tardará varios segundos
//
// 5. EndPart(true) DEBE estar en finally
//    - Cierra la ventana de progreso
//    - Si no lo llamas, la ventana queda abierta
//    - EPLAN puede bloquearse
//    - finally garantiza que se ejecuta incluso con errores
//
// 6. Thread.Sleep() es solo para demostración
//    - En tu código real, reemplázalo con tu operación
//    - Ejemplos: leer archivo, exportar, procesar datos, etc.
//
// ==================================================
// CUÁNDO USAR BARRAS DE PROGRESO:
// ==================================================
//
// Regla general: Operaciones > 2-3 segundos
//
// SÍ usar:
// - Procesar 100+ archivos
// - Exportar múltiples formatos
// - Iterar sobre 500+ componentes
// - Generar reportes complejos
// - Operaciones de red (descargas, uploads)
//
// NO usar:
// - Operaciones instantáneas (< 1 segundo)
// - Operaciones que no son iterativas
// - Cuando no puedes calcular pasos totales
//
// ==================================================
// CÓMO PERSONALIZAR:
// ==================================================
//
// 1. Cambiar el número de pasos:
//    totalPasos = 50; // Procesa 50 items
//
// 2. Cambiar el título:
//    progreso.SetTitle("Exportando proyectos");
//
// 3. Personalizar mensajes:
//    progreso.SetActionText("Exportando: " + nombreArchivo);
//
// 4. Procesar datos reales en lugar de simulación:
//    string[] archivos = Directory.GetFiles(@"C:\proyectos", "*.elk");
//    progreso.SetNeededSteps(archivos.Length);
//
//    for (int i = 0; i < archivos.Length; i++)
//    {
//        progreso.SetActionText("Procesando: " + Path.GetFileName(archivos[i]));
//        progreso.Step(1);
//
//        // Procesar archivo[i] aquí
//    }
//
// ==================================================
// MEJORA: USAR USING STATEMENT
// ==================================================
//
// Alternativa moderna con using (auto-dispose):
//
// using (Progress progreso = new Progress("MiProgreso"))
// {
//     progreso.SetNeededSteps(10);
//     progreso.ShowImmediately();
//
//     for (int i = 0; i < 10; i++)
//     {
//         progreso.SetActionText("Paso " + (i + 1).ToString());
//         progreso.Step(1);
//         Thread.Sleep(500);
//     }
//
//     progreso.EndPart(true);
// }
// // using automáticamente llama Dispose() al salir
//
// ==================================================
