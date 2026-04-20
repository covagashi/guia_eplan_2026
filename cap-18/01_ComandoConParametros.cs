using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap18_ComandoConParametros
{
    public class ComandoConParametros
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
            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("TYPE", "CONNECTIONS");

            bool resultado = cli.Execute("generate", acc);

            if (resultado)
                new BaseException("Comando ejecutado correctamente", MessageLevel.Message).FixMessage();
            else
                MessageBox.Show("Error al ejecutar comando con parametros");
        }
    }
}