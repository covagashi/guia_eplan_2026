using System;
using System.Text;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;
using System.Windows.Forms;

namespace Cap17_MultiplesComandos
{
    public class WorkflowVerificacionCompleto
    {
        [Start]
        public void Function()
        {
            try
            {
                string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

                if (string.IsNullOrEmpty(nombreProyecto) || nombreProyecto.StartsWith("$("))
                {
                    MessageBox.Show(
                        "No hay proyecto abierto.\nAbre un proyecto primero.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CommandLineInterpreter cli = new CommandLineInterpreter();
                StringBuilder reporte = new StringBuilder();
                reporte.AppendLine("WORKFLOW DE VERIFICACION");
                reporte.AppendLine("======================");
                reporte.AppendLine();

                reporte.Append("1. Generando conexiones... ");
                ActionCallingContext accGen = new ActionCallingContext();
                accGen.AddParameter("TYPE", "CONNECTIONS");
                reporte.AppendLine(cli.Execute("generate", accGen) ? "OK" : "ERROR");

                reporte.Append("2. Comprimiendo proyecto... ");
                reporte.AppendLine(cli.Execute("compress") ? "OK" : "ERROR");

                reporte.Append("3. Verificando proyecto... ");
                ActionCallingContext accCheck = new ActionCallingContext();
                accCheck.AddParameter("TYPE", "PROJECT");
                reporte.AppendLine(cli.Execute("check", accCheck) ? "OK" : "ERROR");

                reporte.AppendLine();
                reporte.AppendLine("Workflow completado.");

                MessageBox.Show(reporte.ToString(), "Reporte de Verificacion",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar workflow:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}