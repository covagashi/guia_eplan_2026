//
// Proyecto: Validador Robusto de Archivos y Datos EPLAN
// Capítulo: 11 - Manejo de errores
// Fecha: Enero 2026
//


using System;
using System.Collections.Generic;
using System.IO;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;

// ========================================
// LOGGER PROFESIONAL
// ========================================
public enum NivelLog
{
    Debug = 0,
    Info = 1,
    Warning = 2,
    Error = 3
}

public class Logger
{
    private string archivoLog;
    private NivelLog nivelMinimo;

    public Logger(string ruta, NivelLog nivelMinimo = NivelLog.Info)
    {
        this.archivoLog = ruta;
        this.nivelMinimo = nivelMinimo;

        // Crear archivo de log si no existe
        try
        {
            string directorio = Path.GetDirectoryName(ruta);
            if (!Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }
        }
        catch { }
    }

    public void Debug(string mensaje)
    {
        Log(NivelLog.Debug, mensaje);
    }

    public void Info(string mensaje)
    {
        Log(NivelLog.Info, mensaje);
    }

    public void Warning(string mensaje)
    {
        Log(NivelLog.Warning, mensaje);
    }

    public void Error(string mensaje, Exception ex = null)
    {
        string mensajeCompleto = mensaje;
        if (ex != null)
        {
            mensajeCompleto += string.Format("\n  Excepción: {0}\n  Tipo: {1}",
                ex.Message, ex.GetType().Name);
        }

        Log(NivelLog.Error, mensajeCompleto);
    }

    private void Log(NivelLog nivel, string mensaje)
    {
        if (nivel < nivelMinimo)
            return;

        try
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string lineaLog = string.Format("[{0}] [{1}] {2}",
                timestamp, nivel.ToString().ToUpper(), mensaje);

            File.AppendAllText(archivoLog, lineaLog + "\n");
        }
        catch { }
    }
}

// ========================================
// EXCEPCIÓN PERSONALIZADA
// ========================================
public class ComponenteInvalidoException : Exception
{
    public string Designacion { get; set; }
    public string Campo { get; set; }

    public ComponenteInvalidoException(string designacion, string campo, string mensaje)
        : base(mensaje)
    {
        this.Designacion = designacion;
        this.Campo = campo;
    }
}

// ========================================
// CLASE COMPONENTE
// ========================================
public class ComponenteElectrico
{
    public string Designacion { get; set; }
    public string Codigo { get; set; }
    public string Tipo { get; set; }
    public double Corriente { get; set; }
    public double Voltaje { get; set; }

    public ComponenteElectrico(string designacion, string codigo, string tipo,
                              double corriente, double voltaje)
    {
        this.Designacion = designacion;
        this.Codigo = codigo;
        this.Tipo = tipo;
        this.Corriente = corriente;
        this.Voltaje = voltaje;
    }

    public override string ToString()
    {
        return string.Format("{0} | {1} | {2} | {3}A | {4}V",
            Designacion, Codigo, Tipo, Corriente, Voltaje);
    }
}

// ========================================
// VALIDADOR DE COMPONENTES
// ========================================
public class ValidadorComponentes
{
    private Logger log;

    public ValidadorComponentes(Logger logger)
    {
        this.log = logger;
    }

    // Validar designación
    public void ValidarDesignacion(string designacion)
    {
        if (string.IsNullOrWhiteSpace(designacion))
        {
            throw new ComponenteInvalidoException("", "Designacion",
                "La designación no puede estar vacía");
        }

        if (designacion.Length < 2)
        {
            throw new ComponenteInvalidoException(designacion, "Designacion",
                "La designación debe tener al menos 2 caracteres");
        }

        char primerCaracter = designacion[0];
        if (!char.IsLetter(primerCaracter))
        {
            throw new ComponenteInvalidoException(designacion, "Designacion",
                "La designación debe comenzar con letra");
        }
    }

    // Validar código
    public void ValidarCodigo(string designacion, string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ComponenteInvalidoException(designacion, "Codigo",
                "El código no puede estar vacío");
        }

