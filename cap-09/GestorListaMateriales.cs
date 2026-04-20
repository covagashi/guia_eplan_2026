//
// Proyecto: Gestor Inteligente de Lista de Materiales
// Capítulo: 9
// Fecha: Enero 2026
//

using System;
using System.Collections.Generic;
using System.Linq;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

// ========================================
// CLASE COMPONENTE
// ========================================

public class Componente
{
    public string Designacion { get; set; }
    public string Codigo { get; set; }
    public string Tipo { get; set; }
    public double Corriente { get; set; }
    public double Voltaje { get; set; }
    public string Fabricante { get; set; }

    public Componente(string designacion, string codigo, string tipo,
                     double corriente, double voltaje, string fabricante)
    {
        this.Designacion = designacion;
        this.Codigo = codigo;
        this.Tipo = tipo;
        this.Corriente = corriente;
        this.Voltaje = voltaje;
        this.Fabricante = fabricante;
    }

    public override string ToString()
    {
        return string.Format("{0} | {1} | {2} | {3}A | {4}V | {5}",
            Designacion, Codigo, Tipo, Corriente, Voltaje, Fabricante);
    }

    public string ToStringCompacto()
    {
        return string.Format("{0} - {1} ({2}A)",
            Designacion, Codigo, Corriente);
    }
}

// ========================================
// CLASE GESTOR PRINCIPAL
// ========================================

public class GestorListaMateriales
{
    // ========================================
    // ESTRUCTURAS DE DATOS
    // ========================================

    // Lista principal de componentes
    private List<Componente> componentes;

    // Diccionario para búsqueda rápida por código
    private Dictionary<string, Componente> indiceCodigo;

    // Diccionario para búsqueda rápida por designación
    private Dictionary<string, Componente> indiceDesignacion;

    // Contador de componentes por tipo
    private Dictionary<string, int> contadorPorTipo;

    // ========================================
    // CONSTRUCTOR
    // ========================================

    public GestorListaMateriales()
    {
        componentes = new List<Componente>();
        indiceCodigo = new Dictionary<string, Componente>();
        indiceDesignacion = new Dictionary<string, Componente>();
        contadorPorTipo = new Dictionary<string, int>();
    }

    // ========================================
    // OPERACIONES BÁSICAS
    // ========================================

