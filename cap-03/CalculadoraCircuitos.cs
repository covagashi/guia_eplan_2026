//
// Proyecto: Calculadora de Circuitos Básicos
// Capítulo: 3
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class CalculadoraCircuitos
{
    [Start]
    public void Ejecutar()
    {
        // ========================================
        // DATOS DEL CIRCUITO
        // ========================================

        double voltaje = 230.0;              // Voltios
        double corriente = 16.0;             // Amperios
        double factorPotencia = 0.85;        // cos φ
        string nombreCircuito = "Circuito de Iluminación Planta 2";
        bool esTrifasico = false;

        // ========================================
        // CÁLCULOS
        // ========================================

        // Resistencia usando Ley de Ohm: R = V / I
        double resistencia = voltaje / corriente;

        // Potencia aparente: S = V * I
        double potenciaAparente = voltaje * corriente;

        // Potencia activa: P = V * I * cos φ
        double potenciaActiva = voltaje * corriente * factorPotencia;

        // ========================================
        // CONSTRUCCIÓN DEL MENSAJE
        // ========================================

        string mensaje = string.Format(
            "=== CALCULADORA DE CIRCUITOS ===\n\n" +
            "Circuito: {0}\n" +
            "Tipo: {1}\n\n" +
            "DATOS DE ENTRADA:\n" +
            "Voltaje: {2:F1} V\n" +
            "Corriente: {3:F1} A\n" +
            "Factor de potencia: {4:F2}\n\n" +
            "RESULTADOS CALCULADOS:\n" +
            "Resistencia: {5:F2} Ω\n" +
            "Potencia aparente: {6:F2} VA\n" +
            "Potencia activa: {7:F2} W",
            nombreCircuito,
            esTrifasico ? "Trifásico" : "Monofásico",
            voltaje,
            corriente,
            factorPotencia,
            resistencia,
            potenciaAparente,
            potenciaActiva
        );

        // ========================================
        // MOSTRAR RESULTADOS
        // ========================================

        MessageBox.Show(
            mensaje,
            "Calculadora de Circuitos Eléctricos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }
}
