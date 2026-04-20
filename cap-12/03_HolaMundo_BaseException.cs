//
// Proyecto: Hola Mundo - BaseException
// Capítulo: 12 - El atributo [Start]
// Descripción: Usar BaseException para mostrar mensajes en "Mensajes de sistema"
// Fecha: Enero 2026
//
// Nota: BaseException NO muestra ventana emergente.
//       El mensaje aparece en la ventana "Mensajes de sistema" de EPLAN.
//

using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap12_Start
{
    public class HolaMundo_BaseException
    {
        [Start]
        public void Ejecutar()
        {
            // Mensaje informativo en "Mensajes de sistema"
            // - MessageLevel.Message: Nivel informativo (icono azul)
            // - FixMessage(): Registra el mensaje en el sistema
            new BaseException(
                "Script ejecutado correctamente usando el atributo [Start].\n" +
                "Este mensaje aparece en 'Mensajes de sistema' de EPLAN.",
                MessageLevel.Message
            ).FixMessage();

            // También puedes usar otros niveles:

            // Advertencia (icono amarillo)
            new BaseException(
                "Esto es una advertencia de ejemplo",
                MessageLevel.Warning
            ).FixMessage();

            // Error (icono rojo)
            new BaseException(
                "Esto es un error de ejemplo",
                MessageLevel.Error
            ).FixMessage();
        }
    }
}
