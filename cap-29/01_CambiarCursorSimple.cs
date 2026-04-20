// ==================================================
// Capítulo 39: Cambiar Cursor Durante Operaciones
// Ejemplo 1: Script simple con cambio de cursor
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra cómo cambiar el cursor del mouse
// durante operaciones largas para dar feedback visual al usuario

using System;
using System.Threading;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class CambiarCursorSimple
{
    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        // ==================================================
        // GUARDAR CURSOR ORIGINAL
        // ==================================================
        // Buena práctica: guardar el cursor actual antes de cambiarlo
        // para restaurarlo exactamente al estado original

        Cursor cursorOriginal = Cursor.Current;

        try
        {
            // ==================================================
            // FASE 1: INICIANDO (AppStarting)
            // ==================================================
            // AppStarting = Flecha + reloj de arena
            // Indica que el sistema está iniciando una operación
            // pero la UI aún responde

            RegistrarMensaje("Iniciando proceso...", MessageLevel.Message);

            Cursor.Current = Cursors.AppStarting;

            // Simular preparación (1-3 segundos)
            // En un script real, aquí irían validaciones, carga de datos, etc.
            Thread.Sleep(2000);

            // ==================================================
            // FASE 2: PROCESANDO (WaitCursor)
            // ==================================================
            // WaitCursor = Solo reloj de arena
            // Indica que el usuario debe esperar
            // Operación larga en curso

            RegistrarMensaje("Ejecutando operación larga...", MessageLevel.Message);

            Cursor.Current = Cursors.WaitCursor;

            // Simular operación larga (5-10 segundos)
            // En un script real, aquí iría la operación pesada:
            // - Exportar archivos
            // - Procesar muchos componentes
            // - Generar reportes complejos
            Thread.Sleep(5000);

            // ==================================================
            // FASE 3: FINALIZANDO (AppStarting nuevamente)
            // ==================================================
            // Volver a AppStarting para indicar que estamos terminando
            // pero aún no hemos acabado completamente

            RegistrarMensaje("Finalizando proceso...", MessageLevel.Message);

            Cursor.Current = Cursors.AppStarting;

            // Simular finalización (guardar, limpiar, etc.)
            Thread.Sleep(2000);

            // ==================================================
            // CONFIRMAR ÉXITO
            // ==================================================

            RegistrarMensaje("Proceso completado exitosamente", MessageLevel.Message);

            MessageBox.Show(
                "Operación completada exitosamente.\n\n" +
                "Fases ejecutadas:\n" +
                "1. Preparación (AppStarting)\n" +
                "2. Procesamiento (WaitCursor)\n" +
                "3. Finalización (AppStarting)",
                "Proceso Completado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            // ==================================================
            // MANEJO DE ERRORES
            // ==================================================

            string mensajeError = "Error durante el proceso: " + ex.Message;

            RegistrarMensaje(mensajeError, MessageLevel.Error);

            MessageBox.Show(
                mensajeError,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            // ==================================================
            // RESTAURAR CURSOR ORIGINAL (CRÍTICO)
            // ==================================================
            // SIEMPRE restaurar el cursor en el bloque finally
            // Esto garantiza que se ejecuta incluso si hay errores
            // Si no restauras el cursor, quedará como WaitCursor
            // permanentemente, confundiendo al usuario

            Cursor.Current = cursorOriginal;

            RegistrarMensaje("Cursor restaurado al estado original", MessageLevel.Message);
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
            // Si falla el logging, no interrumpir el flujo
        }
    }
}
