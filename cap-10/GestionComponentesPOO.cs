//
// Proyecto: Sistema de Gestión de Componentes Eléctricos con POO
// Capítulo: 10
// Fecha: Enero 2026
//

using System;
using System.Collections.Generic;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

// ========================================
// CLASE BASE: ComponenteElectrico
// ========================================
public class ComponenteElectrico
{
    // Propiedades
    public string Designacion { get; set; }
    public string Codigo { get; set; }
    public string Tipo { get; set; }
    public double Corriente { get; set; }
    public double Voltaje { get; set; }
    public string Fabricante { get; set; }

    // Propiedad calculada
    public double Potencia
    {
        get { return Corriente * Voltaje; }
    }

    // Constructores
    public ComponenteElectrico(string designacion, string codigo, string tipo,
                               double corriente, double voltaje, string fabricante)
    {
        this.Designacion = designacion;
        this.Codigo = codigo;
        this.Tipo = tipo;
        this.Corriente = corriente;
        this.Voltaje = voltaje;
        this.Fabricante = fabricante;
    }

    public ComponenteElectrico(string designacion, double corriente)
    {
        this.Designacion = designacion;
        this.Corriente = corriente;
        this.Voltaje = 400.0;
        this.Tipo = "Genérico";
    }

    // Métodos
    public string ObtenerDescripcionCompleta()
    {
        return string.Format("{0} [{1}]\n  Código: {2}\n  Corriente: {3}A\n  Voltaje: {4}V\n  Potencia: {5:F2}W\n  Fabricante: {6}",
            Designacion, Tipo, Codigo ?? "N/A", Corriente, Voltaje, Potencia, Fabricante ?? "N/A");
    }

    public string ObtenerDescripcionCorta()
    {
        return string.Format("{0} - {1} ({2}A, {3}V)",
            Designacion, Tipo, Corriente, Voltaje);
    }

    public bool EsCompatibleConVoltaje(double voltajeRequerido)
    {
        double tolerancia = voltajeRequerido * 0.10;
        return Math.Abs(Voltaje - voltajeRequerido) <= tolerancia;
    }

    public void MostrarInformacion()
    {
        MessageBox.Show(ObtenerDescripcionCompleta(), "Información del Componente");
    }
}

// ========================================
// CLASE ESPECIALIZADA: Contactor
// ========================================
public class Contactor : ComponenteElectrico
{
    public int Polos { get; set; }
    public string CategoriaUso { get; set; }
    private bool estaActivado;
    private int contadorActivaciones;

    public Contactor(string designacion, string codigo, double corrienteAC3,
                     double voltaje, int polos, string fabricante)
        : base(designacion, codigo, "Contactor", corrienteAC3, voltaje, fabricante)
    {
        this.Polos = polos;
        this.CategoriaUso = "AC3";
        this.estaActivado = false;
        this.contadorActivaciones = 0;
    }

    public void Activar()
    {
        if (!estaActivado)
        {
            estaActivado = true;
            contadorActivaciones++;
            MessageBox.Show(string.Format("Contactor {0} ACTIVADO\nActivaciones totales: {1}",
                Designacion, contadorActivaciones));
        }
        else
        {
            MessageBox.Show(Designacion + " ya está activado");
        }
    }

    public void Desactivar()
    {
        if (estaActivado)
        {
            estaActivado = false;
            MessageBox.Show(Designacion + " desactivado");
        }
    }

    public string ObtenerEstado()
    {
        return estaActivado ? "ACTIVADO" : "DESACTIVADO";
    }

    public int ObtenerContadorActivaciones()
    {
        return contadorActivaciones;
    }
}

// ========================================
// CLASE CONTENEDOR: Circuito
// ========================================
public class Circuito
{
    public string Nombre { get; set; }
    public double VoltajeNominal { get; set; }
    private List<ComponenteElectrico> componentes;

    public Circuito(string nombre, double voltajeNominal)
    {
        this.Nombre = nombre;
        this.VoltajeNominal = voltajeNominal;
        this.componentes = new List<ComponenteElectrico>();
    }

    public bool AgregarComponente(ComponenteElectrico componente)
    {
        if (!componente.EsCompatibleConVoltaje(VoltajeNominal))
        {
            MessageBox.Show(string.Format("Error: {0} no es compatible con {1}V\n(Voltaje del componente: {2}V)",
                componente.Designacion, VoltajeNominal, componente.Voltaje),
                "Voltaje incompatible");
            return false;
        }

        componentes.Add(componente);
        MessageBox.Show(string.Format("{0} agregado al circuito {1}",
            componente.Designacion, Nombre));
        return true;
    }

    public void EliminarComponente(string designacion)
    {
        ComponenteElectrico comp = componentes.Find(c => c.Designacion == designacion);

        if (comp != null)
        {
            componentes.Remove(comp);
            MessageBox.Show(designacion + " eliminado del circuito");
        }
        else
        {
            MessageBox.Show(designacion + " no encontrado");
        }
    }

