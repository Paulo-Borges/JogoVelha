using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JogoVelha
{
    public partial class Form1 : Form
    {

        bool vezDoX;                // Variavel pra iniciar as jogadas
        int jogadas;                // Variavel pra controlar as jogadas
        bool jogoEncerrado;          // Variavel saber se terminou o jogo

        public Form1()
        {
            InitializeComponent();
        }
        private void btn_Click(object sender, EventArgs e)
        {
            if (jogoEncerrado)           // Validação se o jogo encerrou retorna
            {
                return;
            }
            Button btn = (Button)sender;

            if(btn.Text != "")               // Vai ve se btn está vazio, se foi clicado..
            {
                return;
            }
            btn.Text = vezDoX ? "X" : "O";
            jogadas++;

            if (VerificarVencedor())
            {
                lblStatus.Text = $"Jogador {(vezDoX ? "X" : "O")} venceu!";      // vai preencher o status com o vencedor
                jogoEncerrado = true;
            }
            else if (jogadas == 9)                                            // Se já estiver na 9 jogada , status vira Empate
            {                                    
                lblStatus.Text = "Empate";                                        
                jogoEncerrado = true;
            }
            else
            {
                vezDoX = !vezDoX;                                                 // Trocando a vez de jogar
                lblStatus.Text = $"Vex do jogador {(vezDoX ? "X" : "O")}";
            }
        }



        private bool VerificarVencedor()
        {
            string[,] matriz = new string[3, 3]            // criando a matriz do jogo, senão estiver vazio, no tamanho 3x3
            {
                { btn1.Text, btn2.Text, btn3.Text },
                { btn4.Text, btn5.Text, btn6.Text },                  // conforme foi feito os btn´s
                { btn7.Text, btn8.Text, btn9.Text }
            }; 
            for (int i = 0; i < 3; i++)                       //Validação pra ver se foi preenchido!!
            {
                // se a matriz de i=0 for dif. de vazio e matriz i=0 igual a i=1, e tbm i=1 igual de i=2
                if (matriz[i, 0] != "" && matriz[i, 0] == matriz[i, 1] && matriz[i, 1] == matriz[i, 2]) return true;   // colunas
                if (matriz[0, i] != "" && matriz[0, i] == matriz[1, i] && matriz[1, i] == matriz[2, i]) return true;    //linhas
            }
            if (matriz[0, 0] != "" && matriz[0, 0] == matriz[1, 1] && matriz[1, 1] == matriz[2, 2]) return true;       //Diagonais
            if (matriz[0, 2] != "" && matriz[0, 2] == matriz[1, 1] && matriz[1, 1] == matriz[2, 0]) return true;        //Diagonais

            return false;
        }

        private void btnResetar_Click(object sender, EventArgs e)
        {
            foreach (var c in Controls)
            {
                if (c is Button btn && btn.Name != "btnResetar")
                    btn.Text = "";
            }

            vezDoX = false;
            jogadas = 0;
            jogoEncerrado = false;
            lblStatus.Text = "Vez do jogador 0";
        }
    }
}
