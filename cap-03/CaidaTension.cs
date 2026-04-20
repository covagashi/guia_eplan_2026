//
// Proyecto: Calculadora de Caída de Tensión
// Capítulo: 3 - Desafío 1
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class CaidaTension
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // DATOS DEL CABLE
        // ========================================

        double longitudMetros = 50.0;
        double corrienteAmperios = 16.0;
        double seccionMM2 = 2.5;
        double resistividadCobre = 0.018;  // Ω·mm²/m

        // ========================================
        // CÁLCULO DE CAÍDA DE TENSIÓN
        // Fórmula: ΔV = 2 × L × I × ρ / S
        // ========================================

        double caidaTension = 2 * longitudMetros * corrienteAmperios * resistividadCobre / seccionMM2;

        // Calcular también el porcentaje respecto a 230V
        double voltajeNominal = 230.0;
        double porcentajeCaida = (caidaTension / voltajeNominal) * 100;

        // ========================================
        // CONSTRUCCIÓN DEL MENSAJE
        // ========================================

        string mensaje = string.Format(
            "=== CÁLCULO DE CAÍDA DE TENSIÓN ===\n\n" +
            "DATOS DEL CABLE:\n" +
            "Longitud: {0} m\n" +
            "Corriente: {1} A\n" +
            "Sección: {2} mm²\n" +
            "Resistividad (Cu): {3} Ω·mm²/m\n\n" +
            "RESULTADOS:\n" +
            "Caída de tensión: {4:F2} V\n" +
            "Porcentaje: {5:F2}%\n\n" +
            "Nota: El límite recomendado es 3% ({6:F2} V)",
            longitudMetros,
            corrienteAmperios,
            seccionMM2,
            resistividadCobre,
            caidaTension,
            porcentajeCaida,
            voltajeNominal * 0.03
        );

        // ========================================
        // MOSTRAR RESULTADOS
        // ========================================

        MessageBox.Show(
            mensaje,
            "Caída de Tensión",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }
}
