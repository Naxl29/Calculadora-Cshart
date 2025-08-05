namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Por favor, ingrese ambos números.");
                return;
            }

            try
            {
                int numero1 = Convert.ToInt32(textBox1.Text);
                int numero2 = Convert.ToInt32(textBox2.Text);

                int operacion = comboBox1.SelectedIndex;

                int resultado = 0;

                switch (operacion)
                {
                    case 0:
                        resultado = numero1 + numero2;
                        break;
                    case 1:
                        resultado = numero1 - numero2;
                        break;
                    case 2:
                        resultado = numero1 * numero2;
                        break;
                    case 3:
                        if (numero2 != 0)
                        {
                            resultado = numero1 / numero2;
                        }
                        else
                        {
                            MessageBox.Show("No se puede dividir entre 0");
                            return;
                        }
                        break;
                    default:
                        MessageBox.Show("Seleccione una operación válida");
                        return;

                }
                MessageBox.Show(resultado.ToString());
            }
            catch (Exception)
            {
                MessageBox.Show("Ingrese números válidos");
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
