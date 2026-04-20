//
// Proyecto: Múltiples Acciones
// Capítulo: 13 - El atributo [DeclareAction]
// Descripción: Múltiples acciones declaradas en el mismo script
// Fecha: Enero 2026
//
// Uso:
//   Acciones disponibles:
//   - MostrarProyecto: Muestra información del proyecto
//   - MostrarRuta: Muestra la ruta del proyecto
//   - MostrarTodo: Ejecuta ambas acciones en secuencia
//
// Demostración:
//   Este script muestra cómo tener múltiples [DeclareAction] en un solo archivo
//   y cómo reutilizar código entre acciones.
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;
using Eplan.EplApi.Base;

namespace Cap13_DeclareAction
{
    public class MultipleAcciones
    {
        // Acción 1: Mostrar nombre del proyecto
        [DeclareAction("MostrarProyecto")]
        public void MostrarProyecto()
        {
            string nombre = PathMap.SubstitutePath("$(PROJECTNAME)");

            MessageBox.Show(
                "Proyecto actual: " + nombre,
                "Información de Proyecto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Acción 2: Mostrar ruta del proyecto
        [DeclareAction("MostrarRuta")]
        public void MostrarRuta()
        {
            string ruta = PathMap.SubstitutePath("$(PROJECTPATH)");

            MessageBox.Show(
                "Ruta del proyecto: " + ruta,
                "Ruta de Proyecto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // Acción 3: Workflow completo (reutiliza las dos anteriores)
        [DeclareAction("MostrarTodo")]
        public void MostrarTodo()
        {
            // Llamar a la primera acción
            MostrarProyecto();

            // Llamar a la segunda acción
            MostrarRuta();

            // Mensaje final
            MessageBox.Show(
                "Workflow completado:\n" +
                "1. Nombre mostrado\n" +
                "2. Ruta mostrada",
                "Workflow Completo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
