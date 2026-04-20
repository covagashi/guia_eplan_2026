using System;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

namespace Cap19_ConfigurarPropiedadesProyecto
{
    public class ConfigurarPropiedadesProyecto
    {
        [DeclareAction("ConfigurarPropsProyecto")]
        public void Action(string Customer, string Description, string Location)
        {
            if (string.IsNullOrEmpty(Customer) &&
                string.IsNullOrEmpty(Description) &&
                string.IsNullOrEmpty(Location))
            {
                Customer = "Mi Empresa";
                Description = PathMap.SubstitutePath("$(PROJECTNAME)");
                Location = "Madrid";
            }

            if (string.IsNullOrEmpty(Customer)) Customer = "No especificado";
            if (string.IsNullOrEmpty(Description)) Description = "No especificado";
            if (string.IsNullOrEmpty(Location)) Location = "No especificado";

            try
            {
                CommandLineInterpreter cli = new CommandLineInterpreter();

                if (!string.IsNullOrEmpty(Customer))
                {
                    ActionCallingContext accCust = new ActionCallingContext();
                    accCust.AddParameter("PropertyIdentName", "10102");
                    accCust.AddParameter("PropertyIndex", "0");
                    accCust.AddParameter("PropertyValue", Customer);
                    cli.Execute("XEsSetProjectPropertyAction", accCust);
                }

                if (!string.IsNullOrEmpty(Description))
                {
                    ActionCallingContext accDesc = new ActionCallingContext();
                    accDesc.AddParameter("PropertyIdentName", "10011");
                    accDesc.AddParameter("PropertyIndex", "0");
                    accDesc.AddParameter("PropertyValue", Description);
                    cli.Execute("XEsSetProjectPropertyAction", accDesc);
                }

                if (!string.IsNullOrEmpty(Location))
                {
                    ActionCallingContext accLoc = new ActionCallingContext();
                    accLoc.AddParameter("PropertyIdentName", "10032");
                    accLoc.AddParameter("PropertyIndex", "0");
                    accLoc.AddParameter("PropertyValue", Location);
                    cli.Execute("XEsSetProjectPropertyAction", accLoc);
                }

                MessageBox.Show(
                    "Propiedades configuradas:\n\n" +
                    "Cliente: " + Customer + "\n" +
                    "Descripcion: " + Description + "\n" +
                    "Ubicacion: " + Location,
                    "Exito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        [Start]
        public void Function()
        {
            ActionCallingContext acc = new ActionCallingContext();
            acc.AddParameter("Customer", "Mi Empresa");
            acc.AddParameter("Description", PathMap.SubstitutePath("$(PROJECTNAME)"));
            acc.AddParameter("Location", "Madrid");

            CommandLineInterpreter cli = new CommandLineInterpreter();
            cli.Execute("ConfigurarPropsProyecto", acc);
        }
    }
}