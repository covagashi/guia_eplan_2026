//
// Proyecto: Event Handler permanente
// Capítulo: 15 - Register/Unregister - Carga automática
// Descripción: Registrar event handler que persiste entre sesiones
// Fecha: Enero 2026
//
// Ventaja: El event handler estará activo siempre que EPLAN esté abierto
//          sin necesidad de ejecutar el script manualmente cada vez
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap15_RegisterUnregister
{
    public class EventHandlerPermanente
    {
        // Al cargar el script, los event handlers se registran automáticamente
        [DeclareRegister]
        public void Register()
        {
            MessageBox.Show("Event handlers registrados automáticamente");
        }

        // Limpieza al cerrar
        [DeclareUnregister]
        public void UnRegister()
        {
            MessageBox.Show("Event handlers desregistrados");
        }

        // Event Handler que se ejecuta al cerrar proyecto
        // Como el script se carga con [DeclareRegister], este event handler
        // estará activo en TODAS las sesiones de EPLAN
        [DeclareEventHandler("Eplan.EplApi.OnUserPreCloseProject")]
        public void AlCerrarProyecto()
        {
            MessageBox.Show(
                "El proyecto se va a cerrar.\n\n" +
                "Este mensaje aparece gracias a un event handler permanente.",
                "Cerrando Proyecto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
