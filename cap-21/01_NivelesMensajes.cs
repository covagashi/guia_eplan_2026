// Capítulo 21: BaseException - Mensajes del sistema
// Ejemplo básico del script oficial
//

using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class NivelesMensajes
{
    [Start]
    public void Function()
    {
        // Mensaje informativo (Message)
        // Uso: Informar progreso, confirmaciones, datos generales
        BaseException mensaje = new BaseException(
            "Proceso iniciado correctamente",
            MessageLevel.Message
        );
        mensaje.FixMessage();

        // Simular trabajo
        System.Threading.Thread.Sleep(1000);

        // Advertencia (Warning)
        // Uso: Algo inusual pero no crítico, el proceso continúa
        BaseException advertencia = new BaseException(
            "Advertencia: Algunos componentes no tienen designación",
            MessageLevel.Warning
        );
        advertencia.FixMessage();

        // Simular más trabajo
        System.Threading.Thread.Sleep(1000);

        // Error (Error)
        // Uso: Algo salió mal, operación fallida
        BaseException error = new BaseException(
            "Error: No se pudo generar el reporte completo",
            MessageLevel.Error
        );
        error.FixMessage();

        
        // No bloquean EPLAN, el usuario puede seguir trabajando
    }
}
