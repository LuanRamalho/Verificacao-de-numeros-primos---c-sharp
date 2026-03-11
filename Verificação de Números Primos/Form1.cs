using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace PrimosApp
{
    public partial class Form1 : Form
    {
        // Componentes da interface
        private Label lblInstrucao;
        private TextBox txtLimite;
        private Button btnCalcular;
        private TextBox txtResultado;

        public Form1()
        {
            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Identificador de Números Primos";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblInstrucao = new Label { Text = "Digite o número limite:", Left = 20, Top = 20, Width = 150 };
            txtLimite = new TextBox { Left = 170, Top = 18, Width = 180 };
            
            btnCalcular = new Button { Text = "Calcular Primos", Left = 20, Top = 50, Width = 330, Height = 30 };
            btnCalcular.Click += BtnCalcular_Click;

            txtResultado = new TextBox 
            { 
                Left = 20, Top = 90, Width = 330, Height = 300, 
                Multiline = true, ScrollBars = ScrollBars.Vertical, 
                ReadOnly = true 
            };

            this.Controls.Add(lblInstrucao);
            this.Controls.Add(txtLimite);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(txtResultado);
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtLimite.Text, out int limite))
            {
                List<int> primos = new List<int>();
                for (int i = 2; i <= limite; i++)
                {
                    if (EhPrimo(i)) primos.Add(i);
                }

                txtResultado.Text = $"Os números primos até {limite} são:\r\n\r\n" +
                                   string.Join(", ", primos) +
                                   $"\r\n\r\nTotal: {primos.Count} números encontrados.";
            }
            else
            {
                MessageBox.Show("Por favor, digite um número inteiro válido.", "Erro");
            }
        }

        private bool EhPrimo(int numero)
        {
            if (numero < 2) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;
            for (int i = 3; i * i <= numero; i += 2)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }
    }
}