using System.Text.RegularExpressions;

namespace CasoPrestamos;

public partial class frmPrestamos : Form
{
    private const decimal MoraPorDia = 25m;
    private decimal moraAcumulada = 0m;   // acumulador de mora cobrada
    private bool prestamoActivo = false;
    private DateTime fechaLimite;

    public frmPrestamos()
    {
        InitializeComponent();
        dtpPrestamo.Value = DateTime.Today;
        dtpDevolucion.Value = DateTime.Today;
    }

    // Validaciones 
    private bool ValidarEstudiante()
    {
        string t = txtEstudiante.Text.Trim();
        bool ok = t.Length > 0 && Regex.IsMatch(t, @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$");
        errorProvider1.SetError(txtEstudiante, ok ? "" : "Obligatorio, sin números ni símbolos");
        return ok;
    }

    private bool ValidarCodigo()
    {
        bool ok = Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$");
        errorProvider1.SetError(txtCodigo, ok ? "" : "Debe tener 4 dígitos");
        return ok;
    }

    private bool ValidarTitulo()
    {
        bool ok = txtTitulo.Text.Trim().Length > 0;
        errorProvider1.SetError(txtTitulo, ok ? "" : "El título no puede estar vacío");
        return ok;
    }

    private bool ValidarDias()
    {
        bool ok = int.TryParse(txtDias.Text.Trim(), out int d) && d >= 1 && d <= 15;
        errorProvider1.SetError(txtDias, ok ? "" : "Debe ser un entero entre 1 y 15");
        return ok;
    }

    private bool ValidarDevolucion()
    {
        bool ok = dtpDevolucion.Value.Date >= dtpPrestamo.Value.Date;
        errorProvider1.SetError(dtpDevolucion, ok ? "" : "No puede ser anterior a la fecha del préstamo");
        return ok;
    }

    private void Bloquear(bool bloquear)
    {
        txtEstudiante.ReadOnly = bloquear;
        txtCodigo.ReadOnly = bloquear;
        txtTitulo.ReadOnly = bloquear;
        txtDias.ReadOnly = bloquear;
        dtpPrestamo.Enabled = !bloquear;
    }

    // Eventos 
    private void btnPrestar_Click(object sender, EventArgs e)
    {
        // se evalúan todos para que salgan todos los íconos de error
        bool ok = ValidarEstudiante();
        ok &= ValidarCodigo();
        ok &= ValidarTitulo();
        ok &= ValidarDias();

        if (!ok)
        {
            MessageBox.Show("Hay campos inválidos. Corrígelos e intenta de nuevo.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        int dias = int.Parse(txtDias.Text.Trim());
        fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);
        lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");
        lblResultado.Text = "";
        Bloquear(true);
        prestamoActivo = true;
    }

    private void btnDevolver_Click(object sender, EventArgs e)
    {
        if (!prestamoActivo)
        {
            MessageBox.Show("No hay un préstamo registrado para devolver.",
                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidarDevolucion())
        {
            MessageBox.Show("Hay campos inválidos: la devolución no puede ser anterior al préstamo.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        int retraso = Math.Max(0, (dtpDevolucion.Value.Date - fechaLimite).Days);
        decimal mora = retraso * MoraPorDia;
        moraAcumulada += mora;

        if (retraso > 0)
        {
            MessageBox.Show("El libro se está entregando con retraso.",
                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        lblResultado.Text = $"Retraso: {retraso} días  Mora: RD${mora:N2}";
        lblMoraTotal.Text = $"Mora acumulada: RD${moraAcumulada:N2}";

        MessageBox.Show($"Días de retraso: {retraso}\nMora a pagar: RD${mora:N2}",
            "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        prestamoActivo = false;
        Bloquear(false);
    }

    private void btnSalir_Click(object sender, EventArgs e)
    {
        var r = MessageBox.Show("¿Confirmas la devolución y deseas salir?",
            "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (r == DialogResult.Yes) Close();
    }
}