    public ComponenteElectrico BuscarComponente(string designacion)
    {
        return componentes.Find(c => c.Designacion == designacion);
    }

    public double CalcularCorrienteTotal()
    {
        double total = 0;
        foreach (ComponenteElectrico comp in componentes)
        {
            total += comp.Corriente;
        }
        return total;
    }

    public double CalcularPotenciaTotal()
    {
        double total = 0;
        foreach (ComponenteElectrico comp in componentes)
        {
            total += comp.Potencia;
        }
        return total;
    }

    public int ObtenerCantidadComponentes()
    {
        return componentes.Count;
    }

    public void MostrarResumen()
    {
        string reporte = "=======================================\n";
        reporte += string.Format("CIRCUITO: {0}\n", Nombre);
        reporte += string.Format("Voltaje nominal: {0}V\n", VoltajeNominal);
        reporte += "=======================================\n\n";
        reporte += string.Format("Componentes: {0}\n", componentes.Count);
        reporte += string.Format("Corriente total: {0:F2}A\n", CalcularCorrienteTotal());
        reporte += string.Format("Potencia total: {0:F2}W\n\n", CalcularPotenciaTotal());

        reporte += "LISTA DE COMPONENTES:\n";
        reporte += "---------------------------------------\n";

        foreach (ComponenteElectrico comp in componentes)
        {
            reporte += comp.ObtenerDescripcionCorta() + "\n";
        }

        MessageBox.Show(reporte, "Resumen del Circuito");
    }

    public void MostrarDetalleCompleto()
    {
        string reporte = string.Format("CIRCUITO: {0} ({1}V)\n\n", Nombre, VoltajeNominal);

        if (componentes.Count == 0)
        {
            reporte += "No hay componentes en este circuito.";
        }
        else
        {
            foreach (ComponenteElectrico comp in componentes)
            {
                reporte += comp.ObtenerDescripcionCompleta();
                reporte += "\n\n---------------------------------------\n\n";
            }
        }

        MessageBox.Show(reporte, "Detalle Completo del Circuito");
    }
}

// ========================================
// SCRIPT PRINCIPAL DE DEMOSTRACIÓN
// ========================================
public class GestionComponentesPOO
{
    [Start]
    public void Ejecutar()
    {
        try
        {
            // Crear circuito
            Circuito circuitoPrincipal = new Circuito("Circuito Motor Principal", 400.0);

            // Crear componentes
            // NOTA PEDAGÓGICA:
            // Al igual que en el capítulo anterior, instanciamos los objetos manualmente
            // para entender cómo funcionan las Clases y los Constructores.
            // Más adelante conectaremos esto con la API de EPLAN.
            Contactor k1 = new Contactor("K1", "3RT2026-1BB40", 25.0, 400.0, 3, "Siemens");
            Contactor k2 = new Contactor("K2", "3RT2036-1BB40", 40.0, 400.0, 3, "Siemens");

            ComponenteElectrico q1 = new ComponenteElectrico("Q1", "3RV2011-1JA10", "Guardamotor",
                                                             4.5, 400.0, "Siemens");

            ComponenteElectrico m1 = new ComponenteElectrico("M1", 15.0);  // Constructor simple
            m1.Tipo = "Motor";
            m1.Fabricante = "WEG";

            // Agregar componentes al circuito
            circuitoPrincipal.AgregarComponente(k1);
            circuitoPrincipal.AgregarComponente(k2);
            circuitoPrincipal.AgregarComponente(q1);
            circuitoPrincipal.AgregarComponente(m1);

            // Mostrar resumen
            circuitoPrincipal.MostrarResumen();

            // Activar contactores
            k1.Activar();
            k1.Activar();  // Intento de activar de nuevo
            k2.Activar();

            // Buscar y mostrar componente específico
            ComponenteElectrico componenteBuscado = circuitoPrincipal.BuscarComponente("Q1");
            if (componenteBuscado != null)
            {
                componenteBuscado.MostrarInformacion();
            }

            // Mostrar detalle completo
            circuitoPrincipal.MostrarDetalleCompleto();

            // Intentar agregar componente incompatible (220V en circuito 400V)
            ComponenteElectrico x1 = new ComponenteElectrico("X1", "XYZ-123", "Relé",
                                                             2.0, 220.0, "Generic");
            circuitoPrincipal.AgregarComponente(x1);  // Debería fallar

            // Mostrar contadores de activaciones
            MessageBox.Show(string.Format("K1 activado {0} veces\nK2 activado {1} veces",
                k1.ObtenerContadorActivaciones(),
                k2.ObtenerContadorActivaciones()));

        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message, "Error en la ejecución");
        }
    }
}
