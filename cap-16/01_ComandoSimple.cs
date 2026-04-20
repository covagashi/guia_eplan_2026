using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap16_ComandoSimple
{
    public class ComandoSimple
    {
        [Start]
        public void Function()
        {
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

            if (string.IsNullOrEmpty(nombreProyecto) || nombreProyecto.StartsWith("$("))
            {
                MessageBox.Show(
                    "No hay proyecto abierto.\nAbre un proyecto antes de ejecutar este script.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            CommandLineInterpreter cli = new CommandLineInterpreter();

            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("TYPE", "PROJECT");

            bool resultado = cli.Execute("check", acc);

            if (resultado)
            {
                new BaseException("Verificacion completada", MessageLevel.Message).FixMessage();
            }
            else
            {
                MessageBox.Show("No se pudo ejecutar la verificacion.", "Error");
            }
        }
    }
}