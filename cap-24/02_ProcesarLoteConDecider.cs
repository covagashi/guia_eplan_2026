// Capítulo 24: Decider - Preguntar al usuario
// Ejemplo pedagógico: Procesar lote con "Yes to All" / "No to All"

using System;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Scripting;

public class ProcesarLoteConDecider
{
    [Start]
    public void Function()
    {
        try
        {
            // Validar que hay proyecto abierto
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");
            if (string.IsNullOrEmpty(nombreProyecto))
            {
                MessageBox.Show(
                    "Error: No hay proyecto abierto",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Simular lista de páginas a procesar
            string[] paginas = {
                "=001-Hoja 1",
                "=002-Hoja 2",
                "=003-Hoja 3",
                "=004-Hoja 4",
                "=005-Hoja 5"
            };

            // Informar al usuario
            new BaseException(
                "Iniciando procesamiento de " + paginas.Length + " páginas",
                MessageLevel.Message
            ).FixMessage();

            // Variables de control
            bool procesarTodas = false;
            bool saltarTodas = false;
            int procesadas = 0;
            int saltadas = 0;

            // Procesar cada página
            foreach (string pagina in paginas)
            {
                // Si el usuario ya eligió "Sí a todo" o "No a todo", no preguntar más
                if (!procesarTodas && !saltarTodas)
                {
                    Decider decider = new Decider();
                    EnumDecisionReturn respuesta = decider.Decide(
                        EnumDecisionType.eYesAllNoAllDecision,
                        "¿Procesar la página: " + pagina + "?",
                        "Procesando lote (" + (procesadas + saltadas + 1) + " de " + paginas.Length + ")",
                        EnumDecisionReturn.eYES,
                        EnumDecisionReturn.eNO
                    );

                    switch (respuesta)
                    {
                        case EnumDecisionReturn.eYES:
                            // Procesar solo esta página
                            ProcesarPagina(pagina);
                            procesadas++;
                            break;

                        case EnumDecisionReturn.eNO:
                            // Saltar solo esta página
                            new BaseException(
                                "Página saltada: " + pagina,
                                MessageLevel.Message
                            ).FixMessage();
                            saltadas++;
                            break;

                        case EnumDecisionReturn.eYES_ALL:
                            // Procesar esta y todas las siguientes sin preguntar
                            procesarTodas = true;
                            ProcesarPagina(pagina);
                            procesadas++;
                            break;

                        case EnumDecisionReturn.eNO_ALL:
                            // Saltar esta y todas las siguientes sin preguntar
                            saltarTodas = true;
                            new BaseException(
                                "Página saltada: " + pagina,
                                MessageLevel.Message
                            ).FixMessage();
                            saltadas++;
                            break;
                    }
                }
                else if (procesarTodas)
                {
                    // Usuario eligió "Sí a todo", procesar sin preguntar
                    ProcesarPagina(pagina);
                    procesadas++;
                }
                else if (saltarTodas)
                {
                    // Usuario eligió "No a todo", saltar sin preguntar
                    new BaseException(
                        "Página saltada: " + pagina,
                        MessageLevel.Message
                    ).FixMessage();
                    saltadas++;
                }
            }

            // Resumen final
            string resumen =
                "Procesamiento completado.\n\n" +
                "Páginas procesadas: " + procesadas + "\n" +
                "Páginas saltadas: " + saltadas + "\n" +
                "Total: " + paginas.Length;

            new BaseException(
                "Procesamiento completado. " +
                "Procesadas: " + procesadas + ", Saltadas: " + saltadas,
                MessageLevel.Message
            ).FixMessage();

            MessageBox.Show(
                resumen,
                "Resumen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            new BaseException(
                "Error durante el procesamiento: " + ex.Message,
                MessageLevel.Error
            ).FixMessage();

            MessageBox.Show(
                "Error durante el procesamiento.\n\n" +
                "Ver 'Mensajes de sistema' (F8) para detalles.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    /// <summary>
    /// Simula el procesamiento de una página
    /// </summary>
    private void ProcesarPagina(string pagina)
    {
        new BaseException(
            "Procesando página: " + pagina,
            MessageLevel.Message
        ).FixMessage();

        // Aquí iría la lógica real de procesamiento
        // Por ejemplo: generar numeración, validar conexiones, etc.

        // Simular trabajo
        System.Threading.Thread.Sleep(300);

        new BaseException(
            "Página procesada correctamente: " + pagina,
            MessageLevel.Message
        ).FixMessage();
    }
}

// Ventaja de Decider con Yes to All / No to All:
// - El usuario puede procesar todo el lote sin confirmar cada elemento
// - O puede revisar elemento por elemento
// - Flexibilidad total según necesidad
