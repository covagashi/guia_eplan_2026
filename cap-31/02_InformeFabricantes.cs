// ==================================================
// Capítulo 57: Contar Artículos
// Ejemplo 2: Informe por Fabricante (Avanzado)
// ==================================================
// Genera un pequeño informe de los 5 fabricantes con más artículos
// en nuestra base de datos.
// Muestra el poder de LINQ (GroupBy, OrderBy) aplicado a EPLAN.

using System.Windows.Forms;
using System.Linq;
using System.Text;
using Eplan.EplApi.Scripting;
using Eplan.EplApi.MasterData;

public class C57_InformeFabricantes
{
    [Start]
    public void GenerarInforme()
    {
        MDPartsManagement pm = new MDPartsManagement();
        StringBuilder informe = new StringBuilder();
        
        informe.AppendLine("TOP 5 FABRICANTES EN MASTER DATA");
        informe.AppendLine("================================");

        try 
        {
            using (MDPartsDatabase db = pm.OpenDatabase())
            {
                MDPart[] parts = db.GetParts(new MDPartsDatabaseItemPropertyList());

                // Agrupar por fabricante, contar, ordenar y tomar los 5 primeros
                var topFabricantes = parts
                    .GroupBy(p => p.Properties.ARTICLE_MANUFACTURER.ToString()) // Agrupamos por la propiedad Manufacturer
                    .Select(g => new { Nombre = g.Key, Cantidad = g.Count() })
                    .OrderByDescending(x => x.Cantidad)
                    .Take(5);

                int rank = 1;
                foreach(var item in topFabricantes)
                {
                    // Si el fabricante está vacío, mostrar como "(Sin especificar)"
                    string nombre = string.IsNullOrEmpty(item.Nombre) ? "(Sin especificar)" : item.Nombre;
                    
                    informe.AppendLine(rank.ToString() + ". " + nombre + ": " + item.Cantidad.ToString() + " artículos");
                    rank++;
                }

                // Añadir total global al final
                informe.AppendLine("--------------------------------");
                informe.AppendLine("Total analizado: " + parts.Length.ToString() + " artículos");
            }

            MessageBox.Show(informe.ToString(), "Capítulo 57 - Avanzado");
        }
        catch (System.Exception ex)
        {
            MessageBox.Show("Error al leer la base de datos de artículos:\n" + ex.Message);
        }
    }
}