        if (codigo.Length < 5)
        {
            throw new ComponenteInvalidoException(designacion, "Codigo",
                "El código debe tener al menos 5 caracteres");
        }
    }

    // Validar corriente
    public void ValidarCorriente(string designacion, double corriente)
    {
        if (corriente <= 0)
        {
            throw new ComponenteInvalidoException(designacion, "Corriente",
                string.Format("La corriente debe ser mayor que 0 (actual: {0}A)", corriente));
        }

        if (corriente > 10000)
        {
            throw new ComponenteInvalidoException(designacion, "Corriente",
                string.Format("La corriente excede el límite de 10000A (actual: {0}A)", corriente));
        }
    }

    // Validar voltaje
    public void ValidarVoltaje(string designacion, double voltaje)
    {
        double[] voltajesPermitidos = {24, 48, 110, 220, 230, 380, 400, 440, 480, 690};

        bool voltajeValido = false;
        foreach (double v in voltajesPermitidos)
        {
            if (Math.Abs(voltaje - v) < 5)  // Tolerancia de ±5V
            {
                voltajeValido = true;
                break;
            }
        }

        if (!voltajeValido)
        {
            throw new ComponenteInvalidoException(designacion, "Voltaje",
                string.Format("Voltaje no estándar: {0}V", voltaje));
        }
    }

    // Validar componente completo
    public bool ValidarComponente(ComponenteElectrico componente, out string mensajeError)
    {
        mensajeError = "";

        try
        {
            ValidarDesignacion(componente.Designacion);
            ValidarCodigo(componente.Designacion, componente.Codigo);
            ValidarCorriente(componente.Designacion, componente.Corriente);
            ValidarVoltaje(componente.Designacion, componente.Voltaje);

            log.Info(string.Format("Componente válido: {0}", componente.Designacion));
            return true;
        }
        catch (ComponenteInvalidoException ex)
        {
            mensajeError = string.Format("[{0}] Campo '{1}': {2}",
                ex.Designacion, ex.Campo, ex.Message);

            log.Warning(mensajeError);
            return false;
        }
        catch (Exception ex)
        {
            mensajeError = "Error inesperado: " + ex.Message;
            log.Error(mensajeError, ex);
            return false;
        }
    }
}

// ========================================
// VALIDADOR DE ARCHIVOS
// ========================================
public class ValidadorArchivos
{
    private Logger log;

    public ValidadorArchivos(Logger logger)
    {
        this.log = logger;
    }

    // Validar que archivo existe
    public bool ValidarExistencia(string rutaArchivo, out string mensajeError)
    {
        mensajeError = "";

        if (string.IsNullOrWhiteSpace(rutaArchivo))
        {
            mensajeError = "La ruta del archivo no puede estar vacía";
            log.Error(mensajeError);
            return false;
        }

        if (!File.Exists(rutaArchivo))
        {
            mensajeError = string.Format("El archivo no existe:\n{0}", rutaArchivo);
            log.Error(mensajeError);
            return false;
        }

        log.Info(string.Format("Archivo existe: {0}", rutaArchivo));
        return true;
    }

    // Validar extensión
    public bool ValidarExtension(string rutaArchivo, string[] extensionesPermitidas,
                                 out string mensajeError)
    {
        mensajeError = "";

        string extension = Path.GetExtension(rutaArchivo).ToLower();

        bool extensionValida = false;
        foreach (string ext in extensionesPermitidas)
        {
            if (extension == ext.ToLower())
            {
                extensionValida = true;
                break;
            }
        }

        if (!extensionValida)
        {
            mensajeError = string.Format(
                "Extensión inválida: {0}\nExtensiones permitidas: {1}",
                extension, string.Join(", ", extensionesPermitidas));

            log.Error(mensajeError);
            return false;
        }

        log.Info(string.Format("Extensión válida: {0}", extension));
        return true;
    }

    // Validar permisos de lectura
    public bool ValidarPermisosLectura(string rutaArchivo, out string mensajeError)
    {
        mensajeError = "";

        try
        {
            using (FileStream fs = File.Open(rutaArchivo, FileMode.Open, FileAccess.Read))
            {
                // Si llegamos aquí, tenemos permisos
            }

            log.Info("Permisos de lectura: OK");
            return true;
        }
        catch (UnauthorizedAccessException ex)
        {
            mensajeError = "Sin permisos de lectura para el archivo";
            log.Error(mensajeError, ex);
            return false;
        }
        catch (Exception ex)
        {
            mensajeError = "Error al verificar permisos: " + ex.Message;
            log.Error(mensajeError, ex);
            return false;
        }
    }

