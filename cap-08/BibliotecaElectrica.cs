//
// Proyecto: Biblioteca de Funciones para Cálculos Eléctricos
// Capítulo: 8
// Fecha: Enero 2026
//

using System;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

public class BibliotecaElectrica
{
    // ========================================
    // CONSTANTES GLOBALES
    // ========================================

    private const double VOLTAJE_NOMINAL_MONOFASICO = 230.0;  // V
    private const double VOLTAJE_NOMINAL_TRIFASICO = 400.0;   // V
    private const double RESISTIVIDAD_COBRE = 0.018;          // Ω·mm²/m
    private const double RESISTIVIDAD_ALUMINIO = 0.028;       // Ω·mm²/m
    private const double CONVERSION_KW_HP = 1.341;            // 1 kW = 1.341 HP

    // ========================================
    // LEY DE OHM
    // ========================================

    // Calcular resistencia: R = V / I
    double CalcularResistencia(double voltaje, double corriente)
    {
        if (corriente == 0)
        {
            MessageBox.Show("Error: Corriente no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return voltaje / corriente;
    }

    // Calcular voltaje: V = I × R
    double CalcularVoltaje(double corriente, double resistencia)
    {
        return corriente * resistencia;
    }

    // Calcular corriente: I = V / R
    double CalcularCorriente(double voltaje, double resistencia)
    {
        if (resistencia == 0)
        {
            MessageBox.Show("Error: Resistencia no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return voltaje / resistencia;
    }

    // ========================================
    // CÁLCULOS DE POTENCIA
    // ========================================

    // Potencia: P = V × I
    double CalcularPotencia(double voltaje, double corriente)
    {
        return voltaje * corriente;
    }

    // Potencia con factor de potencia: P = V × I × cos φ
    double CalcularPotencia(double voltaje, double corriente, double factorPotencia)
    {
        return voltaje * corriente * factorPotencia;
    }

    // Potencia solo con corriente (asume 230V)
    double CalcularPotencia(double corriente)
    {
        return VOLTAJE_NOMINAL_MONOFASICO * corriente;
    }

    // Potencia trifásica: P = √3 × V × I × cos φ
    double CalcularPotenciaTrifasica(double voltaje, double corriente, double factorPotencia)
    {
        return Math.Sqrt(3) * voltaje * corriente * factorPotencia;
    }

    // Potencia aparente: S = V × I
    double CalcularPotenciaAparente(double voltaje, double corriente)
    {
        return voltaje * corriente;
    }

    // Potencia reactiva: Q = √(S² - P²)
    double CalcularPotenciaReactiva(double potenciaAparente, double potenciaActiva)
    {
        double resultado = Math.Pow(potenciaAparente, 2) - Math.Pow(potenciaActiva, 2);
        if (resultado < 0)
        {
            MessageBox.Show("Error: Potencia activa no puede ser mayor que potencia aparente",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return Math.Sqrt(resultado);
    }

    // ========================================
    // CAÍDA DE TENSIÓN
    // ========================================

    // Caída de tensión en cable de cobre
    double CalcularCaidaTension(double longitud, double corriente, double seccion)
    {
        // ΔV = 2 × L × I × ρ / S
        if (seccion == 0)
        {
            MessageBox.Show("Error: Sección no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return (2 * longitud * corriente * RESISTIVIDAD_COBRE) / seccion;
    }

    // Caída de tensión especificando material
    double CalcularCaidaTension(double longitud, double corriente, double seccion, string material)
    {
        double resistividad;

        if (material.ToLower() == "aluminio")
        {
            resistividad = RESISTIVIDAD_ALUMINIO;
        }
        else
        {
            resistividad = RESISTIVIDAD_COBRE;
        }

        if (seccion == 0)
        {
            MessageBox.Show("Error: Sección no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }

        return (2 * longitud * corriente * resistividad) / seccion;
    }

    // Porcentaje de caída de tensión
    double CalcularPorcentajeCaida(double caidaTension, double voltajeNominal)
    {
        if (voltajeNominal == 0)
        {
            MessageBox.Show("Error: Voltaje nominal no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return (caidaTension / voltajeNominal) * 100.0;
    }

    // Sección mínima para caída máxima
    double CalcularSeccionMinima(double longitud, double corriente, double caidaMaxima)
    {
        // S = (2 × L × I × ρ) / ΔV
        if (caidaMaxima == 0)
        {
            MessageBox.Show("Error: Caída máxima no puede ser cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 0;
        }
        return (2 * longitud * corriente * RESISTIVIDAD_COBRE) / caidaMaxima;
    }

    // ========================================
    // CONVERSIONES
    // ========================================

    // kW a HP
    double ConvertirKWaHP(double potenciaKW)
    {
        return potenciaKW * CONVERSION_KW_HP;
    }

    // HP a kW
    double ConvertirHPaKW(double potenciaHP)
    {
        return potenciaHP / CONVERSION_KW_HP;
    }

    // W a kW
    double ConvertirWaKW(double potenciaW)
    {
        return potenciaW / 1000.0;
    }

    // kW a W
    double ConvertirKWaW(double potenciaKW)
    {
        return potenciaKW * 1000.0;
    }

    // mm² a AWG (aproximado)
    int ConvertirMM2aAWG(double seccionMM2)
    {
        // Tabla simplificada
        if (seccionMM2 >= 10.0) return 8;
        if (seccionMM2 >= 6.0) return 10;
        if (seccionMM2 >= 4.0) return 12;
        if (seccionMM2 >= 2.5) return 14;
        if (seccionMM2 >= 1.5) return 16;
        return 18;
    }

    // AWG a mm² (aproximado)
    double ConvertirAWGaMM2(int awg)
    {
        // Tabla simplificada
        switch (awg)
        {
            case 8: return 10.0;
            case 10: return 6.0;
            case 12: return 4.0;
            case 14: return 2.5;
            case 16: return 1.5;
            case 18: return 1.0;
            default: return 2.5;  // Valor por defecto
        }
    }

    // ========================================
    // VALIDACIONES (VOID)
    // ========================================

    void ValidarVoltaje(double voltaje)
    {
        double minimo = VOLTAJE_NOMINAL_MONOFASICO * 0.90;  // -10%
        double maximo = VOLTAJE_NOMINAL_MONOFASICO * 1.10;  // +10%

        if (voltaje < minimo || voltaje > maximo)
        {
            MessageBox.Show(
                string.Format("ADVERTENCIA: Voltaje {0:F1}V fuera de rango ({1:F1}V - {2:F1}V)",
                    voltaje, minimo, maximo),
                "Voltaje Anormal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        else
        {
            MessageBox.Show(
                string.Format("Voltaje {0:F1}V dentro del rango normal ({1:F1}V - {2:F1}V)",
                    voltaje, minimo, maximo),
                "Voltaje Normal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    void ValidarCaidaTension(double caidaTension, double voltajeNominal)
    {
        double porcentaje = CalcularPorcentajeCaida(caidaTension, voltajeNominal);

        if (porcentaje > 3.0)
        {
            MessageBox.Show(
                string.Format("ADVERTENCIA: Caída de tensión {0:F2}% excede el límite de 3%",
                    porcentaje),
                "Caída Excesiva",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        else
        {
            MessageBox.Show(
                string.Format("Caída de tensión {0:F2}% dentro del límite (≤3%)",
                    porcentaje),
                "Caída Aceptable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    void MostrarResumenCircuito(string nombreCircuito, double voltaje, double corriente, double potencia)
    {
        string mensaje = string.Format(
            "CIRCUITO: {0}\n\n" +
            "Voltaje: {1:F1}V\n" +
            "Corriente: {2:F1}A\n" +
            "Potencia: {3:F2}W ({4:F2}kW)",
            nombreCircuito,
            voltaje,
            corriente,
            potencia,
            ConvertirWaKW(potencia)
        );

        MessageBox.Show(mensaje, "Resumen del Circuito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    void ImprimirTablaCaidas(double seccion)
    {
        string tabla = string.Format("Caídas de tensión para cable {0}mm²\n", seccion);
        tabla += "====================================\n";
        tabla += "Longitud | Corriente | Caída\n";
        tabla += "------------------------------------\n";

        double[] longitudes = {10, 25, 50, 75, 100};
        double corriente = 16.0;

        foreach (double longitud in longitudes)
        {
            double caida = CalcularCaidaTension(longitud, corriente, seccion);
            double porcentaje = CalcularPorcentajeCaida(caida, VOLTAJE_NOMINAL_MONOFASICO);
            tabla += string.Format("{0,8}m | {1,9}A | {2,5:F2}V ({3:F2}%)\n",
                longitud, corriente, caida, porcentaje);
        }

        MessageBox.Show(tabla, "Tabla de Caídas", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ========================================
    // FUNCIONES DE DIMENSIONADO
    // ========================================

    string DeterminarSeccionRecomendada(double corriente)
    {
        // Basado en corrientes nominales típicas para instalación en tubo
        if (corriente <= 13.5) return "1.5 mm²";
        if (corriente <= 17.5) return "2.5 mm²";
        if (corriente <= 23.0) return "4 mm²";
        if (corriente <= 31.5) return "6 mm²";
        if (corriente <= 42.0) return "10 mm²";
        if (corriente <= 57.0) return "16 mm²";
        if (corriente <= 76.0) return "25 mm²";
        if (corriente <= 96.0) return "35 mm²";
        if (corriente <= 119.0) return "50 mm²";
        return "Consultar tablas específicas";
    }

    string DeterminarProteccionRecomendada(double corriente)
    {
        // Corrientes nominales estándar de protecciones
        if (corriente <= 6.0) return "6A";
        if (corriente <= 10.0) return "10A";
        if (corriente <= 16.0) return "16A";
        if (corriente <= 20.0) return "20A";
        if (corriente <= 25.0) return "25A";
        if (corriente <= 32.0) return "32A";
        if (corriente <= 40.0) return "40A";
        if (corriente <= 50.0) return "50A";
        if (corriente <= 63.0) return "63A";
        return "Consultar cálculos específicos";
    }

    // ========================================
    // FUNCIÓN PRINCIPAL DE PRUEBA
    // ========================================

    [Start]
    public void Ejecutar()
    {
        string separador = new string('=', 60);
        string reporte = separador + "\n";
        reporte += "BIBLIOTECA ELÉCTRICA - DEMOSTRACIÓN COMPLETA\n";
        reporte += separador + "\n\n";

        // ========================================
        // PRUEBA 1: LEY DE OHM
        // ========================================

        reporte += "1. LEY DE OHM\n";
        reporte += new string('-', 60) + "\n";

        double voltaje = 230.0;
        double corriente = 16.0;
        double resistencia = CalcularResistencia(voltaje, corriente);

        reporte += string.Format("Datos: V={0}V, I={1}A\n", voltaje, corriente);
        reporte += string.Format("Resultado: R = V/I = {0:F2}Ω\n\n", resistencia);

        // Inverso: calcular voltaje conociendo I y R
        double voltajeCalculado = CalcularVoltaje(corriente, resistencia);
        reporte += string.Format("Verificación: V = I×R = {0:F2}V\n\n", voltajeCalculado);

        // ========================================
        // PRUEBA 2: POTENCIA (SOBRECARGA)
        // ========================================

        reporte += "2. CÁLCULOS DE POTENCIA (FUNCIONES SOBRECARGADAS)\n";
        reporte += new string('-', 60) + "\n";

        double p1 = CalcularPotencia(corriente);
        double p2 = CalcularPotencia(voltaje, corriente);
        double p3 = CalcularPotencia(voltaje, corriente, 0.85);

        reporte += string.Format("CalcularPotencia({0}A) = {1:F2}W\n", corriente, p1);
        reporte += string.Format("  → Asume 230V monofásico\n\n");

        reporte += string.Format("CalcularPotencia({0}V, {1}A) = {2:F2}W\n", voltaje, corriente, p2);
        reporte += string.Format("  → P = V × I\n\n");

        reporte += string.Format("CalcularPotencia({0}V, {1}A, 0.85) = {2:F2}W\n", voltaje, corriente, p3);
        reporte += string.Format("  → P = V × I × cos φ\n\n");

        // ========================================
        // PRUEBA 3: POTENCIA TRIFÁSICA
        // ========================================

        reporte += "3. POTENCIA TRIFÁSICA\n";
        reporte += new string('-', 60) + "\n";

        double voltajeTrifasico = 400.0;
        double corrienteTrifasica = 50.0;
        double fp = 0.85;
        double potenciaTrifasica = CalcularPotenciaTrifasica(voltajeTrifasico, corrienteTrifasica, fp);

        reporte += string.Format("Sistema: V={0}V (L-L), I={1}A, cos φ={2}\n",
            voltajeTrifasico, corrienteTrifasica, fp);
        reporte += string.Format("P = √3 × V × I × cos φ = {0:F2}W\n", potenciaTrifasica);
        reporte += string.Format("P = {0:F2}kW\n\n", ConvertirWaKW(potenciaTrifasica));

        // ========================================
        // PRUEBA 4: CAÍDA DE TENSIÓN
        // ========================================

        reporte += "4. CAÍDA DE TENSIÓN\n";
        reporte += new string('-', 60) + "\n";

        double longitud = 50.0;
        double seccion = 2.5;
        double caida = CalcularCaidaTension(longitud, corriente, seccion);
        double porcentajeCaida = CalcularPorcentajeCaida(caida, voltaje);

        reporte += string.Format("Cable: {0}mm² Cu, longitud {1}m\n", seccion, longitud);
        reporte += string.Format("Corriente: {0}A\n", corriente);
        reporte += string.Format("Caída: {0:F2}V ({1:F2}%)\n", caida, porcentajeCaida);

        if (porcentajeCaida <= 3.0)
        {
            reporte += string.Format("Estado: ✓ Dentro del límite (≤3%)\n\n");
        }
        else
        {
            reporte += string.Format("Estado: ✗ Excede el límite (>3%)\n\n");
        }

        // Sección mínima requerida
        double caidaMaxima = voltaje * 0.03;  // 3% de caída máxima
        double seccionMinima = CalcularSeccionMinima(longitud, corriente, caidaMaxima);
        reporte += string.Format("Sección mínima requerida: {0:F2}mm²\n\n", seccionMinima);

        // ========================================
        // PRUEBA 5: CAÍDA DE TENSIÓN EN ALUMINIO
        // ========================================

        reporte += "5. COMPARACIÓN COBRE vs ALUMINIO\n";
        reporte += new string('-', 60) + "\n";

        double caidaCobre = CalcularCaidaTension(longitud, corriente, seccion, "cobre");
        double caidaAluminio = CalcularCaidaTension(longitud, corriente, seccion, "aluminio");

        reporte += string.Format("Mismas condiciones ({0}mm², {1}m, {2}A):\n", seccion, longitud, corriente);
        reporte += string.Format("Cobre:    {0:F2}V ({1:F2}%)\n",
            caidaCobre, CalcularPorcentajeCaida(caidaCobre, voltaje));
        reporte += string.Format("Aluminio: {0:F2}V ({1:F2}%)\n\n",
            caidaAluminio, CalcularPorcentajeCaida(caidaAluminio, voltaje));

        // ========================================
        // PRUEBA 6: CONVERSIONES
        // ========================================

        reporte += "6. CONVERSIONES DE UNIDADES\n";
        reporte += new string('-', 60) + "\n";

        double potenciaKW = 7.5;
        double potenciaHP = ConvertirKWaHP(potenciaKW);
        reporte += string.Format("Potencia: {0}kW = {1:F2}HP\n", potenciaKW, potenciaHP);

        double potenciaW = 3680.0;
        reporte += string.Format("Potencia: {0}W = {1:F2}kW\n", potenciaW, ConvertirWaKW(potenciaW));

        int awg = ConvertirMM2aAWG(seccion);
        reporte += string.Format("Sección: {0}mm² ≈ AWG {1}\n\n", seccion, awg);

        // ========================================
        // PRUEBA 7: DIMENSIONADO
        // ========================================

        reporte += "7. DIMENSIONADO AUTOMÁTICO\n";
        reporte += new string('-', 60) + "\n";

        double corrienteMotor = 32.0;
        string seccionRecomendada = DeterminarSeccionRecomendada(corrienteMotor);
        string proteccionRecomendada = DeterminarProteccionRecomendada(corrienteMotor);

        reporte += string.Format("Para corriente de {0}A:\n", corrienteMotor);
        reporte += string.Format("Sección recomendada: {0}\n", seccionRecomendada);
        reporte += string.Format("Protección recomendada: {0}\n\n", proteccionRecomendada);

        // ========================================
        // PRUEBA 8: POTENCIAS ACTIVA, REACTIVA, APARENTE
        // ========================================

        reporte += "8. TRIÁNGULO DE POTENCIAS\n";
        reporte += new string('-', 60) + "\n";

        double voltajeAC = 230.0;
        double corrienteAC = 20.0;
        double factorPotencia = 0.8;

        double potenciaAparente = CalcularPotenciaAparente(voltajeAC, corrienteAC);
        double potenciaActiva = CalcularPotencia(voltajeAC, corrienteAC, factorPotencia);
        double potenciaReactiva = CalcularPotenciaReactiva(potenciaAparente, potenciaActiva);

        reporte += string.Format("V={0}V, I={1}A, cos φ={2}\n", voltajeAC, corrienteAC, factorPotencia);
        reporte += string.Format("Potencia aparente (S): {0:F2}VA\n", potenciaAparente);
        reporte += string.Format("Potencia activa (P):   {0:F2}W\n", potenciaActiva);
        reporte += string.Format("Potencia reactiva (Q): {0:F2}VAR\n\n", potenciaReactiva);

        // ========================================
        // FIN DEL REPORTE
        // ========================================

        reporte += separador + "\n";
        reporte += string.Format("Demostración completada\n");
        reporte += string.Format("Total de funciones utilizadas: 18\n");
        reporte += separador;

        MessageBox.Show(reporte, "Biblioteca Eléctrica - Resultados",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ========================================
        // VALIDACIONES ADICIONALES (FUNCIONES VOID)
        // ========================================

        // Estas funciones muestran diálogos independientes
        ValidarVoltaje(voltaje);
        ValidarCaidaTension(caida, voltaje);
        MostrarResumenCircuito("Circuito Principal", voltaje, corriente, p2);
        ImprimirTablaCaidas(2.5);
    }
}
