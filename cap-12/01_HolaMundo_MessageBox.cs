//
// Proyecto: Hola Mundo - MessageBox básico
// Capítulo: 12 - El atributo [Start]
// Descripción: El script más simple posible usando el atributo [Start]
// Fecha: Enero 2026
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap12_Start
{
    public class HolaMundo_MessageBox
    {
        [Start]
        public void Ejecutar()
        {
            // Mostrar mensaje simple en ventana emergente
            MessageBox.Show("¡Hola desde EPLAN!");
        }
    }
}
