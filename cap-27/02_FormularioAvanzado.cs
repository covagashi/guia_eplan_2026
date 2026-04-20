// ==================================================
// Capítulo 37: Windows Forms Template
// Ejemplo 2: Formulario con propiedades avanzadas
// ==================================================
// 
// Adaptado para propósitos educativos
//
// Este script demuestra un formulario con configuración avanzada:
// - Tamaños mínimo y máximo
// - Color de fondo personalizado
// - Formulario no redimensionable
// - Sin botones minimizar/maximizar
// - Configuraciones de apariencia profesional

using System.Drawing;
using System.Windows.Forms;
using Eplan.EplApi.Scripting;

public class FormularioAvanzado : Form
{
    // ==================================================
    // CONSTRUCTOR
    // ==================================================

    public FormularioAvanzado()
    {
        // Inicializar componentes
        InitializeComponent();

        // ==================================================
        // LÓGICA ADICIONAL POST-INICIALIZACIÓN
        // ==================================================
        // Aquí puedes agregar código que se ejecuta después de crear el formulario
        // pero antes de mostrarlo

        // Por ejemplo: cargar configuración guardada, inicializar valores, etc.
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
        // Suspender layout para evitar parpadeos
        this.SuspendLayout();

        // ==================================================
        // CONFIGURACIÓN DE TAMAÑO
        // ==================================================

        // Tamaño del área cliente
        this.ClientSize = new System.Drawing.Size(500, 400);

        // Tamaño mínimo (no se puede reducir más)
        this.MinimumSize = new System.Drawing.Size(400, 300);

        // Tamaño máximo (no se puede agrandar más)
        this.MaximumSize = new System.Drawing.Size(800, 600);

        // ==================================================
        // CONFIGURACIÓN DE APARIENCIA
        // ==================================================

        // Título visible
        this.Text = "Configuración de Herramienta";

        // Color de fondo (gris claro para apariencia profesional)
        this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

        // Estilo del borde: diálogo fijo (no redimensionable)
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

        // ==================================================
        // CONFIGURACIÓN DE BOTONES DE VENTANA
        // ==================================================

        // Ocultar botón maximizar (no tiene sentido en diálogos fijos)
        this.MaximizeBox = false;

        // Ocultar botón minimizar (comportamiento más limpio)
        this.MinimizeBox = false;

        // Mostrar icono en la barra de título (true por defecto)
        this.ShowIcon = true;

        // ==================================================
        // CONFIGURACIÓN DE POSICIÓN
        // ==================================================

        // Posición inicial centrada en la pantalla
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        // ==================================================
        // CONFIGURACIÓN DE ESCALADO AUTOMÁTICO
        // ==================================================

        // Dimensiones base para auto-escalado (96 DPI estándar)
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);

        // Modo de auto-escalado basado en fuente
        // Adapta el formulario a diferentes configuraciones de DPI
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

        // ==================================================
        // CONFIGURACIÓN ADICIONAL
        // ==================================================

        // Nombre interno del formulario
        this.Name = "FormularioAvanzado";

        // Fuente por defecto para el formulario y sus controles
        this.Font = new System.Drawing.Font("Segoe UI", 9F);

        // Padding interno (espacio entre el borde y los controles)
        this.Padding = new System.Windows.Forms.Padding(10);

        // ==================================================
        // FINALIZAR CONFIGURACIÓN
        // ==================================================

        // Reanudar layout y redibujar
        this.ResumeLayout(false);
    }

    #endregion

    // ==================================================
    // MÉTODO DE ENTRADA
    // ==================================================

    [Start]
    public void Function()
    {
        // Crear instancia del formulario
        FormularioAvanzado formulario = new FormularioAvanzado();

        // Mostrar como ventana modal
        // DialogResult permite capturar el resultado si usas botones OK/Cancel
        DialogResult resultado = formulario.ShowDialog();

        // Aquí puedes reaccionar al resultado
        // Por ejemplo:
        // if (resultado == DialogResult.OK)
        // {
        //     // Usuario hizo clic en OK
        // }
        // else if (resultado == DialogResult.Cancel)
        // {
        //     // Usuario hizo clic en Cancel o cerró la ventana
        // }
    }
}
