// ==================================================
// Capítulo 38: Formulario Completo con Controles
// Ejemplo 2: Formulario de exportación con integración EPLAN
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra un formulario avanzado con:
// - Integración con CommandLineInterpreter
// - Uso de PathMap para mostrar datos del proyecto
// - ProgressBar para feedback visual
// - Evento Load para inicialización
// - CheckBox "maestro" que controla otros checkboxes
// - Validación de entrada antes de procesar

using System.Drawing;
using System.Windows.Forms;
using Eplan.EplApi.ApplicationFramework;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class FormularioExportacionCompleto : Form
{
    // ==================================================
    // DECLARACIÓN DE CONTROLES
    // ==================================================

    private Label etiquetaProyecto;
    private Label etiquetaOpciones;
    private CheckBox checkVerificacion;
    private CheckBox checkReportes;
    private CheckBox checkNumerar;
    private CheckBox checkTodos;
    private Button botonEjecutar;
    private Button botonCancelar;
    private ProgressBar barraProgreso;

    // ==================================================
    // CONSTRUCTOR
    // ==================================================

    public FormularioExportacionCompleto()
    {
        InitializeComponent();
    }

    // ==================================================
    // REGIÓN DEL DISEÑADOR
    // ==================================================

    #region Código generado por el diseñador de Windows Forms

    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // ==================================================
        // CREAR INSTANCIAS
        // ==================================================

        this.etiquetaProyecto = new System.Windows.Forms.Label();
        this.etiquetaOpciones = new System.Windows.Forms.Label();
        this.checkVerificacion = new System.Windows.Forms.CheckBox();
        this.checkReportes = new System.Windows.Forms.CheckBox();
        this.checkNumerar = new System.Windows.Forms.CheckBox();
        this.checkTodos = new System.Windows.Forms.CheckBox();
        this.botonEjecutar = new System.Windows.Forms.Button();
        this.botonCancelar = new System.Windows.Forms.Button();
        this.barraProgreso = new System.Windows.Forms.ProgressBar();

        this.SuspendLayout();

        // ==================================================
        // CONFIGURAR LABEL - PROYECTO
        // ==================================================

        this.etiquetaProyecto.AutoSize = true;
        this.etiquetaProyecto.Location = new System.Drawing.Point(10, 10);
        this.etiquetaProyecto.Name = "etiquetaProyecto";
        this.etiquetaProyecto.Size = new System.Drawing.Size(200, 13);
        this.etiquetaProyecto.TabIndex = 0;

        // El texto se cargará dinámicamente en el evento Load
        this.etiquetaProyecto.Text = "Proyecto: (Cargando...)";

        // Fuente en negrita para destacar
        this.etiquetaProyecto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // ==================================================
        // CONFIGURAR LABEL - OPCIONES
        // ==================================================

        this.etiquetaOpciones.AutoSize = true;
        this.etiquetaOpciones.Location = new System.Drawing.Point(10, 35);
        this.etiquetaOpciones.Name = "etiquetaOpciones";
        this.etiquetaOpciones.Size = new System.Drawing.Size(150, 13);
        this.etiquetaOpciones.TabIndex = 1;
        this.etiquetaOpciones.Text = "Selecciona las operaciones:";

        // ==================================================
        // CONFIGURAR CHECKBOX - VERIFICACIÓN
        // ==================================================

        this.checkVerificacion.AutoSize = true;

        // Estado inicial: marcado
        this.checkVerificacion.Checked = true;
        this.checkVerificacion.CheckState = System.Windows.Forms.CheckState.Checked;

        this.checkVerificacion.Location = new System.Drawing.Point(30, 58);
        this.checkVerificacion.Name = "checkVerificacion";
        this.checkVerificacion.Size = new System.Drawing.Size(180, 17);
        this.checkVerificacion.TabIndex = 2;
        this.checkVerificacion.Text = "Ejecutar verificación de proyecto";
        this.checkVerificacion.UseVisualStyleBackColor = true;

        // ==================================================
        // CONFIGURAR CHECKBOX - REPORTES
        // ==================================================

        this.checkReportes.AutoSize = true;
        this.checkReportes.Checked = true;
        this.checkReportes.CheckState = System.Windows.Forms.CheckState.Checked;
        this.checkReportes.Location = new System.Drawing.Point(30, 81);
        this.checkReportes.Name = "checkReportes";
        this.checkReportes.Size = new System.Drawing.Size(120, 17);
        this.checkReportes.TabIndex = 3;
        this.checkReportes.Text = "Generar reportes";
        this.checkReportes.UseVisualStyleBackColor = true;

        // ==================================================
        // CONFIGURAR CHECKBOX - NUMERAR
        // ==================================================

        this.checkNumerar.AutoSize = true;
        this.checkNumerar.Checked = true;
        this.checkNumerar.CheckState = System.Windows.Forms.CheckState.Checked;
        this.checkNumerar.Location = new System.Drawing.Point(30, 104);
        this.checkNumerar.Name = "checkNumerar";
        this.checkNumerar.Size = new System.Drawing.Size(150, 17);
        this.checkNumerar.TabIndex = 4;
        this.checkNumerar.Text = "Numerar componentes";
        this.checkNumerar.UseVisualStyleBackColor = true;

        // ==================================================
        // CONFIGURAR CHECKBOX - TODOS (MAESTRO)
        // ==================================================

        this.checkTodos.AutoSize = true;
        this.checkTodos.Checked = true;
        this.checkTodos.CheckState = System.Windows.Forms.CheckState.Checked;
        this.checkTodos.Location = new System.Drawing.Point(10, 140);
        this.checkTodos.Name = "checkTodos";
        this.checkTodos.Size = new System.Drawing.Size(110, 17);
        this.checkTodos.TabIndex = 5;
        this.checkTodos.Text = "Seleccionar Todo";
        this.checkTodos.UseVisualStyleBackColor = true;

        // IMPORTANTE: Conectar evento CheckedChanged
        // Este checkbox controla el estado de los demás
        this.checkTodos.CheckedChanged += new System.EventHandler(this.CheckTodos_CheckedChanged);

        // Fuente en negrita para destacar que es especial
        this.checkTodos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // ==================================================
        // CONFIGURAR PROGRESSBAR
        // ==================================================

        this.barraProgreso.Location = new System.Drawing.Point(10, 170);

        // Valor máximo = 3 (número de operaciones)
        this.barraProgreso.Maximum = 3;

        this.barraProgreso.Name = "barraProgreso";
        this.barraProgreso.Size = new System.Drawing.Size(280, 15);

        // Incremento al llamar PerformStep()
        this.barraProgreso.Step = 1;

        this.barraProgreso.TabIndex = 6;

        // Valor inicial = 0
        this.barraProgreso.Value = 0;

        // ==================================================
        // CONFIGURAR BOTÓN - EJECUTAR
        // ==================================================

        this.botonEjecutar.Location = new System.Drawing.Point(90, 200);
        this.botonEjecutar.Name = "botonEjecutar";
        this.botonEjecutar.Size = new System.Drawing.Size(90, 25);
        this.botonEjecutar.TabIndex = 7;
        this.botonEjecutar.Text = "Ejecutar";
        this.botonEjecutar.UseVisualStyleBackColor = true;

        // Conectar evento Click
        this.botonEjecutar.Click += new System.EventHandler(this.BotonEjecutar_Click);

        // ==================================================
        // CONFIGURAR BOTÓN - CANCELAR
        // ==================================================

        this.botonCancelar.Location = new System.Drawing.Point(190, 200);
        this.botonCancelar.Name = "botonCancelar";
        this.botonCancelar.Size = new System.Drawing.Size(75, 25);
        this.botonCancelar.TabIndex = 8;
        this.botonCancelar.Text = "Cancelar";
        this.botonCancelar.UseVisualStyleBackColor = true;

        // Conectar evento Click
        this.botonCancelar.Click += new System.EventHandler(this.BotonCancelar_Click);

        // ==================================================
        // CONFIGURAR FORMULARIO
        // ==================================================

        this.ClientSize = new System.Drawing.Size(300, 240);
        this.Name = "FormularioExportacionCompleto";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Operaciones de Proyecto";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // Color de fondo gris claro (profesional)
        this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

        // ==================================================
        // CONECTAR EVENTO LOAD
        // ==================================================
        // El evento Load se dispara cuando el formulario se carga
        // (antes de mostrarse)
        // Es el lugar ideal para cargar datos dinámicos

        this.Load += new System.EventHandler(this.Formulario_Load);

        // ==================================================
        // AGREGAR CONTROLES AL FORMULARIO
        // ==================================================

        this.Controls.Add(this.etiquetaProyecto);
        this.Controls.Add(this.etiquetaOpciones);
        this.Controls.Add(this.checkVerificacion);
        this.Controls.Add(this.checkReportes);
        this.Controls.Add(this.checkNumerar);
        this.Controls.Add(this.checkTodos);
        this.Controls.Add(this.barraProgreso);
        this.Controls.Add(this.botonEjecutar);
        this.Controls.Add(this.botonCancelar);

        // ==================================================
        // FINALIZAR
        // ==================================================

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    // ==================================================
    // EVENTOS
    // ==================================================

    /// <summary>
    /// Evento Load: Se ejecuta al cargar el formulario
    /// Úsalo para inicializar valores dinámicos
    /// </summary>
    private void Formulario_Load(object sender, System.EventArgs e)
    {
        // ==================================================
        // CARGAR INFORMACIÓN DEL PROYECTO ACTUAL
        // ==================================================

        try
        {
            // Obtener nombre del proyecto usando PathMap
            string nombreProyecto = PathMap.SubstitutePath("$(PROJECTNAME)");

            // Actualizar el label con el nombre del proyecto
            if (!string.IsNullOrEmpty(nombreProyecto) && nombreProyecto != "$(PROJECTNAME)")
            {
                etiquetaProyecto.Text = "Proyecto: " + nombreProyecto;
            }
            else
            {
                etiquetaProyecto.Text = "Proyecto: (Ninguno abierto)";
            }
        }
        catch
        {
            etiquetaProyecto.Text = "Proyecto: (Error al obtener nombre)";
        }

        // ==================================================
        // INICIALIZAR OTROS VALORES
        // ==================================================

        // Resetear barra de progreso
        barraProgreso.Value = 0;

        // Log del inicio
        RegistrarMensaje("Formulario de operaciones cargado", MessageLevel.Message);
    }

    /// <summary>
    /// Evento CheckedChanged del checkbox "Seleccionar Todo"
    /// Este checkbox maestro controla el estado de los demás
    /// </summary>
    private void CheckTodos_CheckedChanged(object sender, System.EventArgs e)
    {
        if (checkTodos.Checked)
        {
            // Marcar todos los checkboxes
            checkVerificacion.Checked = true;
            checkReportes.Checked = true;
            checkNumerar.Checked = true;
        }
        else
        {
            // Desmarcar todos los checkboxes
            checkVerificacion.Checked = false;
            checkReportes.Checked = false;
            checkNumerar.Checked = false;
        }
    }

    /// <summary>
    /// Evento Click del botón "Ejecutar"
    /// Aquí va la lógica principal del formulario
    /// </summary>
    private void BotonEjecutar_Click(object sender, System.EventArgs e)
    {
        // ==================================================
        // VALIDACIÓN: Al menos una opción seleccionada
        // ==================================================

        if (!checkVerificacion.Checked && !checkReportes.Checked && !checkNumerar.Checked)
        {
            MessageBox.Show(
                "Debes seleccionar al menos una operación.",
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return; // No continuar
        }

        // ==================================================
        // DESHABILITAR BOTONES DURANTE EL PROCESO
        // ==================================================

        botonEjecutar.Enabled = false;
        botonCancelar.Enabled = false;

        // Resetear barra de progreso
        barraProgreso.Value = 0;

        // ==================================================
        // EJECUTAR OPERACIONES
        // ==================================================

        try
        {
            CommandLineInterpreter cli = new CommandLineInterpreter();

            // Operación 1: Verificación
            if (checkVerificacion.Checked)
            {
                RegistrarMensaje("Ejecutando verificación de proyecto...", MessageLevel.Message);

                // Ejecutar acción de verificación de EPLAN
                cli.Execute("check");

                // Actualizar barra de progreso
                barraProgreso.PerformStep();

                // Refrescar UI (importante en operaciones largas)
                Application.DoEvents();
            }

            // Operación 2: Verificación
            if (checkReportes.Checked)
            {
                RegistrarMensaje("Verificando proyecto...", MessageLevel.Message);

                // Ejecutar acción de verificación de EPLAN
                cli.Execute("check");

                // Actualizar barra de progreso
                barraProgreso.PerformStep();

                Application.DoEvents();
            }

            // Operación 3: Numerar
            if (checkNumerar.Checked)
            {
                RegistrarMensaje("Numerando componentes...", MessageLevel.Message);

                // Ejecutar acción de numeración de EPLAN
                cli.Execute("renumber");

                // Actualizar barra de progreso
                barraProgreso.PerformStep();

                Application.DoEvents();
            }

            // ==================================================
            // CONFIRMAR ÉXITO
            // ==================================================

            RegistrarMensaje("Todas las operaciones completadas exitosamente", MessageLevel.Message);

            MessageBox.Show(
                "Todas las operaciones se completaron exitosamente.",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Cerrar el formulario
            this.Close();
        }
        catch (System.Exception ex)
        {
            // ==================================================
            // MANEJO DE ERRORES
            // ==================================================

            string mensajeError = "Error al ejecutar operaciones:\n\n" + ex.Message;

            RegistrarMensaje(mensajeError, MessageLevel.Error);

            MessageBox.Show(
                mensajeError,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            // Resetear barra de progreso
            barraProgreso.Value = 0;

            // Rehabilitar botones
            botonEjecutar.Enabled = true;
            botonCancelar.Enabled = true;
        }
    }

    /// <summary>
    /// Evento Click del botón "Cancelar"
    /// Cierra el formulario sin ejecutar operaciones
    /// </summary>
    private void BotonCancelar_Click(object sender, System.EventArgs e)
    {
        RegistrarMensaje("Operación cancelada por el usuario", MessageLevel.Message);

        // Cerrar el formulario
        this.Close();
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

    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        // Crear instancia del formulario
        FormularioExportacionCompleto formulario = new FormularioExportacionCompleto();

        // Mostrar como ventana modal
        formulario.ShowDialog();
    }
}
