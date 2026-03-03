using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class principal : Form

    {
        float numero1, numero2, Resultado;
        string operacao;
        public principal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void d_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            operacao = btnSoma.Text;
        }


        private void txtnumero1_TextChanged(object sender, EventArgs e)
        {

        }

        private void butsubtraçao_Click(object sender, EventArgs e)
        {
            operacao = btnsubtracao.Text;

        }

        private void btnmultiplicacao_Click(object sender, EventArgs e)
        {
            operacao = btnmultiplicacao.Text;
        }

        private void txtnumero2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndivisao_Click(object sender, EventArgs e)
        {
            operacao = btndivisao.Text;
        }

        private void btnresultsdo_Click(object sender, EventArgs e)
        {
            //ter o valor do numero 1
            //ter o valor do numero 2
            //ter a operacao
            //gerar o resultado
            numero1 = float.Parse(txtnumero1.Text);
            numero2 = float.Parse(txtnumero2.Text);


            switch (operacao)


            {
                case "+":
                    Resultado = numero1 + numero2;
                    break;

                case "-":
                    Resultado = numero1 - numero2;
                    break;

                case "*":
                    Resultado = numero1 * numero2;
                    break;

                case "/":
                    Resultado = numero1 / numero2;
                    break;


            }
            txtResultado.Text = Resultado.ToString();

            




        }
    }
}