    // Validar que archivo no está vacío
    public bool ValidarContenido(string rutaArchivo, out string mensajeError)
    {
        mensajeError = "";

        try
        {
            FileInfo info = new FileInfo(rutaArchivo);

            if (info.Length == 0)
            {
                mensajeError = "El archivo está vacío";
                log.Warning(mensajeError);
                return false;
            }

            log.Info(string.Format("Tamaño del archivo: {0} bytes", info.Length));
            return true;
        }
        catch (Exception ex)
        {
            mensajeError = "Error al leer información del archivo: " + ex.Message;
            log.Error(mensajeError, ex);
            return false;
        }
    }
}

// ========================================
// PROCESADOR DE ARCHIVOS
// ========================================
public class ProcesadorArchivos
{
    private Logger log;
    private ValidadorArchivos validadorArchivos;
    private ValidadorComponentes validadorComponentes;

    public ProcesadorArchivos(Logger logger)
    {
        this.log = logger;
        this.validadorArchivos = new ValidadorArchivos(logger);
        this.validadorComponentes = new ValidadorComponentes(logger);
    }

    // Procesar archivo de componentes
    public void ProcesarArchivoComponentes(string rutaArchivo)
    {
        log.Info("========================================");
        log.Info("Iniciando procesamiento de archivo");
        log.Info("Archivo: " + rutaArchivo);

        int lineasProcesadas = 0;
        int lineasValidas = 0;
        int lineasInvalidas = 0;
        List<string> errores = new List<string>();

        try
        {
            // Validar archivo
            string error;

            if (!validadorArchivos.ValidarExistencia(rutaArchivo, out error))
            {
                MessageBox.Show(error, "Error de archivo");
                return;
            }

            string[] extensionesPermitidas = {".txt", ".csv"};
            if (!validadorArchivos.ValidarExtension(rutaArchivo, extensionesPermitidas, out error))
            {
                MessageBox.Show(error, "Error de extensión");
                return;
            }

            if (!validadorArchivos.ValidarPermisosLectura(rutaArchivo, out error))
            {
                MessageBox.Show(error, "Error de permisos");
                return;
            }

            if (!validadorArchivos.ValidarContenido(rutaArchivo, out error))
            {
                MessageBox.Show(error, "Error de contenido");
                return;
            }

            // Leer archivo
            log.Info("Leyendo archivo...");
            string[] lineas = File.ReadAllLines(rutaArchivo);
            log.Info(string.Format("Total de líneas: {0}", lineas.Length));

            // Procesar cada línea
            foreach (string linea in lineas)
            {
                lineasProcesadas++;

                // Saltar líneas vacías
                if (string.IsNullOrWhiteSpace(linea))
                {
                    log.Debug("Línea vacía ignorada");
                    continue;
                }

                // Saltar líneas de comentario
                if (linea.Trim().StartsWith("#") || linea.Trim().StartsWith("//"))
                {
                    log.Debug("Comentario ignorado: " + linea);
                    continue;
                }

                try
                {
                    // Parsear línea (formato: Designacion,Codigo,Tipo,Corriente,Voltaje)
                    string[] partes = linea.Split(',');

                    if (partes.Length != 5)
                    {
                        string errorLinea = string.Format(
                            "Línea {0}: Formato inválido (esperaba 5 campos, encontró {1})",
                            lineasProcesadas, partes.Length);

                        errores.Add(errorLinea);
                        log.Warning(errorLinea);
                        lineasInvalidas++;
                        continue;
                    }

                    // Parsear campos
                    string designacion = partes[0].Trim();
                    string codigo = partes[1].Trim();
                    string tipo = partes[2].Trim();

                    double corriente;
                    if (!double.TryParse(partes[3].Trim(), out corriente))
                    {
                        string errorLinea = string.Format(
                            "Línea {0}: Corriente inválida '{1}'", lineasProcesadas, partes[3]);

                        errores.Add(errorLinea);
                        log.Warning(errorLinea);
                        lineasInvalidas++;
                        continue;
                    }

                    double voltaje;
                    if (!double.TryParse(partes[4].Trim(), out voltaje))
                    {
                        string errorLinea = string.Format(
                            "Línea {0}: Voltaje inválido '{1}'", lineasProcesadas, partes[4]);

                        errores.Add(errorLinea);
                        log.Warning(errorLinea);
                        lineasInvalidas++;
                        continue;
                    }

                    // Crear componente
                    ComponenteElectrico componente = new ComponenteElectrico(
                        designacion, codigo, tipo, corriente, voltaje);

                    // Validar componente
                    string errorValidacion;
                    if (validadorComponentes.ValidarComponente(componente, out errorValidacion))
                    {
                        lineasValidas++;
                        log.Info(string.Format("Línea {0}: OK - {1}",
                            lineasProcesadas, componente));
                    }
                    else
                    {
                        errores.Add(string.Format("Línea {0}: {1}",
                            lineasProcesadas, errorValidacion));
                        lineasInvalidas++;
                    }
                }
                catch (Exception ex)
                {
                    string errorLinea = string.Format(
                        "Línea {0}: Error inesperado - {1}", lineasProcesadas, ex.Message);

                    errores.Add(errorLinea);
                    log.Error(errorLinea, ex);
                    lineasInvalidas++;
                }
            }

            // Generar reporte
            GenerarReporte(rutaArchivo, lineasProcesadas, lineasValidas, lineasInvalidas, errores);
        }
        catch (IOException ex)
        {
            string mensaje = "Error de lectura/escritura: " + ex.Message;
            log.Error(mensaje, ex);
            MessageBox.Show(mensaje, "Error de E/S");
        }
        catch (UnauthorizedAccessException ex)
        {
            string mensaje = "Sin permisos de acceso al archivo";
            log.Error(mensaje, ex);
            MessageBox.Show(mensaje, "Error de permisos");
        }
        catch (Exception ex)
        {
            string mensaje = "Error inesperado: " + ex.Message;
            log.Error(mensaje, ex);
            MessageBox.Show(mensaje, "Error crítico");
        }
        finally
        {
            log.Info("Procesamiento finalizado");
            log.Info("========================================");
        }
    }

