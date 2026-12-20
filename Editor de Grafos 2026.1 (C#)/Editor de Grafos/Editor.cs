using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Editor_de_Grafos
{
    public partial class Editor : Form
    {
        public Editor()
        {
            InitializeComponent();
        }

        #region Botoes de Algoritmo do Menu
        private void BtParesOrd_Click(object sender, EventArgs e)
        {
            string pares = g.ParesOrdenados();
            MessageBox.Show(pares, "Pares Ordenados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoEuleriano_Click(object sender, EventArgs e)
        {
            if (g.IsEuleriano())
                MessageBox.Show("O grafo e Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não e Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoUnicursal_Click(object sender, EventArgs e)
        {
            if (g.IsUnicursal())
                MessageBox.Show("O grafo é unicursal!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não e unicursal !", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtBuscaProfundidade_Click(object sender, EventArgs e)
        {
        }

        #endregion --------------------------------------------------------------------------------------------------

        #region botoes restantes do menu

        private void BtNovo_Click(object sender, EventArgs e)
        {
            g.limpar();
        }

        private void BtAbrir_Click(object sender, EventArgs e)
        {
            if (OPFile.ShowDialog() == DialogResult.OK)
            {
                g.abrirArquivo(OPFile.FileName);
                g.Refresh();
            }
        }

        private void BtSalvar_Click(object sender, EventArgs e)
        {
            if (SVFile.ShowDialog() == DialogResult.OK)
            {
                g.SalvarArquivo(SVFile.FileName);
            }
        }

        private void BtSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtPeso_Click(object sender, EventArgs e)
        {
            if (BtPeso.Checked)
            {
                BtPeso.Checked = false;
                g.setExibirPesos(false);

            }
            else
            {
                BtPeso.Checked = true;
                g.setExibirPesos(true);
            }
            g.Refresh();
        }

        private void BtPesoAleatorio_Click(object sender, EventArgs e)
        {
            if (BtPesoAleatorio.Checked)
            {
                BtPesoAleatorio.Checked = false;
                g.setPesosAleatorios(false);
            }
            else
            {
                BtPesoAleatorio.Checked = true;
                g.setPesosAleatorios(true);
            }
        }

        private void BtSobre_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Editor de Grafos - 2026/1\n\n" +
                "Desenvolvido por:\nGustavo Costa Negro Souza\n" +
                "Prof. Virgilio Borges de Oliveira\n" +
                "\n" +
                "Algoritmos e Estruturas de Dados II\nFaculdade COTEMIG\nSomente para fins didáticos.", "Sobre o Editor de Grafos...", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion --------------------------------------------------------------------------------------------------

        private void completarGrafoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.CompletarGrafo();
            g.getPesosAleatorios();
            g.setVerticeMarcado(null);
        }

        private void profundidadeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            var verticeMarcado = g.getVerticeMarcado();

            if (verticeMarcado != null)
            {
                int indice = GrafoBase.vertices.IndexOf(verticeMarcado);

                g.visitado = new bool[(g.getN())];

                g.LimparCores();
                g.Refresh();
                g.Profundidade(indice);



            }







        }

        private void larguraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var verticeMarcado = g.getVerticeMarcado();

            if (verticeMarcado != null)
            {
                int indice = GrafoBase.vertices.IndexOf(verticeMarcado);

                g.visitado = new bool[(g.getN())];

                g.LimparCores();

                g.Largura(indice);
            }
        }

        private void éArvoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (g.eArvore())
                MessageBox.Show("O grafo é uma árvore!");
            else
                MessageBox.Show("O grafo não é uma árvore!");
        }



        private void algoritmoDeDijkstraToolStripMenuItem_Click(object sender, EventArgs e)
        {

            g.LimparCores();
            g.Refresh();


            string nomeOrigem = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite o Rótulo do vértice de ORIGEM:", "Caminho Mínimo", "");

            int indiceOrigem = g.BuscarIndicePorRotulo(nomeOrigem);

            if (indiceOrigem == -1)
            {
                MessageBox.Show("Vértice de origem não encontrado!", "Erro");
                return;
            }


            string nomeDestino = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite o Rótulo do vértice de DESTINO:", "Caminho Mínimo", "");

            int indiceDestino = g.BuscarIndicePorRotulo(nomeDestino);

            if (indiceDestino == -1)
            {
                MessageBox.Show("Vértice de destino não encontrado!", "Erro");
                return;
            }


            g.CaminhoMinimo(indiceOrigem, indiceDestino);

            g.Refresh();
        }

        private void verticeToolStripMenuItem_Click(object sender, EventArgs e)
        {



            g.RemoverVerticePorRotulo();

            g.Refresh();
        }

        private void númeroCromáticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.NumeroCromatico();
            g.Refresh();
        }

        private void aGMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.LimparCores();
            g.Refresh();


            string nomeOrigem = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite o Rótulo do vértice de ORIGEM para a Árvore Geradora Mínima:", "AGM (Prim)", "");


            if (string.IsNullOrWhiteSpace(nomeOrigem))
                return;


            int indiceOrigem = g.BuscarIndicePorRotulo(nomeOrigem);


            if (indiceOrigem == -1)
            {
                MessageBox.Show("Vértice de origem não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            g.AGM(indiceOrigem);


            g.Refresh();
        }

        private void arestaToolStripMenuItem_Click(object sender, EventArgs e)
        {

            g.RemoverArestaPorRotulo();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.Desfazer();
        }

        private void ìndiceCromaticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.IndiceCromatico();
            g.Refresh();
        }

        private void definirPesoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.DefinirPesoArestaPorRotulo();
        }
    

    private void RemoverVerticesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

