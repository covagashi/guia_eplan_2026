// Capítulo 20: PathMap - Variables del sistema
// Ejemplo básico del script oficial
// 

using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class ObtenerNombreProyecto
{
    [Start]
    public void Function()
    {
        // Obtener nombre del proyecto usando PathMap
        string projectName = PathMap.SubstitutePath("$(PROJECTNAME)");

        // Mostrar el nombre
        MessageBox.Show(projectName);
    }
}
