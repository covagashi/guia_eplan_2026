// ==================================================
// Capítulo 38: Formulario Completo con Controles
// Ejemplo 1: Formulario básico con controles interactivos
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra un formulario simple con:
// - Label para mostrar información
// - CheckBox para opciones booleanas
// - Buttons para acciones
// - Eventos Click y CheckedChanged

using System.Drawing;
using System.Windows.Forms;
using Eplan.EplApi.Base;
using Eplan.EplApi.Scripting;

public class FormularioConControles : Form
{
    // ==================================================
    // DECLARACIÓN DE CONTROLES
    // ==================================================
    // Los controles se declaran como campos privados de la clase

    private Label etiquetaTitulo;
    private CheckBox checkOpcion1;
    private CheckBox checkOpcion2;
    private Button botonMostrar;
    private Button botonCerrar;

    // ==================================================
    // CONSTRUCTOR
    // ==================================================

    public FormularioConControles()
    {
        // Llamar a InitializeComponent para configurar el formulario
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
        // CREAR INSTANCIAS DE CONTROLES
        // ==================================================

        this.etiquetaTitulo = new System.Windows.Forms.Label();
        this.checkOpcion1 = new System.Windows.Forms.CheckBox();
        this.checkOpcion2 = new System.Windows.Forms.CheckBox();
        this.botonMostrar = new System.Windows.Forms.Button();
        this.botonCerrar = new System.Windows.Forms.Button();

        this.SuspendLayout();

        // ==================================================
        // CONFIGURAR LABEL (ETIQUETA)
        // ==================================================

        // Posición del label (X, Y desde esquina superior izquierda)
        this.etiquetaTitulo.Location = new System.Drawing.Point(10, 10);

        // Nombre interno del control
        this.etiquetaTitulo.Name = "etiquetaTitulo";

        // Tamaño del label (se ajustará automáticamente si AutoSize = true)
        this.etiquetaTitulo.Size = new System.Drawing.Size(250, 20);

        // Orden de tabulación
        this.etiquetaTitulo.TabIndex = 0;

        // Texto visible
        this.etiquetaTitulo.Text = "Selecciona las opciones deseadas:";

        // Ajustar tamaño automáticamente al contenido
        this.etiquetaTitulo.AutoSize = true;

        // Fuente en negrita para destacar
        this.etiquetaTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // ==================================================
        // CONFIGURAR CHECKBOX 1
        // ==================================================

        // Ajustar tamaño automáticamente
        this.checkOpcion1.AutoSize = true;

        // Estado inicial: marcado
        this.checkOpcion1.Checked = true;
        this.checkOpcion1.CheckState = System.Windows.Forms.CheckState.Checked;

        // Posición
        this.checkOpcion1.Location = new System.Drawing.Point(10, 40);

        // Nombre interno
        this.checkOpcion1.Name = "checkOpcion1";

        // Tamaño aproximado (se ajustará con AutoSize)
        this.checkOpcion1.Size = new System.Drawing.Size(150, 17);

        // Orden de tabulación
        this.checkOpcion1.TabIndex = 1;

        // Texto junto a la casilla
        this.checkOpcion1.Text = "Opción 1: Exportar PDF";

        // Usar estilo visual de Windows
        this.checkOpcion1.UseVisualStyleBackColor = true;

        // Conectar evento CheckedChanged
        // Este evento se dispara cuando el usuario marca/desmarca el checkbox
        this.checkOpcion1.CheckedChanged += new System.EventHandler(this.CheckOpcion1_CheckedChanged);

        // ==================================================
        // CONFIGURAR CHECKBOX 2
        // ==================================================

        this.checkOpcion2.AutoSize = true;

        // Estado inicial: desmarcado
        this.checkOpcion2.Checked = false;
        this.checkOpcion2.CheckState = System.Windows.Forms.CheckState.Unchecked;

        this.checkOpcion2.Location = new System.Drawing.Point(10, 65);
        this.checkOpcion2.Name = "checkOpcion2";
        this.checkOpcion2.Size = new System.Drawing.Size(150, 17);
        this.checkOpcion2.TabIndex = 2;
        this.checkOpcion2.Text = "Opción 2: Exportar DXF";
        this.checkOpcion2.UseVisualStyleBackColor = true;

        // También conectar el evento
        this.checkOpcion2.CheckedChanged += new System.EventHandler(this.CheckOpcion2_CheckedChanged);

        // ==================================================
        // CONFIGURAR BOTÓN "MOSTRAR"
        // ==================================================

        // Posición del botón
        this.botonMostrar.Location = new System.Drawing.Point(50, 100);

        // Nombre interno
        this.botonMostrar.Name = "botonMostrar";

        // Tamaño estándar de botón (75x23 es el tamaño común)
        this.botonMostrar.Size = new System.Drawing.Size(90, 25);

        // Orden de tabulación
        this.botonMostrar.TabIndex = 3;

        // Texto visible en el botón
        this.botonMostrar.Text = "Mostrar Estado";

        // Usar estilo visual de Windows
        this.botonMostrar.UseVisualStyleBackColor = true;

        // Conectar evento Click
        // Este evento se dispara cuando el usuario hace clic en el botón
        this.botonMostrar.Click += new System.EventHandler(this.BotonMostrar_Click);

        // ==================================================
        // CONFIGURAR BOTÓN "CERRAR"
        // ==================================================

        this.botonCerrar.Location = new System.Drawing.Point(150, 100);
        this.botonCerrar.Name = "botonCerrar";
        this.botonCerrar.Size = new System.Drawing.Size(75, 25);
        this.botonCerrar.TabIndex = 4;
        this.botonCerrar.Text = "Cerrar";
        this.botonCerrar.UseVisualStyleBackColor = true;

        // Conectar evento Click
        this.botonCerrar.Click += new System.EventHandler(this.BotonCerrar_Click);

        // ==================================================
        // CONFIGURAR FORMULARIO
        // ==================================================

        // Tamaño del área cliente
        this.ClientSize = new System.Drawing.Size(280, 150);

        // Nombre interno del formulario
        this.Name = "FormularioConControles";

        // Posición inicial: centrado en la pantalla
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        // Título de la ventana
        this.Text = "Formulario con Controles";

        // Estilo de borde: diálogo fijo (no redimensionable)
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

        // Ocultar botones minimizar y maximizar
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        // ==================================================
        // AGREGAR CONTROLES AL FORMULARIO
        // ==================================================
        // IMPORTANTE: Si no agregas los controles, no serán visibles

        this.Controls.Add(this.etiquetaTitulo);
        this.Controls.Add(this.checkOpcion1);
        this.Controls.Add(this.checkOpcion2);
        this.Controls.Add(this.botonMostrar);
        this.Controls.Add(this.botonCerrar);

        // ==================================================
        // FINALIZAR CONFIGURACIÓN
        // ==================================================

        this.ResumeLayout(false);

        // PerformLayout fuerza el recálculo del diseño
        // Útil cuando usas AutoSize
        this.PerformLayout();
    }

