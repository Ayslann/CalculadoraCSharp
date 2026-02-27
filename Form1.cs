namespace Calculadora
{
    public partial class Form1 : Form
    {
        public decimal Resultado;

        public decimal Valor;

        private Operacao OperacaoSelecionada { get; set; }

        private enum Operacao
        {
            Adicao,
            Subtracao,
            Multiplicacao,
            Divisao
        }

        public Form1()
        {
            InitializeComponent();
        }


        private void ButZero_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "0";
        }

        private void ButUm_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "1";
        }

        private void ButDois_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "2";
        }

        private void ButTres_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "3";
        }

        private void ButQuatro_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "4";
        }

        private void ButCinco_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "5";
        }

        private void ButSeis_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "6";
        }

        private void ButSete_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "7";
        }

        private void ButOito_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "8";
        }

        private void ButNove_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "9";
        }

        private void ButDivisao_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtResultado.Text, out Valor))
            {
                MessageBox.Show("Digite um número primeiro. (:");
                return;
            }

            OperacaoSelecionada = Operacao.Divisao;
            txtResultado.Text = "";
            LblOperacao.Text = "/";
        }

        private void ButMultiplicacao_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtResultado.Text, out Valor))
            {
                MessageBox.Show("Digite um número primeiro. .- .");
                return;
            }

            OperacaoSelecionada = Operacao.Multiplicacao;
            txtResultado.Text = "";
            LblOperacao.Text = "*";
        }

        private void ButSubtracao_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtResultado.Text, out Valor))
            {
                MessageBox.Show("Digite um número primeiro. ._ .");
                return;
            }

            OperacaoSelecionada = Operacao.Subtracao;
            txtResultado.Text = "";
            LblOperacao.Text = "-";
        }

        private void ButAdicao_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtResultado.Text, out Valor))
            {
                MessageBox.Show("Digite um número primeiro. ;)");
                return;
            }

            OperacaoSelecionada = Operacao.Adicao;
            txtResultado.Text = "";
            LblOperacao.Text = "+";
        }

        private void ButIgual_Click(object sender, EventArgs e)
        {
            decimal numeroAtual;

            if (!decimal.TryParse(txtResultado.Text, out numeroAtual))
            {
                MessageBox.Show("Digite um número válido. :) ");
                return;
            }

            switch (OperacaoSelecionada)
            {
                case Operacao.Adicao:
                    Resultado = Valor + numeroAtual;
                    break;

                case Operacao.Subtracao:
                    Resultado = Valor - numeroAtual;
                    break;

                case Operacao.Multiplicacao:
                    Resultado = Valor * numeroAtual;
                    break;

                case Operacao.Divisao:
                    if (numeroAtual == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero.");
                        return;
                    }
                    Resultado = Valor / numeroAtual;
                    break;
            }

            txtResultado.Text = Resultado.ToString();
            LblOperacao.Text = "=";
        }

        private void ButVirgula_Click(object sender, EventArgs e)
        {
            if (!txtResultado.Text.Contains(","))

                txtResultado.Text += ",";
        }

        private void ButC_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            LblOperacao.Text = "";
        }
    }
}
