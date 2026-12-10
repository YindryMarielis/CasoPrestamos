using System.Drawing.Drawing2D;

namespace CasoPrestamos;

partial class frmPrestamos
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtEstudiante, txtCodigo, txtTitulo, txtDias;
    private DateTimePicker dtpPrestamo, dtpDevolucion;
    private Label lblFechaLimite, lblResultado, lblMoraTotal;
    private Button btnPrestar, btnDevolver, btnSalir;
    private ErrorProvider errorProvider1;

    private static readonly Color Acento = Color.FromArgb(22, 90, 130);
    private static readonly Color Fondo = Color.FromArgb(243, 245, 248);
    private static readonly Color Barra = Color.FromArgb(222, 229, 237);

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

 
    private static readonly Padding MargenCampo = new Padding(0, 6, 24, 6);

    private Label Etiqueta(string texto) => new Label
    {
        Text = texto,
        AutoSize = true,
        Anchor = AnchorStyles.Left,
        Margin = new Padding(0, 8, 8, 8)
    };

    private TextBox Caja(string nombre) => new TextBox
    {
        Name = nombre,
        Dock = DockStyle.Fill,
        Margin = MargenCampo,
        BorderStyle = BorderStyle.FixedSingle
    };

    private DateTimePicker Fecha(string nombre) => new DateTimePicker
    {
        Name = nombre,
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Dock = DockStyle.Fill,
        Margin = MargenCampo
    };

    private TableLayoutPanel Tabla()
    {
        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
            Padding = new Padding(12, 6, 6, 6)
        };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        return t;
    }

    private Button Boton(string nombre, string texto, int x, bool principal)
    {
        var b = new Button
        {
            Name = nombre,
            Text = texto,
            Size = new Size(125, 38),
            Location = new Point(x, 18),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            BackColor = principal ? Acento : Color.White,
            ForeColor = principal ? Color.White : Color.FromArgb(40, 50, 60)
        };
        b.FlatAppearance.BorderColor = principal ? Acento : Color.FromArgb(175, 187, 200);
        b.FlatAppearance.BorderSize = 1;
        return b;
    }

    private void PintarEncabezado(object sender, PaintEventArgs e)
    {
        var p = (Panel)sender;
        if (p.Width <= 0 || p.Height <= 0) return;

        using (var br = new LinearGradientBrush(p.ClientRectangle,
            Color.FromArgb(16, 48, 92), Color.FromArgb(30, 118, 142), 0F))
            e.Graphics.FillRectangle(br, p.ClientRectangle);

        int h = p.Height;
        using (var f1 = new Font("Segoe UI", 18F, FontStyle.Bold))
            TextRenderer.DrawText(e.Graphics, "BIBLIOTECA", f1,
                new Rectangle(0, (int)(h * 0.08), p.Width, (int)(h * 0.52)), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        using (var f2 = new Font("Segoe UI", 9.5F))
            TextRenderer.DrawText(e.Graphics, "Registro de préstamos y cobro de mora", f2,
                new Rectangle(0, (int)(h * 0.58), p.Width, (int)(h * 0.34)), Color.FromArgb(225, 238, 245),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        errorProvider1 = new ErrorProvider(components);

        SuspendLayout();
       
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Fondo;
        ClientSize = new Size(820, 540);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Name = "frmPrestamos";
        Text = "Biblioteca - Préstamos (frmPrestamos)";

        txtEstudiante = Caja("txtEstudiante");
        txtCodigo = Caja("txtCodigo");
        txtTitulo = Caja("txtTitulo");
        dtpPrestamo = Fecha("dtpPrestamo");
        dtpDevolucion = Fecha("dtpDevolucion");

        txtDias = Caja("txtDias");
        txtDias.MaximumSize = new Size(90, 30);
        txtDias.Margin = new Padding(0, 22, 24, 6);




        lblFechaLimite = new Label
        {
            Name = "lblFechaLimite",
            Text = "Fecha límite: --/--/----",
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Acento,
            Margin = new Padding(0, 4, 0, 8)
        };
        lblResultado = new Label
        {
            Name = "lblResultado",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = Color.FromArgb(30, 118, 142),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Margin = new Padding(4, 8, 0, 8)
        };
        lblMoraTotal = new Label
        {
            Name = "lblMoraTotal",
            Text = "Mora acumulada: RD$0.00",
            AutoSize = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Margin = new Padding(0, 8, 0, 0)
        };

        //  datos del préstamo 
        var t1 = Tabla();
        t1.Controls.Add(Etiqueta("Estudiante:"), 0, 0);
        t1.Controls.Add(txtEstudiante, 1, 0);
        t1.Controls.Add(Etiqueta("Código:"), 2, 0);
        t1.Controls.Add(txtCodigo, 3, 0);
        t1.Controls.Add(Etiqueta("Título:"), 0, 1);
        t1.Controls.Add(txtTitulo, 1, 1);
        t1.Controls.Add(Etiqueta("Fecha:"), 2, 1);
        t1.Controls.Add(dtpPrestamo, 3, 1);
        t1.Controls.Add(Etiqueta("Días:"), 0, 2);
        t1.Controls.Add(txtDias, 1, 2);

        var gb1 = new GroupBox
        {
            Text = "Datos del préstamo",
            Dock = DockStyle.Top,
            Height = 195,
            ForeColor = Acento
        };
        t1.ForeColor = SystemColors.ControlText;
        gb1.Controls.Add(t1);

        //  devolución 
        var t2 = Tabla();
        t2.Controls.Add(lblFechaLimite, 0, 0);
        t2.SetColumnSpan(lblFechaLimite, 4);
        t2.Controls.Add(Etiqueta("Devuelto el:"), 0, 1);
        t2.Controls.Add(dtpDevolucion, 1, 1);
        t2.Controls.Add(lblResultado, 2, 1);
        t2.SetColumnSpan(lblResultado, 2);
        t2.Controls.Add(lblMoraTotal, 0, 2);
        t2.SetColumnSpan(lblMoraTotal, 4);

        var gb2 = new GroupBox
        {
            Text = "Devolución",
            Dock = DockStyle.Top,
            Height = 165,
            ForeColor = Acento
        };
        t2.ForeColor = SystemColors.ControlText;
        gb2.Controls.Add(t2);

      
        var cuerpo = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Fondo,
            Padding = new Padding(20, 14, 20, 10)
        };
        
        cuerpo.Controls.Add(gb2);
        cuerpo.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 12 }); // Separador
        cuerpo.Controls.Add(gb1);

        // Encabezado
        var encabezado = new Panel { Dock = DockStyle.Top, Height = 78 };
        encabezado.Paint += PintarEncabezado;

        var pie = new Panel { Dock = DockStyle.Bottom, Height = 74, BackColor = Barra };
        btnPrestar = Boton("btnPrestar", "Prestar", 20, true);
        btnDevolver = Boton("btnDevolver", "Devolver", 158, false);
        btnSalir = Boton("btnSalir", "Salir", pie.Width - 145, false);
        btnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        btnPrestar.Click += btnPrestar_Click;
        btnDevolver.Click += btnDevolver_Click;
        btnSalir.Click += btnSalir_Click;
        pie.Controls.AddRange(new Control[] { btnPrestar, btnDevolver, btnSalir });

        Controls.Add(cuerpo);
        Controls.Add(encabezado);
        Controls.Add(pie);
        ResumeLayout(false);
    }
}
