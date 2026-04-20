// ==================================================
// Capítulo 41: Verificar si Carpeta Existe
// Ejemplo 2: Creación de estructura completa de carpetas
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra cómo:
// - Crear estructura de carpetas organizadas
// - Validar rutas antes de crear
// - Reportar resultados detallados
// - Organizar exportaciones por tipo y fecha

using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class CrearEstructuraCarpetas
{
    // Contador de carpetas creadas
    private int carpetasCreadas = 0;
    private int carpetasExistentes = 0;

    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        // Resetear contadores
        carpetasCreadas = 0;
        carpetasExistentes = 0;

        // ==================================================
        // OBTENER RUTA DEL PROYECTO
        // ==================================================

        string rutaProyecto = PathMap.SubstitutePath("$(PROJECTPATH)");

        // Verificar que hay un proyecto abierto
        if (string.IsNullOrEmpty(rutaProyecto) || rutaProyecto == "$(PROJECTPATH)")
        {
            MessageBox.Show(
                "No hay ningún proyecto abierto.\n\n" +
                "Abre un proyecto antes de ejecutar este script.",
                "Proyecto Requerido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        RegistrarMensaje("Proyecto detectado: " + rutaProyecto, MessageLevel.Message);

        // ==================================================
        // CONFIRMAR CON EL USUARIO
        // ==================================================

        DialogResult confirmar = MessageBox.Show(
            "Se creará una estructura de carpetas para organizar exportaciones.\n\n" +
            "Ubicación:\n" + rutaProyecto + "\n\n" +
            "Estructura a crear:\n" +
            "- Exportaciones\\\n" +
            "  - PDF\\\n" +
            "  - DXF\\\n" +
            "  - DWF\\\n" +
            "  - Reportes\\\n" +
            "  - Listas\\\n" +
            "- Backups\\\n" +
            "  - [Fecha actual]\\\n\n" +
            "¿Continuar?",
            "Confirmar Creación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (confirmar != DialogResult.Yes)
        {
            MessageBox.Show("Operación cancelada.", "Cancelado");
            return;
        }

        // ==================================================
        // CREAR ESTRUCTURA
        // ==================================================

        try
        {
            CrearEstructuraCompleta(rutaProyecto);

            // Mostrar resumen
            MostrarResumen();
        }
        catch (Exception ex)
        {
            string mensajeError = "Error al crear estructura de carpetas:\n\n" + ex.Message;

            RegistrarMensaje(mensajeError, MessageLevel.Error);

            MessageBox.Show(
                mensajeError,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // ==================================================
    // MÉTODO PRINCIPAL: CREAR ESTRUCTURA COMPLETA
    // ==================================================

    /// <summary>
    /// Crea la estructura completa de carpetas
    /// </summary>
    private void CrearEstructuraCompleta(string rutaBase)
    {
        // ==================================================
        // 1. CREAR CARPETA "EXPORTACIONES"
        // ==================================================

        string carpetaExportaciones = Path.Combine(rutaBase, "Exportaciones");
        CrearCarpeta(carpetaExportaciones);

        // ==================================================
        // 2. CREAR SUBCARPETAS DE EXPORTACIÓN
        // ==================================================

        string[] tiposExportacion = new string[]
        {
            "PDF",      // Exportaciones en PDF
            "DXF",      // Exportaciones en DXF
            "DWF",      // Exportaciones en DWF
            "Reportes", // Reportes generados
            "Listas"    // Listas de materiales, cables, etc.
        };

        foreach (string tipo in tiposExportacion)
        {
            string rutaTipo = Path.Combine(carpetaExportaciones, tipo);
            CrearCarpeta(rutaTipo);
        }

        // ==================================================
        // 3. CREAR CARPETA "BACKUPS"
        // ==================================================

        string carpetaBackups = Path.Combine(rutaBase, "Backups");
        CrearCarpeta(carpetaBackups);

        // ==================================================
        // 4. CREAR SUBCARPETA CON FECHA ACTUAL
        // ==================================================

        // Formato: 2024-01-15
        string fechaActual = DateTime.Now.ToString("yyyy-MM-dd");
        string carpetaBackupHoy = Path.Combine(carpetaBackups, fechaActual);
        CrearCarpeta(carpetaBackupHoy);

        // ==================================================
        // 5. CREAR CARPETA TEMPORAL (OPCIONAL)
        // ==================================================

        string carpetaTemporal = Path.Combine(rutaBase, "Temp");
        CrearCarpeta(carpetaTemporal);
    }

    // ==================================================
    // MÉTODO AUXILIAR: CREAR CARPETA INDIVIDUAL
    // ==================================================

    /// <summary>
    /// Crea una carpeta individual con validación y logging
    /// </summary>
    private void CrearCarpeta(string ruta)
    {
        try
        {
            // ==================================================
            // VALIDAR RUTA ANTES DE CREAR
            // ==================================================

            if (!EsRutaValida(ruta))
            {
                RegistrarMensaje("Ruta inválida ignorada: " + ruta, MessageLevel.Warning);
                return;
            }

            // ==================================================
            // VERIFICAR Y CREAR
            // ==================================================

            if (Directory.Exists(ruta))
            {
                // La carpeta ya existe
                carpetasExistentes = carpetasExistentes + 1;
                RegistrarMensaje("Carpeta existente: " + ruta, MessageLevel.Message);
            }
            else
            {
                // Crear carpeta
                DirectoryInfo info = Directory.CreateDirectory(ruta);

                carpetasCreadas = carpetasCreadas + 1;
                RegistrarMensaje("Carpeta creada: " + info.FullName, MessageLevel.Message);
            }
        }
        catch (Exception ex)
        {
            // Registrar error pero continuar con las demás carpetas
            string mensajeError = "Error al crear carpeta " + ruta + ": " + ex.Message;
            RegistrarMensaje(mensajeError, MessageLevel.Error);
        }
    }

    // ==================================================
    // VALIDACIÓN DE RUTAS
    // ==================================================

    /// <summary>
    /// Valida que una ruta sea correcta antes de crear la carpeta
    /// </summary>
    private bool EsRutaValida(string ruta)
    {
        // Verificar null o vacío
        if (string.IsNullOrWhiteSpace(ruta))
        {
            return false;
        }

        // Verificar longitud máxima (Windows limita a 260 caracteres)
        if (ruta.Length > 260)
        {
            RegistrarMensaje("Ruta demasiado larga (" + ruta.Length.ToString() + " caracteres): " + ruta, MessageLevel.Warning);
            return false;
        }

        // Verificar caracteres inválidos
        char[] caracteresInvalidos = Path.GetInvalidPathChars();
        if (ruta.IndexOfAny(caracteresInvalidos) >= 0)
        {
            RegistrarMensaje("Ruta contiene caracteres inválidos: " + ruta, MessageLevel.Warning);
            return false;
        }

        return true;
    }

    // ==================================================
    // MOSTRAR RESUMEN
    // ==================================================

    /// <summary>
    /// Muestra un resumen de las operaciones realizadas
    /// </summary>
    private void MostrarResumen()
    {
        int totalCarpetas = carpetasCreadas + carpetasExistentes;

        StringBuilder resumen = new StringBuilder();

        resumen.Append("Estructura de carpetas configurada exitosamente.\n\n");
        resumen.Append("RESUMEN:\n");
        resumen.Append("- Carpetas nuevas creadas: " + carpetasCreadas.ToString() + "\n");
        resumen.Append("- Carpetas que ya existían: " + carpetasExistentes.ToString() + "\n");
        resumen.Append("- Total de carpetas verificadas: " + totalCarpetas.ToString() + "\n\n");

        if (carpetasCreadas > 0)
        {
            resumen.Append("Las carpetas están listas para organizar tus exportaciones.\n\n");
        }

        if (carpetasExistentes > 0)
        {
            resumen.Append("Algunas carpetas ya existían y no se modificaron.");
        }

        RegistrarMensaje("Estructura completada. Nuevas: " + carpetasCreadas.ToString() + ", Existentes: " + carpetasExistentes.ToString(), MessageLevel.Message);

        MessageBox.Show(
            resumen.ToString(),
            "Estructura Creada",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }

    // ==================================================
    // MÉTODO AUXILIAR: LOGGING
    // ==================================================

    /// <summary>
    /// Registra un mensaje en la ventana "Mensajes de sistema" de EPLAN
    /// </summary>
    private void RegistrarMensaje(string texto, MessageLevel nivel)
    {
        try
        {
            BaseException mensaje = new BaseException(texto, nivel);
            mensaje.FixMessage();
        }
        catch
        {
            // Si falla el logging, no interrumpir el flujo
        }
    }
}
