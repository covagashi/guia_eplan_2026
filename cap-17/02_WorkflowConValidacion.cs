using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;
using System.Windows.Forms;

namespace Cap17_MultiplesComandos
{
    public class WorkflowConValidacion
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
                bool resultado1 = cli.Execute("generate", accGen);
                if (!resultado1)
                {
                    MessageBox.Show("Error al generar conexiones");
                    return;
                }

                bool resultado2 = cli.Execute("compress");
                if (!resultado2)
                {
                    MessageBox.Show("Error al comprimir proyecto");
                    return;
                }

                ActionCallingContext accCheck = new ActionCallingContext();
                accCheck.AddParameter("TYPE", "PROJECT");
                bool resultado3 = cli.Execute("check", accCheck);
                if (!resultado3)
                {
                    MessageBox.Show("Error al verificar proyecto");
                    return;
                }

                MessageBox.Show("Workflow completado exitosamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}