using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Soma_Interface
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            // 01º passo - declarar as variaveis
            int valor01, valor02, total;

            // 02º entrada
            valor01 = int.Parse(txbvalor01.Text);
            valor02 = int.Parse(txbvalor02.Text);

            // 03º passo - procesamento
            total = valor01 + valor02;

            // 04º passo - saida
            txbtotal.Text = total.ToString();
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            //Limpando os textos
            txbvalor01.Clear();
            txbvalor02.Clear();
            txbtotal.Clear();
        }

        private void btnfechar_Click(object sender, EventArgs e)
        {
            var confimacao = MessageBox.Show("Você deseja sair?", "Sair do Programa", MessageBoxButtons.YesNo);
           
            //clicou no botão sim
            if (confimacao == DialogResult.Yes)
            {
                //código para fechar o progarama
                Application.Exit();
            }
        }
    }
}
