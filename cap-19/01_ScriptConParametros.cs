using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap19_ScriptConParametros
{
    public class ScriptConParametros
    {
        [DeclareAction("ScriptConParametros")]
        public void Action(string ProjectName)
        {
            if (string.IsNullOrEmpty(ProjectName))
            {
                ProjectName = PathMap.SubstitutePath("$(PROJECTNAME)");
            }

            MessageBox.Show("Nombre del proyecto: " + ProjectName);
        }

        [Start]
        public void Function()
        {
            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("ProjectName", PathMap.SubstitutePath("$(PROJECTNAME)"));

            CommandLineInterpreter cli = new CommandLineInterpreter();
            cli.Execute("ScriptConParametros", acc);
        }
    }
}