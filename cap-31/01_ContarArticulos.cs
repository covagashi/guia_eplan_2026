// ==================================================
// Capítulo 57: Contar Artículos
// Ejemplo 1: Conteo Básico
// ==================================================
// Muestra cómo conectar con la base de datos de artículos (Parts Management)
// y realizar conteos simples usando LINQ.

using System.Windows.Forms;
using System.Linq;
using Eplan.EplApi.Scripting;
using Eplan.EplApi.MasterData;

public class C57_ContarArticulos
{
    [Start]
    public void Contar()
    {
        // 1. Instanciamos el gestor de partes
        MDPartsManagement pm = new MDPartsManagement();

        // 2. Abrimos la base de datos
        // IMPORTANTE: Usar 'using' para asegurar que la conexión se cierre
        // y se liberen los recursos.
        using (MDPartsDatabase db = pm.OpenDatabase())
        {
            // 3. Consultas LINQ
            
            // Obtenemos los artículos usando el filtro (vacío para todos)
            MDPart[] parts = db.GetParts(new MDPartsDatabaseItemPropertyList());

            // Conteo total de artículos en la BBDD
            int total = parts.Length;
            
            // Conteo filtrado por Grupo de Producto (Ej. Cables)
            int cables = parts
                           .Count(p => p.ProductGroup == MDPartsDatabaseItem.Enums.ProductGroup.ElectricalCableConnection);

            // Mostrar resultados
            MessageBox.Show(
                "Resumen de Master Data:\n\n" +
                "Total de artículos: " + total.ToString() + "\n" +
                "Cables definidos: " + cables.ToString(),
                "Capítulo 57"
            );
        }
    }
}
