using System;
using System.Text;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;
using System.Windows.Forms;

namespace Cap17_MultiplesComandos
{
    public class WorkflowRobusto
    {
        [Start]
        public void Function()
        {
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

            if (string.IsNullOrEmpty(nombreProyecto) || nombreProyecto.StartsWith("$("))
            {
                MessageBox.Show("No hay proyecto abierto.", "Error");
                return;
            }

            CommandLineInterpreter cli = new CommandLineInterpreter();
            StringBuilder reporte = new StringBuilder();

            ActionCallingContext accGen = new ActionCallingContext();
            accGen.AddParameter("TYPE", "CONNECTIONS");
            if (cli.Execute("generate", accGen))
                reporte.AppendLine("OK - Generacion completada");
            else
                reporte.AppendLine("ERROR - Fallo al generar");

            if (cli.Execute("compress"))
                reporte.AppendLine("OK - Compresion completada");
            else
                reporte.AppendLine("ERROR - Fallo al comprimir");

            ActionCallingContext accCheck = new ActionCallingContext();
            accCheck.AddParameter("TYPE", "PROJECT");
            if (cli.Execute("check", accCheck))
                reporte.AppendLine("OK - Verificacion completada");
            else
                reporte.AppendLine("ERROR - Fallo al verificar");

            MessageBox.Show(reporte.ToString(), "Reporte de Ejecucion");
        }
    }
}