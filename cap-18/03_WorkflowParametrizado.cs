using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;
using System.Windows.Forms;

namespace Cap18_ComandoConParametros
{
    public class WorkflowParametrizado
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

                ActionCallingContext accGen = new ActionCallingContext();
                accGen.AddParameter("TYPE", "CONNECTIONS");
                cli.Execute("generate", accGen);

                ActionCallingContext accExport = new ActionCallingContext();
                accExport.AddParameter("TYPE", "PDFPROJECTSCHEME");
                accExport.AddParameter("EXPORTFILE", @"C:\temp\" + nombreProyecto + ".pdf");
                cli.Execute("export", accExport);

                MessageBox.Show("Workflow completado");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}