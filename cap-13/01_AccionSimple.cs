//
// Proyecto: Acción Simple
// Capítulo: 13 - El atributo [DeclareAction]
// Descripción: Ejemplo básico de una acción declarada con nombre específico
// Fecha: Enero 2026
//
// Uso:
//   1. Cargar script en EPLAN
//   2. Ir a: Fichero > Extras > Interfaces > Cargar
//   3. Crear un botón en la barra de herramientas
//   4. Ejecuta MiPrimeraAccion
//
// Nota: Esta acción NO se ejecuta automáticamente al abrir el archivo.
//       Debes llamarla explícitamente.
//

using System.Windows.Forms;
using Eplan.EplApi.Scripting;

namespace Cap13_DeclareAction
{
    public class AccionSimple
    {
        // Acción declarada con nombre "MiPrimeraAccion"
        // Este nombre es el que aparecerá en el menú de acciones de EPLAN
        [DeclareAction("MiPrimeraAccion")]
        public void Ejecutar()
        {
            // Mostrar mensaje confirmando la ejecución
            MessageBox.Show(
                "Has ejecutado tu primera acción declarada!\n\n" +
                "Nombre de la acción: MiPrimeraAccion",
                "Acción Ejecutada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
