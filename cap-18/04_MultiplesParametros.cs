using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap18_ComandoConParametros
{
    public class MultiplesParametros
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

            try
            {
                CommandLineInterpreter cli = new CommandLineInterpreter();

                ActionCallingContext acc = new ActionCallingContext();
                acc.AddParameter("TYPE", "PDFPROJECTSCHEME");
                acc.AddParameter("EXPORTFILE", @"C:\temp\" + nombreProyecto + ".pdf");

                bool resultado = cli.Execute("export", acc);

                if (resultado)
                {
                    MessageBox.Show(
                        "Comando ejecutado con exito",
                        "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Error al ejecutar comando.\nVerifica los parametros.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}