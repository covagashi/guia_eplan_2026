using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap16_ComandoSimple
{
    public class AbrirReportesCompleto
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
                        "No hay proyecto abierto.\n\nAbre un proyecto antes de ejecutar este script.",
                        "Sin proyecto",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CommandLineInterpreter cli = new CommandLineInterpreter();
                ActionCallingContext acc = new ActionCallingContext();
                acc.AddParameter("TYPE", "PROJECT");

                bool resultado = cli.Execute("check", acc);

                if (resultado)
                {
                    MessageBox.Show(
                        "Verificacion completada.\n\nProyecto: " + nombreProyecto,
                        "Exito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo verificar el proyecto.\n\nVerifica el estado de EPLAN y los permisos.",
                        "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al ejecutar comando:\n\n" + ex.Message + "\n\nTipo: " + ex.GetType().Name,
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}