    public bool AgregarComponente(Componente comp)
    {
        // Validar que no exista duplicado
        if (indiceDesignacion.ContainsKey(comp.Designacion))
        {
            MessageBox.Show(
                string.Format("Error: La designación '{0}' ya existe", comp.Designacion),
                "Componente Duplicado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return false;
        }

        // Agregar a todas las estructuras
        componentes.Add(comp);
        indiceCodigo[comp.Codigo] = comp;
        indiceDesignacion[comp.Designacion] = comp;

        // Actualizar contador por tipo
        if (contadorPorTipo.ContainsKey(comp.Tipo))
        {
            contadorPorTipo[comp.Tipo]++;
        }
        else
        {
            contadorPorTipo[comp.Tipo] = 1;
        }

        return true;
    }

    public bool EliminarComponente(string designacion)
    {
        if (!indiceDesignacion.ContainsKey(designacion))
        {
            MessageBox.Show(
                string.Format("Error: La designación '{0}' no existe", designacion),
                "Componente No Encontrado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return false;
        }

        // Obtener componente
        Componente comp = indiceDesignacion[designacion];

        // Eliminar de todas las estructuras
        componentes.Remove(comp);
        indiceCodigo.Remove(comp.Codigo);
        indiceDesignacion.Remove(comp.Designacion);

        // Actualizar contador
        if (contadorPorTipo.ContainsKey(comp.Tipo))
        {
            contadorPorTipo[comp.Tipo]--;
            if (contadorPorTipo[comp.Tipo] == 0)
            {
                contadorPorTipo.Remove(comp.Tipo);
            }
        }

        return true;
    }

    // ========================================
    // BÚSQUEDAS
    // ========================================

    public Componente BuscarPorDesignacion(string designacion)
    {
        Componente resultado;
        if (indiceDesignacion.TryGetValue(designacion, out resultado))
        {
            return resultado;
        }
        return null;
    }

    public Componente BuscarPorCodigo(string codigo)
    {
        Componente resultado;
        if (indiceCodigo.TryGetValue(codigo, out resultado))
        {
            return resultado;
        }
        return null;
    }

    public List<Componente> BuscarPorTipo(string tipo)
    {
        return componentes.FindAll(c => c.Tipo == tipo);
    }

    public List<Componente> BuscarPorFabricante(string fabricante)
    {
        return componentes.FindAll(c => c.Fabricante.Contains(fabricante));
    }

    // ========================================
    // FILTROS
    // ========================================

    public List<Componente> FiltrarPorCorrienteMinima(double corrienteMin)
    {
        return componentes.FindAll(c => c.Corriente >= corrienteMin);
    }

    public List<Componente> FiltrarPorCorrienteRango(double min, double max)
    {
        return componentes.FindAll(c => c.Corriente >= min && c.Corriente <= max);
    }

    public List<Componente> FiltrarPorVoltaje(double voltaje)
    {
        return componentes.FindAll(c => c.Voltaje == voltaje);
    }

    // ========================================
    // ESTADÍSTICAS
    // ========================================

    public int ObtenerTotalComponentes()
    {
        return componentes.Count;
    }

    public double CalcularCorrienteTotal()
    {
        double total = 0;
        foreach (Componente comp in componentes)
        {
            total += comp.Corriente;
        }
        return total;
    }

    public double CalcularCorrientePromedio()
    {
        if (componentes.Count == 0)
            return 0;

        return CalcularCorrienteTotal() / componentes.Count;
    }

    public Componente ObtenerComponenteMayorCorriente()
    {
        if (componentes.Count == 0)
            return null;

        Componente mayor = componentes[0];
        foreach (Componente comp in componentes)
        {
            if (comp.Corriente > mayor.Corriente)
            {
                mayor = comp;
            }
        }
        return mayor;
    }

    public Dictionary<string, int> ObtenerEstadisticasPorTipo()
    {
        return new Dictionary<string, int>(contadorPorTipo);
    }

    public Dictionary<string, List<Componente>> AgruparPorTipo()
    {
        Dictionary<string, List<Componente>> grupos = new Dictionary<string, List<Componente>>();

        foreach (Componente comp in componentes)
        {
            if (!grupos.ContainsKey(comp.Tipo))
            {
                grupos[comp.Tipo] = new List<Componente>();
            }
            grupos[comp.Tipo].Add(comp);
        }

        return grupos;
    }

    // ========================================
    // REPORTES
    // ========================================

    public string GenerarReporteCompleto()
    {
        string separador = new string('=', 70);
        string reporte = separador + "\n";
        reporte += "LISTA DE MATERIALES - REPORTE COMPLETO\n";
        reporte += separador + "\n\n";

        // Resumen general
        reporte += "RESUMEN GENERAL\n";
        reporte += new string('-', 70) + "\n";
        reporte += string.Format("Total de componentes: {0}\n", ObtenerTotalComponentes());
        reporte += string.Format("Corriente total: {0:F2}A\n", CalcularCorrienteTotal());
        reporte += string.Format("Corriente promedio: {0:F2}A\n\n", CalcularCorrientePromedio());

        // Componente con mayor corriente
        Componente mayor = ObtenerComponenteMayorCorriente();
        if (mayor != null)
        {
            reporte += string.Format("Mayor corriente: {0} ({1:F2}A)\n\n",
                mayor.Designacion, mayor.Corriente);
        }

        // Estadísticas por tipo
        reporte += "ESTADÍSTICAS POR TIPO\n";
        reporte += new string('-', 70) + "\n";
        foreach (var par in contadorPorTipo)
        {
            reporte += string.Format("{0}: {1} unidades\n", par.Key, par.Value);
        }
        reporte += "\n";

        // Listado detallado
        reporte += "LISTADO DETALLADO\n";
        reporte += new string('-', 70) + "\n";
        reporte += string.Format("{0,-8} {1,-20} {2,-12} {3,8} {4,8} {5}\n",
            "Desig.", "Código", "Tipo", "Corriente", "Voltaje", "Fabricante");
        reporte += new string('-', 70) + "\n";

        foreach (Componente comp in componentes)
        {
            reporte += string.Format("{0,-8} {1,-20} {2,-12} {3,7:F1}A {4,7:F0}V {5}\n",
                comp.Designacion,
                comp.Codigo,
                comp.Tipo,
                comp.Corriente,
                comp.Voltaje,
                comp.Fabricante);
        }

        reporte += "\n" + separador;
        return reporte;
    }

    public string GenerarReportePorTipo()
    {
        string separador = new string('=', 70);
        string reporte = separador + "\n";
        reporte += "COMPONENTES AGRUPADOS POR TIPO\n";
        reporte += separador + "\n\n";

        Dictionary<string, List<Componente>> grupos = AgruparPorTipo();

        foreach (var grupo in grupos)
        {
            string tipo = grupo.Key;
            List<Componente> lista = grupo.Value;

            reporte += string.Format("▼ {0} ({1} unidades)\n", tipo, lista.Count);
            reporte += new string('-', 70) + "\n";

            foreach (Componente comp in lista)
            {
                reporte += string.Format("  {0,-10} {1,-25} {2:F1}A\n",
                    comp.Designacion, comp.Codigo, comp.Corriente);
            }
            reporte += "\n";
        }

        reporte += separador;
        return reporte;
    }

    public string GenerarReporteCorrientesPorTipo()
    {
        string separador = new string('=', 70);
        string reporte = separador + "\n";
        reporte += "ANÁLISIS DE CORRIENTES POR TIPO\n";
        reporte += separador + "\n\n";

        Dictionary<string, List<Componente>> grupos = AgruparPorTipo();

        reporte += string.Format("{0,-15} {1,10} {2,12} {3,12} {4,12}\n",
            "Tipo", "Cantidad", "Total", "Promedio", "Máxima");
        reporte += new string('-', 70) + "\n";

        foreach (var grupo in grupos)
        {
            string tipo = grupo.Key;
            List<Componente> lista = grupo.Value;

            double total = 0;
            double maxima = lista[0].Corriente;

            foreach (Componente comp in lista)
            {
                total += comp.Corriente;
                if (comp.Corriente > maxima)
                {
                    maxima = comp.Corriente;
                }
            }

            double promedio = total / lista.Count;

            reporte += string.Format("{0,-15} {1,10} {2,11:F2}A {3,11:F2}A {4,11:F2}A\n",
                tipo, lista.Count, total, promedio, maxima);
        }

        reporte += "\n" + separador;
        return reporte;
    }

    // ========================================
    // FUNCIÓN PRINCIPAL DE PRUEBA
    // ========================================

    [Start]
    public void Ejecutar()
    {
        string separador = new string('=', 70);
        string resultado = separador + "\n";
        resultado += "GESTOR DE LISTA DE MATERIALES - DEMOSTRACIÓN\n";
        resultado += separador + "\n\n";

        // ========================================
        // PASO 1: AGREGAR COMPONENTES
        // ========================================

        resultado += "PASO 1: Agregando componentes...\n";
        resultado += new string('-', 70) + "\n";

        // Crear componentes
        // NOTA PEDAGÓGICA:
        // En un caso real, estos datos vendrían de la base de datos de EPLAN o de una selección del usuario.
        // Aquí los creamos manualmente para simular datos y centrarnos en aprender
        // cómo funcionan las Listas y Diccionarios para organizarlos.
        Componente k1 = new Componente("K1", "3RT2026-1BB40", "Contactor", 25.0, 400.0, "Siemens");
        Componente k2 = new Componente("K2", "3RT2036-1BB40", "Contactor", 40.0, 400.0, "Siemens");
        Componente k3 = new Componente("K3", "LC1D18BD", "Contactor", 18.0, 400.0, "Schneider");

        Componente q1 = new Componente("Q1", "3RV2011-1JA10", "Guardamotor", 5.0, 400.0, "Siemens");
        Componente q2 = new Componente("Q2", "3RV2021-4BA10", "Guardamotor", 25.0, 400.0, "Siemens");

        Componente f1 = new Componente("F1", "3UA50-40-1C", "Relé térmico", 10.0, 400.0, "Siemens");
        Componente f2 = new Componente("F2", "LR2D1316", "Relé térmico", 16.0, 400.0, "Schneider");

        Componente m1 = new Componente("M1", "1LA7090-4AA10", "Motor", 18.5, 400.0, "Siemens");
        Componente m2 = new Componente("M2", "1LA7106-4AA10", "Motor", 32.0, 400.0, "Siemens");

        // Agregar todos
        AgregarComponente(k1);
        AgregarComponente(k2);
        AgregarComponente(k3);
        AgregarComponente(q1);
        AgregarComponente(q2);
        AgregarComponente(f1);
        AgregarComponente(f2);
        AgregarComponente(m1);
        AgregarComponente(m2);

        resultado += string.Format("✓ {0} componentes agregados\n\n", ObtenerTotalComponentes());

        // ========================================
        // PASO 2: BÚSQUEDAS
        // ========================================

        resultado += "PASO 2: Búsquedas...\n";
        resultado += new string('-', 70) + "\n";

        // Buscar por designación
        Componente buscado = BuscarPorDesignacion("K2");
        if (buscado != null)
        {
            resultado += string.Format("Búsqueda por designación 'K2':\n  → {0}\n\n",
                buscado.ToString());
        }

        // Buscar por código
        buscado = BuscarPorCodigo("3RV2011-1JA10");
        if (buscado != null)
        {
            resultado += string.Format("Búsqueda por código '3RV2011-1JA10':\n  → {0}\n\n",
                buscado.ToString());
        }

        // Buscar por tipo
        List<Componente> contactores = BuscarPorTipo("Contactor");
        resultado += string.Format("Búsqueda por tipo 'Contactor': {0} encontrados\n",
            contactores.Count);
        foreach (Componente c in contactores)
        {
            resultado += string.Format("  → {0}\n", c.ToStringCompacto());
        }
        resultado += "\n";

        // ========================================
        // PASO 3: FILTROS
        // ========================================

        resultado += "PASO 3: Filtros...\n";
        resultado += new string('-', 70) + "\n";

        // Filtrar por corriente mínima
        List<Componente> altaCorriente = FiltrarPorCorrienteMinima(20.0);
        resultado += string.Format("Componentes con corriente ≥ 20A: {0}\n",
            altaCorriente.Count);
        foreach (Componente c in altaCorriente)
        {
            resultado += string.Format("  → {0} ({1}A)\n", c.Designacion, c.Corriente);
        }
        resultado += "\n";

        // Filtrar por rango de corriente
        List<Componente> rangoMedio = FiltrarPorCorrienteRango(10.0, 20.0);
        resultado += string.Format("Componentes con corriente entre 10A y 20A: {0}\n",
            rangoMedio.Count);
        foreach (Componente c in rangoMedio)
        {
            resultado += string.Format("  → {0} ({1}A)\n", c.Designacion, c.Corriente);
        }
        resultado += "\n";

        // ========================================
        // PASO 4: ESTADÍSTICAS
        // ========================================

        resultado += "PASO 4: Estadísticas...\n";
        resultado += new string('-', 70) + "\n";

        resultado += string.Format("Total de componentes: {0}\n", ObtenerTotalComponentes());
        resultado += string.Format("Corriente total: {0:F2}A\n", CalcularCorrienteTotal());
        resultado += string.Format("Corriente promedio: {0:F2}A\n", CalcularCorrientePromedio());

        Componente mayor = ObtenerComponenteMayorCorriente();
        if (mayor != null)
        {
            resultado += string.Format("Mayor corriente: {0} ({1:F2}A)\n\n",
                mayor.Designacion, mayor.Corriente);
        }

        // Estadísticas por tipo
        resultado += "Componentes por tipo:\n";
        Dictionary<string, int> stats = ObtenerEstadisticasPorTipo();
        foreach (var par in stats)
        {
            resultado += string.Format("  {0}: {1} unidades\n", par.Key, par.Value);
        }
        resultado += "\n";

        // ========================================
        // PASO 5: ELIMINAR COMPONENTE
        // ========================================

        resultado += "PASO 5: Eliminando componente...\n";
        resultado += new string('-', 70) + "\n";

        bool eliminado = EliminarComponente("F1");
        if (eliminado)
        {
            resultado += string.Format("✓ Componente F1 eliminado\n");
            resultado += string.Format("Total de componentes ahora: {0}\n\n",
                ObtenerTotalComponentes());
        }

        // ========================================
        // FIN DEL RESUMEN
        // ========================================

        resultado += separador + "\n";
        resultado += "Demostración completada\n";
        resultado += separador;

        MessageBox.Show(resultado, "Gestor de Lista de Materiales",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ========================================
        // MOSTRAR REPORTES DETALLADOS
        // ========================================

        // Reporte completo
        string reporteCompleto = GenerarReporteCompleto();
        MessageBox.Show(reporteCompleto, "Reporte Completo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Reporte por tipo
        string reporteTipo = GenerarReportePorTipo();
        MessageBox.Show(reporteTipo, "Reporte por Tipo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Reporte de corrientes por tipo
        string reporteCorrientes = GenerarReporteCorrientesPorTipo();
        MessageBox.Show(reporteCorrientes, "Análisis de Corrientes",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
