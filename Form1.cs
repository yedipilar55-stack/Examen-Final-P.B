
using System;
using System.Windows.Forms;
using System.Globalization;

namespace Examen_Final_P.B
{
    public partial class Form1 : Form
    {
        private readonly ErrorProvider errorProvider;
        private DateTime? fechaPrestamoRegistrada;
        private DateTime? fechaLimiteRegistrada;

        public Form1()
        {
            InitializeComponent();

            errorProvider = new ErrorProvider();
            errorProvider.ContainerControl = this;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtEstudiante.Text = "María López";
            txtTitulo.Text = "Lógica";
            txtCodigo.Text = "1001";

            dtpFechaLimite.Format = DateTimePickerFormat.Custom;
            dtpFechaLimite.CustomFormat = "dd/MM/yyyy";
            dtpFechaLimite.Value = new DateTime(2026, 12, 1);

            dtpDevuelto.Format = DateTimePickerFormat.Custom;
            dtpDevuelto.CustomFormat = "dd/MM/yyyy";
            dtpDevuelto.Value = new DateTime(2026, 12, 8);

            nudDias.Minimum = 1;
            nudDias.Value = 3;

            lblFecha.Text = "Fecha préstamo:";
            lblDias.Text = "Días:";

            label2.Text = "Fecha límite: pendiente";
            label4.Text = "Retraso: pendiente    Mora: RD$0.00";
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            bool camposValidos = true;

            camposValidos &= ValidarTexto(
                txtEstudiante,
                "Ingrese el nombre del estudiante.");

            camposValidos &= ValidarTexto(
                txtTitulo,
                "Ingrese el título del libro.");

            camposValidos &= ValidarTexto(
                txtCodigo,
                "Ingrese el código del libro.");

            if (!camposValidos)
            {
                MessageBox.Show(
                    "Complete los campos indicados antes de registrar el préstamo.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Registrar la fecha del préstamo
            fechaPrestamoRegistrada = dtpFechaLimite.Value.Date;

            // Calcular la fecha límite
            fechaLimiteRegistrada = fechaPrestamoRegistrada.Value.AddDays(
                (double)nudDias.Value);

            label2.Text = $"Fecha límite: {fechaLimiteRegistrada.Value:dd/MM/yyyy}";

            label4.Text = "Retraso: pendiente    Mora: RD$0.00";

            MessageBox.Show(
                $"Préstamo registrado para {txtEstudiante.Text.Trim()}.\n" +
                $"Libro: {txtTitulo.Text.Trim()}\n" +
                $"Código: {txtCodigo.Text.Trim()}\n" +
                $"Fecha límite: {fechaLimiteRegistrada.Value:dd/MM/yyyy}",
                "Préstamo registrado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            // Comprobar si existe un préstamo registrado
            if (fechaPrestamoRegistrada == null ||
                fechaLimiteRegistrada == null)
            {
                MessageBox.Show(
                    "Primero debe registrar el préstamo con el botón Prestar.",
                    "Préstamo no registrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DateTime fechaDevolucion = dtpDevuelto.Value.Date;

            // Validar la fecha de devolución
            if (fechaDevolucion < fechaPrestamoRegistrada.Value)
            {
                errorProvider.SetError(
                    dtpDevuelto,
                    "La devolución no puede ser anterior a la fecha del préstamo.");

                MessageBox.Show(
                    "Seleccione una fecha de devolución igual o posterior a la fecha del préstamo.",
                    "Fecha inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            errorProvider.SetError(dtpDevuelto, "");

            // Calcular los días de retraso
            int diasRetraso = Math.Max(
                0,
                (fechaDevolucion - fechaLimiteRegistrada.Value).Days);

            // Calcular la mora: RD$25 por cada día
            decimal mora = diasRetraso * 25m;

            string moraTexto = "RD$" +
                mora.ToString("0.00", CultureInfo.InvariantCulture);

            label4.Text =
                $"Retraso: {diasRetraso} días    Mora: {moraTexto}";

            MessageBox.Show(
                $"Devolución registrada.\n" +
                $"Días de retraso: {diasRetraso}\n" +
                $"Mora: {moraTexto}",
                "Devolución",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir del formulario?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        // Método para validar los campos de texto
        private bool ValidarTexto(TextBox control, string mensaje)
        {
            bool valido = !string.IsNullOrWhiteSpace(control.Text);

            errorProvider.SetError(
                control,
                valido ? "" : mensaje);

            return valido;
        }

        // Eventos del formulario
        private void lblEstudiante_Click(object sender, EventArgs e) { }
        private void lblTitulo_Click(object sender, EventArgs e) { }
        private void lblCodigo_Click(object sender, EventArgs e) { }
        private void lblFecha_Click(object sender, EventArgs e) { }
        private void lblDias_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void txtCodigo_TextChanged(object sender, EventArgs e) { }
        private void dtpFechaLimite_ValueChanged(object sender, EventArgs e) { }
        private void nudDias_ValueChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void dtpDevuelto_ValueChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}
