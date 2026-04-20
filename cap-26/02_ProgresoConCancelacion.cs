// ==================================================
// Capítulo 35: SimpleProgress - Progreso simple
// Ejemplo 2: Progreso con cancelación y validaciones
// ==================================================
// Referencia: EPLAN-Scripting-4.0/08_Progressbar/01_SimpleProgress.cs
// Adaptado para propósitos educativos
//
// Este script demuestra un uso profesional de Progress con:
// - Cancelación por usuario
// - Confirmación antes de cancelar
// - Logging de cada paso
// - Manejo robusto de errores

using System;
using System.Threading;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class ProgresoConCancelacion
{
    [Start]
    public void Function()
    {
        // ==================================================
        // CONFIGURACIÓN
        // ==================================================

        // Número de operaciones a procesar
        int totalOperaciones = 20;

        // Variable para rastrear cuántas se completaron
        int operacionesCompletadas = 0;

        // ¿El usuario canceló?
        bool canceladoPorUsuario = false;

        // ==================================================
        // PASO 1: CREAR Y CONFIGURAR PROGRESS
        // ==================================================

        RegistrarMensaje("Iniciando proceso con " + totalOperaciones.ToString() + " operaciones...", MessageLevel.Message);

        // Crear barra de progreso
        Progress progreso = new Progress("ProcesoLargo");

        // Configurar cancelación
        progreso.SetAllowCancel(true);       // Mostrar botón "Cancelar"
        progreso.SetAskOnCancel(true);       // Pedir confirmación antes de cancelar

        // Configurar pasos
        progreso.SetNeededSteps(totalOperaciones);

        // Título de la ventana
        progreso.SetTitle("Procesando operaciones");

        // Mostrar inmediatamente
        progreso.ShowImmediately();

        // ==================================================
        // PASO 2: EJECUTAR OPERACIÓN CON VERIFICACIÓN DE CANCELACIÓN
        // ==================================================

        try
        {
            // Iterar sobre las operaciones
            for (int i = 0; i < totalOperaciones; i++)
            {
                // ==================================================
                // VERIFICAR CANCELACIÓN ANTES DE CADA ITERACIÓN
                // ==================================================

                if (progreso.Canceled())
                {
                    // El usuario hizo clic en "Cancelar" y confirmó
                    canceladoPorUsuario = true;

                    RegistrarMensaje(
                        "Operación cancelada por el usuario en el paso " + (i + 1).ToString(),
                        MessageLevel.Warning
                    );

                    MessageBox.Show(
                        "Operación cancelada por el usuario.\n\n" +
                        "Operaciones completadas: " + operacionesCompletadas.ToString() + " de " + totalOperaciones.ToString(),
                        "Cancelado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    break; // Salir del bucle
                }

                // ==================================================
                // ACTUALIZAR INFORMACIÓN DE PROGRESO
                // ==================================================

                // Actualizar texto visible al usuario
                string textoAccion = "Procesando operación " + (i + 1).ToString() + " de " + totalOperaciones.ToString();
                progreso.SetActionText(textoAccion);

                // También cambiar el título cada 5 pasos (opcional)
                if (i % 5 == 0)
                {
                    progreso.SetTitle("Procesando... " + ((i * 100) / totalOperaciones).ToString() + "%");
                }

                // Registrar en el log de EPLAN
                RegistrarMensaje(textoAccion, MessageLevel.Message);

                // ==================================================
                // EJECUTAR LA OPERACIÓN REAL
                // ==================================================

                try
                {
                    // AQUÍ VA TU CÓDIGO REAL
                    // Ejemplos:
                    // - Exportar un archivo
                    // - Procesar un componente
                    // - Generar un reporte
                    // - Actualizar datos

                    // Para este ejemplo, simulamos con Thread.Sleep()
                    Thread.Sleep(300); // Simula 300ms de trabajo

                    // Incrementar contador de completadas
                    operacionesCompletadas++;
                }
                catch (Exception ex)
                {
                    // Error en una operación individual
                    // Registrar pero continuar con las siguientes
                    string mensajeError = "Error en operación " + (i + 1).ToString() + ": " + ex.Message;

                    RegistrarMensaje(mensajeError, MessageLevel.Error);

                    DialogResult continuar = MessageBox.Show(
                        mensajeError + "\n\n¿Deseas continuar con las siguientes operaciones?",
                        "Error en operación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (continuar != DialogResult.Yes)
                    {
                        break; // Usuario eligió no continuar
                    }
                }

                // ==================================================
                // AVANZAR LA BARRA DE PROGRESO
                // ==================================================

                progreso.Step(1);
            }

            // ==================================================
            // PASO 3: MOSTRAR RESULTADO FINAL
            // ==================================================

            if (!canceladoPorUsuario)
            {
                RegistrarMensaje(
                    "Proceso completado. " + operacionesCompletadas.ToString() + " operaciones procesadas.",
                    MessageLevel.Message
                );

                MessageBox.Show(
                    "Proceso completado exitosamente.\n\n" +
                    "Total de operaciones: " + totalOperaciones.ToString() + "\n" +
                    "Completadas: " + operacionesCompletadas.ToString() + "\n" +
                    "Fallidas: " + (totalOperaciones - operacionesCompletadas).ToString(),
                    "Completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (Exception ex)
        {
            // Error general en todo el proceso
            string mensajeError = "Error general en el proceso: " + ex.Message;

            RegistrarMensaje(mensajeError, MessageLevel.Error);

            MessageBox.Show(
                mensajeError + "\n\n" +
                "Operaciones completadas antes del error: " + operacionesCompletadas.ToString(),
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            // ==================================================
            // PASO 4: CERRAR PROGRESO (CRÍTICO)
            // ==================================================

            // SIEMPRE cerrar el progreso, incluso si hubo error o cancelación
            progreso.EndPart(true);

            RegistrarMensaje("Ventana de progreso cerrada.", MessageLevel.Message);
        }
    }

    // ==================================================
    // MÉTODO AUXILIAR: LOGGING
    // ==================================================

    /// <summary>
    /// Registra un mensaje en la ventana "Mensajes de sistema" de EPLAN
    /// </summary>
    private void RegistrarMensaje(string texto, MessageLevel nivel)
    {
        try
        {
            BaseException mensaje = new BaseException(texto, nivel);
            mensaje.FixMessage();
        }
        catch
        {
            // Si falla el logging, no interrumpir el flujo principal
        }
    }
}

// ==================================================
// CARACTERÍSTICAS AVANZADAS DE ESTE SCRIPT:
// ==================================================
//
// 1. Cancelación con confirmación
//    - SetAllowCancel(true) muestra botón "Cancelar"
//    - SetAskOnCancel(true) pide confirmación al cancelar
//    - Canceled() verifica si el usuario canceló
//
// 2. Verificación antes de cada iteración
//    - if (progreso.Canceled()) permite salir del bucle
//    - Evita procesar si el usuario ya canceló
//
// 3. Manejo de errores por operación
//    - Try-catch dentro del bucle
//    - Permite continuar si falla una operación individual
//    - Pregunta al usuario si desea continuar
//
// 4. Contador de operaciones completadas
//    - Rastrea cuántas se completaron vs. total
//    - Muestra estadísticas al final
//
// 5. Logging completo
//    - Registra inicio, cada paso, errores y fin
//    - Útil para auditoría y debugging
//
// 6. Título dinámico
//    - Cambia cada 5 pasos para mostrar porcentaje
//    - Opcional pero mejora experiencia de usuario
//
// ==================================================
// FLUJO DE CANCELACIÓN:
// ==================================================
//
// 1. Usuario hace clic en "Cancelar"
// 2. SetAskOnCancel(true) hace que aparezca diálogo:
//    "¿Realmente desea cancelar?"
// 3. Si usuario confirma:
//    - Canceled() devuelve true
//    - Script detecta en próxima iteración
//    - Ejecuta break para salir del bucle
//    - finally cierra el progreso
//
// ==================================================
// CASOS DE USO:
// ==================================================
//
// 1. Procesar lista larga de archivos
//    - Permitir cancelar si el usuario se arrepiente
//    - Mostrar cuántos archivos se procesaron antes de cancelar
//
// 2. Exportar múltiples formatos
//    - Usuario puede cancelar si solo necesitaba algunos
//    - Ver progreso de cada exportación
//
// 3. Actualización masiva de componentes
//    - Operación larga (minutos)
//    - Usuario puede cancelar si detecta error
//    - Saber cuántos componentes se actualizaron
//
// 4. Generación de reportes complejos
//    - Mostrar qué reporte se está generando
//    - Permitir cancelar si tarda demasiado
//
// ==================================================
// PERSONALIZACIÓN:
// ==================================================
//
// 1. Desactivar confirmación al cancelar:
//    progreso.SetAskOnCancel(false);
//    // Cancela inmediatamente sin preguntar
//
// 2. No permitir cancelación:
//    // Simplemente no llames SetAllowCancel()
//    // o llama con false:
//    progreso.SetAllowCancel(false);
//
// 3. Verificar cancelación cada N iteraciones:
//    if (i % 10 == 0 && progreso.Canceled())
//        break;
//    // Verifica solo cada 10 iteraciones (más eficiente)
//
// 4. Actualizar título con información útil:
//    int porcentaje = (i * 100) / totalOperaciones;
//    progreso.SetTitle("Progreso: " + porcentaje.ToString() + "% completado");
//
// ==================================================
