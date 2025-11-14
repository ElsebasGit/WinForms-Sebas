using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculadoraIVA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validar Precio
            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), NumberStyles.Any, new CultureInfo("es-ES"), out decimal basePrice) || basePrice < 0)
            {
                MessageBox.Show("Precio inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Validar Cantidad
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1)
            {
                MessageBox.Show("Cantidad inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Obtener Descuento
            decimal discountRate = 0.0m;
            if (chkPartner.Checked) discountRate = 0.30m;
            else if (rbD5.Checked) discountRate = 0.05m;
            else if (rbD10.Checked) discountRate = 0.10m;
            else if (rbD20.Checked) discountRate = 0.20m;
            // Si está rbD0, se queda en 0.0m

            // 4. Obtener IVA (MODIFICADO PARA INCLUIR 0%)
            decimal ivaRate = 0.0m; // Empezamos en 0% (rbIva0)

            if (rbIva4.Checked) ivaRate = 0.04m;
            else if (rbIva10.Checked) ivaRate = 0.10m;
            else if (rbIva21.Checked) ivaRate = 0.21m;
            // Si rbIva0 está marcado, no entra en los if y se queda en 0.0m

            // 5. Cálculos
            decimal subTotal = basePrice * quantity;
            decimal priceNoIva = subTotal - (subTotal * discountRate);
            decimal finalPrice = priceNoIva * (1 + ivaRate);

            // 6. Mostrar
            CultureInfo culture = new CultureInfo("es-ES");
            txtNoIva.Text = priceNoIva.ToString("C", culture);
            txtWithIva.Text = finalPrice.ToString("C", culture);
        }

        private void chkPartner_CheckedChanged(object sender, EventArgs e)
        {
            grpDiscount.Enabled = !chkPartner.Checked;
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            txtNoIva.Clear();
            txtWithIva.Clear();
        }
    }
}