    #endregion

    // ==================================================
    // MANEJADORES DE EVENTOS
    // ==================================================

    /// <summary>
    /// Se ejecuta cuando el usuario marca/desmarca el CheckBox 1
    /// </summary>
    private void CheckOpcion1_CheckedChanged(object sender, System.EventArgs e)
    {
        // Registrar el cambio en el log de EPLAN
        string estado = checkOpcion1.Checked ? "marcada" : "desmarcada";
        RegistrarMensaje("Opción 1 " + estado, MessageLevel.Message);

        // También podrías ejecutar lógica adicional aquí
        // Por ejemplo: habilitar/deshabilitar otros controles
    }

    /// <summary>
    /// Se ejecuta cuando el usuario marca/desmarca el CheckBox 2
    /// </summary>
    private void CheckOpcion2_CheckedChanged(object sender, System.EventArgs e)
    {
        string estado = checkOpcion2.Checked ? "marcada" : "desmarcada";
        RegistrarMensaje("Opción 2 " + estado, MessageLevel.Message);
    }

    /// <summary>
    /// Se ejecuta cuando el usuario hace clic en "Mostrar Estado"
    /// </summary>
    private void BotonMostrar_Click(object sender, System.EventArgs e)
    {
        // Construir mensaje con el estado de los checkboxes
        string mensaje = "Estado de las opciones:\n\n";

        // Verificar estado de Opción 1
        if (checkOpcion1.Checked)
        {
            mensaje = mensaje + "✓ Opción 1: ACTIVADA (Exportar PDF)\n";
        }
        else
        {
            mensaje = mensaje + "✗ Opción 1: Desactivada\n";
        }

        // Verificar estado de Opción 2
        if (checkOpcion2.Checked)
        {
            mensaje = mensaje + "✓ Opción 2: ACTIVADA (Exportar DXF)\n";
        }
        else
        {
            mensaje = mensaje + "✗ Opción 2: Desactivada\n";
        }

        // Contar opciones activas
        int opcionesActivas = 0;
        if (checkOpcion1.Checked) opcionesActivas = opcionesActivas + 1;
        if (checkOpcion2.Checked) opcionesActivas = opcionesActivas + 1;

        mensaje = mensaje + "\nTotal de opciones activas: " + opcionesActivas.ToString();

        // Mostrar mensaje al usuario
        MessageBox.Show(
            mensaje,
            "Estado de Opciones",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }

    /// <summary>
    /// Se ejecuta cuando el usuario hace clic en "Cerrar"
    /// </summary>
    private void BotonCerrar_Click(object sender, System.EventArgs e)
    {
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
        FormularioConControles formulario = new FormularioConControles();

        // Mostrar como ventana modal (bloquea EPLAN hasta que se cierre)
        formulario.ShowDialog();
    }
}
