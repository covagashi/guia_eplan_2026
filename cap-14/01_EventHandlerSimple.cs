//
// Proyecto: Event Handler Simple
// Capítulo: 14 - Event Handlers - Reaccionar a eventos
// Descripción: Event handler básico que se ejecuta al cerrar un proyecto
// Fecha: Enero 2026
//
// Uso:
//   1. Cargar script en EPLAN
//   2. Ir a: Fichero > Extras > Interfaces > Cargar
//
// Evento: onActionStart.String.XPrjActionProjectClose
// Cuándo se ejecuta: Al INICIAR la acción de cerrar proyecto
//
// Nota: Este event handler NO se ejecuta hasta que se registre.
//       Ejecuta este script una vez para registrarlo.
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap14_EventHandlers
{
    public class EventHandlerSimple
    {
        // Event Handler que se ejecuta al cerrar proyecto
        // El evento "onActionStart.String.XPrjActionProjectClose"
        // se dispara cuando el usuario inicia la acción de cerrar proyecto
        [DeclareEventHandler("onActionStart.String.XPrjActionProjectClose")]
        public void AlCerrarProyecto()
        {
            // Mostrar mensaje cuando se cierra el proyecto
            MessageBox.Show("Scripting is great!");
        }
    }
}
