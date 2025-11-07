using Exemplo.Classes;
using System.Security.Cryptography;

namespace Exemplo
{
    public partial class Form1 : Form
    {
        Operacoes op;
        private int x;

        public Form1()
        {
            InitializeComponent();
            op = new Operacoes();

        }

        public void setInputs()
        {
            op.setXFromInput(double.Parse(inputTextX.Text));
            op.setYFromInput(double.Parse(inputTextY.Text));
        }
        public void printResult(double x, double y, string operacao, double result)
        {
            string formatoSaida = x + " " + operacao + " " + y + " = ";
            labelOutput.Visible = true;
            labelOutput.Text = formatoSaida;
            labelResult.Visible = true;
            labelResult.Text = result.ToString();
        }

        private void onSomaClick(object sender, EventArgs e)
        {
            setInputs();
            double result = op.sum();
            printResult(op.getX(), op.getY(), "+", result);
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            setInputs();
            double result = op.subtract();
            printResult(op.getX(), op.getY(), "+", result);
        }

        private void btnMult_Click(object sender, EventArgs e)
        {
            setInputs();
            double result = op.multiply();
            printResult(op.getX(), op.getY(), "+", result);

        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            setInputs();
            double result = op.devide();
            printResult(op.getX(), op.getY(), "+", result);
        }

        private void btnDobro_Click(object sender, EventArgs e)
        {

        }
    }
}
