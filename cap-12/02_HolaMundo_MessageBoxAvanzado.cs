//
// Proyecto: Hola Mundo - MessageBox avanzado
// Capítulo: 12 - El atributo [Start]
// Descripción: MessageBox con título, icono y formato multilínea
// Fecha: Enero 2026
//


using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap12_Start
{
    public class HolaMundo_MessageBoxAvanzado
    {
        [Start]
        public void Ejecutar()
        {
            // MessageBox con parámetros adicionales:
            // - Mensaje multilínea (\n para saltos de línea)
            // - Título de la ventana
            // - Botón (OK)
            // - Icono (Information)
            MessageBox.Show(
                "Este es tu primer script en EPLAN API.\n\n" +
                "Has usado correctamente el atributo [Start] para " +
                "marcar el punto de entrada del script.\n\n" +
                "Scripting is great!",
                "Felicitaciones",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
