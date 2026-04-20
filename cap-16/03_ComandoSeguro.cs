using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

namespace Cap16_ComandoSimple
{
    public class ComandoSeguro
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

                if (!resultado)
                {
                    MessageBox.Show(
                        "El comando no se pudo ejecutar.\n\nPosibles causas:\n- Faltan permisos\n- Estado de EPLAN incorrecto",
                        "Comando no ejecutado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    new BaseException("Verificacion completada", MessageLevel.Message).FixMessage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar comando:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}