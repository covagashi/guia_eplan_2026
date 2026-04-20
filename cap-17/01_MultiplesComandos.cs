using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;
using System.Windows.Forms;

namespace Cap17_MultiplesComandos
{
    public class MultiplesComandos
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

            ActionCallingContext accGen = new ActionCallingContext();
            accGen.AddParameter("TYPE", "CONNECTIONS");
            cli.Execute("generate", accGen);

            cli.Execute("compress");

            ActionCallingContext accCheck = new ActionCallingContext();
            accCheck.AddParameter("TYPE", "PROJECT");
            cli.Execute("check", accCheck);

            new BaseException("Comandos ejecutados: generate, compress, check", MessageLevel.Message).FixMessage();
        }
    }
}