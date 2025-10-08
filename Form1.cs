using System.Configuration;
using System.Runtime.InteropServices.Swift;

namespace Atividade_dia_01_de_outubro
{
    public partial class Form1 : Form
    {
        StreamWriter sw = null;
        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\aula.csv");
        }

        private void btnAdicionar2_Click(object sender, EventArgs e)
        {
            sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\aula.csv");
        }

        private void btnSalvar_Click_1(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txbDébito.Text))
            {
                sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\aula.csv");
                sw.WriteLine(txbCédito.Text + ";" + txbNome.Text + ";" + txbData.Text);
                sw.Close();
            }
            else
            {
                double credito = double.Parse(txbCédito.Text);
                double debito = double.Parse(txbDébito.Text);
                double valor = 0 + (credito - debito);
                sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\aula.csv");
                sw.WriteLine(valor + ";" + txbNome.Text + ";" + txbData.Text);
                sw.Close();

            }

        }
    }
}
