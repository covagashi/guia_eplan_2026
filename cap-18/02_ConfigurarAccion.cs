using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap18_ComandoConParametros
{
    public class ConfigurarAccion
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

                ActionCallingContext accExport = new ActionCallingContext();
                accExport.AddParameter("TYPE", "PDFPROJECTSCHEME");
                accExport.AddParameter("EXPORTFILE", @"C:\temp\export.pdf");

                bool resultado = cli.Execute("export", accExport);

                if (resultado)
                {
                    MessageBox.Show("Exportacion ejecutada correctamente");
                }
                else
                {
                    MessageBox.Show("Error al ejecutar la accion de exportacion");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}