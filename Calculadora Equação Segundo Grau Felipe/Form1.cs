using System.Windows.Forms;

namespace Equacaosegundograubhaskara
{
    public partial class Form1 : Form
    {
        TextBox txtativo;
        double a, b, c, delta, raiz, x1, x2;
        private System.Windows.Forms.TextBox txtEntrada;
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            if (txtativo != null)
            {
                Button button = (Button)sender;
                txtativo.Text += button.Text;
            }
        }


        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            textBox4.Enabled = false;
        }

        private void clictxtA(object sender, EventArgs e)
        {
            txtA.Text = "";
            txtativo = txtA;
            txtA.BackColor = Color.White;
            txtB.BackColor = Color.White;
            txtC.BackColor = Color.White;
            txtA.BackColor = Color.Yellow;

        }

        private void clictxtB(object sender, EventArgs e)
        {
            txtB.Text = "";
            txtativo = txtB;
            txtA.BackColor = Color.White;
            txtB.BackColor = Color.White;
            txtC.BackColor = Color.White;
            txtB.BackColor = Color.Yellow;
        }

        private void txtclicC(object sender, EventArgs e)
        {
            txtC.Text = "";
            txtativo = txtC;
            txtC.BackColor = Color.Yellow;
        }

        private void Calc_Click(object sender, EventArgs e)
        {
            a = double.Parse(txtA.Text);
            b = double.Parse(txtB.Text);
            c = double.Parse(txtC.Text);
            delta = b * b - 4 * a * c;
            if (delta < 0)
            {
                MessageBox.Show("Não existe raiz real (Δ < 0)");
                txtA.Text = "";
                txtB.Text = "";
                txtC.Text = "";
                return;
            }
            else
            {
                raiz = Math.Sqrt(delta);
                x1 = (-b + raiz) / (2 * a);
                x2 = (-b - raiz) / (2 * a);
            }
            //Mostra os resultados
            DeltaValor.Text = delta.ToString("F2");
            txtValor1.Text = x1.ToString("F2");
            txtValor2.Text = x2.ToString("F2");

        }

        private void ClickX(object sender, EventArgs e)
        {
            if (txtativo != null)
            {
                txtativo.Text = "";
            }
        }

        private void ClickTraco(object sender, EventArgs e)
        {
            if (txtativo != null)
            {
                if (txtativo.Text.Contains("-"))
                {
                    txtativo.Text = txtativo.Text.Replace("-", "+");
                }
                else
                {
                    txtativo.Text = "-" + txtativo.Text;
                }
            }

        }

        private void historico_Click(object sender, EventArgs e)
        {
            //Delta
            listBox1.Items.Add("Delta = B² -4 x A x C");
            listBox1.Items.Add($"Delta = ({b})² - 4 x {a} x {c}");
            listBox1.Items.Add($"Delta = {delta}");
            listBox1.Items.Add($"-----------------------------------------------------------");
            //X uma linha
            listBox1.Items.Add($"X = (-B +- Raíz de Delta) /(2 x A)");
            listBox1.Items.Add($"X' = ({b} + {raiz}) / (2 x {a}) ");
            listBox1.Items.Add($"X' = ({b + raiz}) / {2 * a} ");
            listBox1.Items.Add($"X' = {x1}");
            //X duas linhas
            listBox1.Items.Add($"-----------------------------------------------------------");
            listBox1.Items.Add($"x'' = ({b} - {raiz}) / (2 x {a}) ");
            listBox1.Items.Add($"({b - raiz}) / {2 * a}");
            listBox1.Items.Add($"X' = {x2}");
        }



        private void ListClick(object sender, EventArgs e)
        {

        }

        private void Limpar_Click(object sender, EventArgs e)
        {
            a = 0; b = 0; c = 0;
            delta = 0;
            x1 = 0;
            x2 = 0;
            raiz = 0;
            txtA.Text = "";
            txtB.Text = "";
            txtC.Text = "";
            listBox1.Items.Clear();
            txtValor2.Text = "";
            txtValor2.Text = "";
            DeltaValor.Text = "";

        }
    }
}
