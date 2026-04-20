using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap19_MultiplesParametros
{
    public class MultiplesParametros
    {
        [DeclareAction("ConfigurarProyectoParams")]
        public void Action(string ProjectName, string Customer, string Location, string Developed)
        {
            if (string.IsNullOrEmpty(ProjectName))
                ProjectName = PathMap.SubstitutePath("$(PROJECTNAME)");
            if (string.IsNullOrEmpty(Customer))
                Customer = "Cliente no especificado";
            if (string.IsNullOrEmpty(Location))
                Location = "Ubicacion no especificada";
            if (string.IsNullOrEmpty(Developed))
                Developed = "Desarrollador no especificado";

            string mensaje = "Configurando proyecto:\n\n" +
                            "Proyecto: " + ProjectName + "\n" +
                            "Cliente: " + Customer + "\n" +
                            "Ubicacion: " + Location + "\n" +
                            "Desarrollado por: " + Developed;

            MessageBox.Show(mensaje, "Configuracion de Proyecto");
        }

        [Start]
        public void Function()
        {
            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("ProjectName", PathMap.SubstitutePath("$(PROJECTNAME)"));

            CommandLineInterpreter cli = new CommandLineInterpreter();
            cli.Execute("ConfigurarProyectoParams", acc);
        }
    }
}