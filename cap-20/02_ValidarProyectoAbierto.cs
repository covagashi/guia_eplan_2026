// Capítulo 20: PathMap - Variables del sistema
// Ejemplo pedagógico: Validar si hay proyecto abierto

using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class ValidarProyectoAbierto
{
    [Start]
    public void Function()
    {
        // Obtener nombre del proyecto
        string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

        // Verificar si se obtuvo un valor válido
        if (string.IsNullOrEmpty(nombreProyecto))
        {
            MessageBox.Show(
                "No hay ningún proyecto abierto.\n\n" +
                "Por favor, abre un proyecto antes de ejecutar este script.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        // Si llegamos aquí, hay un proyecto abierto
        MessageBox.Show(
            "Proyecto abierto: " + nombreProyecto,
            "Información",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }
}
