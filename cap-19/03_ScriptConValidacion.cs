using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap19_ScriptConValidacion
{
    public class ScriptConValidacion
    {
        [DeclareAction("ValidarParametros")]
        public void Action(string ProjectName, string Customer)
        {
            if (string.IsNullOrEmpty(ProjectName))
                ProjectName = PathMap.SubstitutePath("$(PROJECTNAME)");

            if (string.IsNullOrEmpty(ProjectName) || ProjectName.StartsWith("$("))
            {
                MessageBox.Show("Error: No se pudo obtener el nombre del proyecto",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(Customer))
                Customer = "Cliente no especificado";

            MessageBox.Show(
                "Proyecto: " + ProjectName + "\n" +
                "Cliente: " + Customer,
                "Datos del proyecto");
        }

        [Start]
        public void Function()
        {
            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("ProjectName", PathMap.SubstitutePath("$(PROJECTNAME)"));

            CommandLineInterpreter cli = new CommandLineInterpreter();
            cli.Execute("ValidarParametros", acc);
        }
    }
}