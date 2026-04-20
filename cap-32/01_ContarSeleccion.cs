// ==================================================
// Capítulo 68: SelectionSet
// Ejemplo 1: Contar Páginas Seleccionadas
// ==================================================
// Utiliza la acción 'selectionset' para recuperar información
// sobre lo que el usuario tiene seleccionado actualmente en el navegador.

using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

public class C68_ContarSeleccion
{
    [Start]
    public void Contar()
    {
        CommandLineInterpreter cli = new CommandLineInterpreter();
        ActionCallingContext acc = new ActionCallingContext();

        // Pedimos que 'selectionset' nos llene el contexto con las páginas seleccionadas
        acc.AddParameter("TYPE", "PAGES");
        
        // Ejecutar. Ésto no cambia nada en EPLAN, solo rellena 'acc' con datos de retorno.
        cli.Execute("selectionset", acc);

        // Recuperar el valor de retorno en una variable
        string pagesString = string.Empty;
        acc.GetParameter("PAGES", ref pagesString);

        if (string.IsNullOrEmpty(pagesString))
        {
            MessageBox.Show("No hay páginas seleccionadas.");
            return;
        }

        // El formato es "Pagina1;Pagina2;Pagina3"
        string[] pages = pagesString.Split(';');
        
        MessageBox.Show(
            string.Format("Ha seleccionado {0} páginas.\n\nPrimera: {1}", pages.Length, pages[0]),
            "Inspector de Selección"
        );
    }
}
