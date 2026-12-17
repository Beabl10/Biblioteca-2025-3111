using System;
using System.Windows.Forms;

namespace PrestamosBiblioteca
{
    public partial class frmPrestamos : Form
    {
        
        double moraAcumulada = 0;
        bool prestamoActivo = false;
        DateTime fechaLimite;

        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            
            errorProvider1.Clear();
            bool hayError = false;

            
            string estudiante = txtEstudiante.Text.Trim();
            if (estudiante == "")
            {
                errorProvider1.SetError(txtEstudiante, "Ingrese el nombre del estudiante.");
                hayError = true;
            }
            else
            {
                for (int i = 0; i < estudiante.Length; i++)
                {
                    if (!char.IsLetter(estudiante[i]) && estudiante[i] != ' ')
                    {
                        errorProvider1.SetError(txtEstudiante, "El nombre no debe contener números ni símbolos.");
                        hayError = true;
                        break;
                    }
                }
            }

            
            string codigo = txtCodigo.Text.Trim();
            bool codigoValido = true;
            if (codigo.Length != 4)
            {
                codigoValido = false;
            }
            else
            {
                for (int i = 0; i < codigo.Length; i++)
                {
                    if (!char.IsDigit(codigo[i]))
                    {
                        codigoValido = false;
                        break;
                    }
                }
            }

            if (!codigoValido)
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 4 dígitos.");
                hayError = true;
            }

            // Titulo no vacío
            if (txtTitulo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTitulo, "Ingrese el título del libro.");
                hayError = true;
            }

            
            int dias = 0;
            bool esNumero = int.TryParse(txtDias.Text.Trim(), out dias);
            if (!esNumero || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "Ingrese un número entero entre 1 y 15.");
                hayError = true;
            }

            // Si hay algún campo inválido, mostrar mensaje de error
            if (hayError)
            {
                MessageBox.Show("Hay campos inválidos. Revise los errores marcados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);
            lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");
            lblResultado.Text = "Retraso: 0 días  Mora: RD$ 0.00";

            
            prestamoActivo = true;
            txtEstudiante.Enabled = false;
            txtCodigo.Enabled = false;
            txtTitulo.Enabled = false;
            dtpPrestamo.Enabled = false;
            txtDias.Enabled = false;
            btnPrestar.Enabled = false;
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            
            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un préstamo registrado para devolver.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion, "La fecha de devolución no puede ser anterior a la fecha del préstamo.");
                MessageBox.Show("Hay campos inválidos. Revise la fecha de devolución.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            DialogResult respuesta = MessageBox.Show("¿Desea confirmar la devolución del libro?", "Confirmar devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
            {
                return;
            }

            
            int diasRetraso = (dtpDevolucion.Value.Date - fechaLimite.Date).Days;
            if (diasRetraso < 0)
            {
                diasRetraso = 0;
            }

            
            double mora = diasRetraso * 25;

            // Acumular mora
            moraAcumulada = moraAcumulada + mora;

            
            lblResultado.Text = "Retraso: " + diasRetraso + " días  Mora: RD$ " + mora.ToString("N2");
            lblMoraAcumulada.Text = "Mora acumulada: RD$ " + moraAcumulada.ToString("N2");

            
            if (diasRetraso > 0)
            {
                MessageBox.Show("El libro fue entregado con retraso.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            
            MessageBox.Show("Días de retraso: " + diasRetraso + "\nMora a pagar: RD$ " + mora.ToString("N2"), "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);


            
            prestamoActivo = false;
            txtEstudiante.Enabled = true;
            txtCodigo.Enabled = true;
            txtTitulo.Enabled = true;
            dtpPrestamo.Enabled = true;
            txtDias.Enabled = true;
            btnPrestar.Enabled = true;

            txtEstudiante.Text = "";
            txtCodigo.Text = "";
            txtTitulo.Text = "";
            txtDias.Text = "";
            lblFechaLimite.Text = "Fecha límite: -";
            txtEstudiante.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (opcion == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