    // Generar reporte de validación
    private void GenerarReporte(string archivoOrigen, int totalLineas, int lineasValidas,
                                int lineasInvalidas, List<string> errores)
    {
        string reporte = "REPORTE DE VALIDACIÓN\n";
        reporte += "========================================\n";
        reporte += string.Format("Archivo: {0}\n", Path.GetFileName(archivoOrigen));
        reporte += string.Format("Fecha: {0}\n\n", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        reporte += "RESUMEN:\n";
        reporte += string.Format("  Líneas procesadas: {0}\n", totalLineas);
        reporte += string.Format("  Líneas válidas: {0}\n", lineasValidas);
        reporte += string.Format("  Líneas inválidas: {0}\n\n", lineasInvalidas);

        if (lineasInvalidas > 0)
        {
            reporte += "ERRORES ENCONTRADOS:\n";
            reporte += "----------------------------------------\n";
            foreach (string error in errores)
            {
                reporte += error + "\n";
            }
        }
        else
        {
            reporte += "✓ Todos los componentes son válidos\n";
        }

        reporte += "========================================\n";

        log.Info("Reporte generado");
        MessageBox.Show(reporte, "Reporte de Validación");
    }
}

// ========================================
// SCRIPT PRINCIPAL
// ========================================
public class ValidadorRobusto
{
    [Start]
    public void Ejecutar()
    {
        try
        {
            // Crear logger
            string rutaLog = @"C:\temp\eplan_logs\validacion.log";
            Logger log = new Logger(rutaLog, NivelLog.Info);

            log.Info("==================================================");
            log.Info("VALIDADOR ROBUSTO DE ARCHIVOS Y DATOS");
            log.Info("==================================================");

            // Crear procesador
            ProcesadorArchivos procesador = new ProcesadorArchivos(log);

            // Archivo de prueba
            string archivoComponentes = @"C:\temp\componentes.txt";

            // Procesar
            procesador.ProcesarArchivoComponentes(archivoComponentes);

            // Mostrar ubicación del log
            MessageBox.Show(string.Format("Procesamiento completado.\n\nLog disponible en:\n{0}", rutaLog),
                "Validación completada");
        }
        catch (Exception ex)
        {
            MessageBox.Show(string.Format("Error crítico en la aplicación:\n\n{0}\n\n{1}",
                ex.Message, ex.StackTrace), "Error crítico");
        }
    }
}
