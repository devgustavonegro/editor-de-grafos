using Editor_de_Grafos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Editor_de_Grafos
{
    public class Grafo : GrafoBase, iGrafo
    {
        public bool[] visitado;

        public void AGM(int v)
        {
            bool[] selecionado = new bool[getN()];
            int[] menor_custo = new int[getN()];
            int[] pai = new int[getN()];

            for (int i = 0; i < getN(); i++)
            {

                menor_custo[i] = int.MaxValue;
                pai[i] = -1;

            }
            menor_custo[v] = 0;
            int contador;
            for (contador = 0; contador < getN() - 1; contador++)
            {
                int u = -1;
                int menor = int.MaxValue;


                for (int i = 0; i < getN(); i++)
                {

                    if (!selecionado[i] && menor_custo[i] < menor)
                    {
                        menor = menor_custo[i];
                        u = i;

                    }
                }
                selecionado[u] = true;

                for (int i = 0; i < n; i++)
                {
                    Aresta aresta = getAresta(u, i);

                    if (aresta != null &&
                        !selecionado[i] &&
                        aresta.getPeso() < menor_custo[i])
                    {
                        menor_custo[i] = aresta.getPeso();
                        pai[i] = u;
                    }
                }
            }

            int custo = 0;

            LimparCores();

            for (int i = 0; i < n; i++)
            {
                if (pai[i] != -1)
                {
                    Aresta aresta = getAresta(pai[i], i);

                    if (aresta != null)
                    {
                        aresta.setCor(Color.Red);

                        custo += aresta.getPeso();
                    }
                }
            }

            MessageBox.Show("Custo total da AGM: " + custo);
        }



        public void CaminhoMinimo(int i, int j)
        {




            int[] dist = new int[getN()];
            bool[] visitado = new bool[getN()];
            int[] anterior = new int[getN()];

           
            for (int k = 0; k < getN(); k++)
            {
                dist[k] = int.MaxValue;
                anterior[k] = -1;
            }

          
            dist[i] = 0;

            
            for (int cont = 0; cont < getN(); cont++)
            {
                int u = -1;
                int menor = int.MaxValue;

               
                for (int k = 0; k < getN(); k++)
                {
                    if (!visitado[k] && dist[k] < menor)
                    {
                        menor = dist[k];
                        u = k;
                    }
                }

               
                if (u == -1)
                    break;

                visitado[u] = true;

                
                for (int v = 0; v < getN(); v++)
                {
                    Aresta aresta = getAresta(u, v);

                    if (aresta != null && !visitado[v])
                    {
                        int novaDist = dist[u] + aresta.getPeso();

                        if (novaDist < dist[v])
                        {
                            dist[v] = novaDist;
                            anterior[v] = u;
                        }
                    }
                }
            }

           
            LimparCores();

            
            int atual = j;

            while (anterior[atual] != -1)
            {
                Aresta aresta = getAresta(anterior[atual], atual);

                if (aresta != null)
                {
                    aresta.setCor(Color.Blue);
                }

                atual = anterior[atual];
            }

            MessageBox.Show("Menor custo: " + dist[j]);
        }





        public void CompletarGrafo()
        {
            Random rand = new Random();

           
            for (int i = 0; i < getN(); i++)
            {
                for (int j = i + 1; j < getN(); j++)
                {
                    
                    if (getAresta(i, j) == null)
                    {
                       
                        int peso = 1;

                        if (getPesosAleatorios())
                        {
                            peso = rand.Next(1, 11); 
                        }

                        
                        setAresta(i, j, peso);
                        setAresta(j, i, peso);
                    }
                }
            }

            
            this.Refresh();
            MessageBox.Show("O grafo foi completado!", "Completar Grafo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        public bool IsEuleriano()
        {

            for (int i = 0; i < this.getN(); i++)
            {
                if (this.grau(i) % 2 != 0)
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsUnicursal()
        {
            int impar = 0;
            for (int i = 0; i < this.getN(); i++)
            {

                if (this.grau(i) % 2 != 0)
                    impar++;

            }
            return (impar == 2);
        }



        public void Largura(int v)
        {

            Fila f = new Fila(getN());
            f.enfileirar(v);
            visitado[v] = true; // marca V como visitado
            while (!f.vazia())
            {
                v = f.desenfileirar(); // retira o próximo vértice da fila
                for (int i = 0; i < getN(); i++)
                {
                    Aresta aresta = getAresta(v, i);

                    // se I é adjacente a V e I ainda não foi visitado
                    if (getAresta(v, i) != null && !visitado[i])
                    {

                        aresta.setCor(Color.Purple);
                        visitado[i] = true; // marca i como visitado
                        f.enfileirar(i); // enfileira i
                    }
                }
            }
        }

        public bool Ciclo(int v, int pai)
        {
            // se encontrar um vertice q já foi visitado q nao seja o pai, entao tem ciclo
            visitado[v] = true;

            for (int i = 0; i < getN(); i++)
            {
                if (getAresta(v, i) != null)
                {
                    if (!visitado[i])
                    {
                        if (Ciclo(i, v))
                            return true;
                    }
                    else if (i != pai)
                    {
                        return true;
                    }
                }
            }

            return false;
        }




        public bool eArvore()
        {

            if (getN() == 0)
                return false;

            visitado = new bool[getN()];

            if (Ciclo(0, -1)) // v inicial nao tem pai
                return false;

            for (int i = 0; i < getN(); i++)
            {
                if (!visitado[i])
                    return false;
            }

            return true;
        }


        public void NumeroCromatico()
        {

            Color[] coresVisuais =
           {
        Color.Red,
        Color.Blue,
        Color.Green,
        Color.Purple,
        Color.Orange,
        Color.Brown,
        Color.Yellow,
        Color.Cyan,
        Color.Magenta,
        Color.Gray
    };

            int[] cores = new int[getN()];

          
            for (int i = 0; i < getN(); i++)
            {
                cores[i] = -1;
            }

            
            cores[0] = 0;

            bool[] disponivel = new bool[getN()];

           
            for (int u = 1; u < getN(); u++)
            {
               
                for (int i = 0; i < getN(); i++)
                {
                    disponivel[i] = true;
                }

               
                for (int v = 0; v < getN(); v++)
                {
                    if (getAresta(u, v) != null &&
                        cores[v] != -1)
                    {
                        disponivel[cores[v]] = false;
                    }
                }

              
                int cor;

                for (cor = 0; cor < getN(); cor++)
                {
                    if (disponivel[cor])
                        break;
                }

                cores[u] = cor;
            }

           
            for (int i = 0; i < getN(); i++)
            {
                Color corSorteada = coresVisuais[cores[i] % coresVisuais.Length];
                getVertice(i).setCor(corSorteada);
            }

            Refresh();

           
            int maiorCor = 0;

            for (int i = 0; i < getN(); i++)
            {
                if (cores[i] > maiorCor)
                {
                    maiorCor = cores[i];
                }
            }

            MessageBox.Show(
                "Número Cromático X(G): " + (maiorCor + 1)
            );
        }





        public String ParesOrdenados()
        {
            string par = "";
            for (int i = 0; i < getN(); i++)
            {
                for (int j = 0; j < getN(); j++)
                {
                    if (getAresta(i, j) != null)
                    {
                        par += $"({i} ,{j})";
                    }
                }
            }



            return $"E=( {par} )";


        }


        public void LimparCores()
        {
            for (int i = 0; i < getN(); i++)
            {
                for (int v = 0; v < getN(); v++)
                {
                    Aresta aresta = getAresta(v, i);
                    if (aresta != null)
                        aresta.setCor(Color.GreenYellow);
                }
            }


        }

        public void Profundidade(int v)
        {
            if (visitado == null) return;
            if (v < 0 || v >= getN()) return;
            visitado[v] = true;

            for (int i = 0; i < getN(); i++)
            {
                Aresta aresta = getAresta(v, i);



                if (aresta != null && !visitado[i] && i < visitado.Length)
                {
                    aresta.setCor(Color.DarkKhaki);
                    Profundidade(i);

                }



            }
        }

        public int BuscarIndicePorRotulo(string rotulo)
        {
            string procurado = rotulo.Trim().ToUpper();
            for (int i = 0; i < vertices.Count; i++)
            {
                if (vertices[i].Text.Trim().ToUpper() == procurado)
                {
                    return vertices[i].getNum(); 
                }
            }
            return -1;
        }

        public void RemoverVerticePorRotulo()
        {
            string rotulo = Microsoft.VisualBasic.Interaction.InputBox("Digite o rótulo do vértice a remover:");
            if (string.IsNullOrWhiteSpace(rotulo)) return;

            int idParaRemover = BuscarIndicePorRotulo(rotulo);

            if (idParaRemover == -1)
            {
                MessageBox.Show("Vértice não encontrado!"); return;
            }

            Vertice vRemover = null;
            foreach (Vertice v in vertices)
            {
                if (v.getNum() == idParaRemover) { vRemover = v; break; }
            }

            if (vRemover == null) return;

           
            JogarNaLixeira(vRemover, idParaRemover);

            
            vertices.Remove(vRemover);
            FecharIndice(idParaRemover);
            this.Controls.Remove(vRemover);
            if (vMarcado == vRemover) vMarcado = null;

            this.Refresh();
        }


        // tira o índice da matriz e renumera os vértices seguintes, sem deixar buraco
        private void FecharIndice(int id)
        {
            for (int i = id; i < n - 1; i++)
                for (int k = 0; k < n; k++)
                    matAdj[i, k] = matAdj[i + 1, k];

            for (int i = id; i < n - 1; i++)
                for (int k = 0; k < n; k++)
                    matAdj[k, i] = matAdj[k, i + 1];

            for (int k = 0; k < n; k++)
                matAdj[n - 1, k] = matAdj[k, n - 1] = null;

            n--;
            for (int i = id; i < n; i++)
                vertices[i].setNum(i);
        }

        // inverso de FecharIndice: abre espaço para o vértice voltar ao índice original
        private void AbrirIndice(int id)
        {
            n++;
            for (int i = n - 1; i > id; i--)
                for (int k = 0; k < n; k++)
                    matAdj[i, k] = matAdj[i - 1, k];

            for (int i = n - 1; i > id; i--)
                for (int k = 0; k < n; k++)
                    matAdj[k, i] = matAdj[k, i - 1];

            for (int k = 0; k < n; k++)
                matAdj[id, k] = matAdj[k, id] = null;
        }

        public void RemoverArestaPorRotulo()
        {
            string origem = Microsoft.VisualBasic.Interaction.InputBox("Origem da aresta:");
            string destino = Microsoft.VisualBasic.Interaction.InputBox("Destino da aresta:");

            if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino)) return;

            int u = BuscarIndicePorRotulo(origem);
            int v = BuscarIndicePorRotulo(destino);

            if (u == -1 || v == -1 || matAdj[u, v] == null)
            {
                MessageBox.Show("Aresta não encontrada!"); return;
            }

           
            JogarNaLixeira(u, v, matAdj[u, v].getPeso());

           
            matAdj[u, v] = null;
            matAdj[v, u] = null;

            this.Refresh();
        }

        public void Desfazer()
        {
           
            if (pilhaUndo.Count == 0)
            {
                MessageBox.Show("Não há mais ações para desfazer, a pilha está zerada.", "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

           
            ItemLixeira ultimoApagado = pilhaUndo.Pop();

            if (ultimoApagado.Tipo == "ArestaNova")
            {
                // a aresta não existia antes: desfazer significa removê-la
                matAdj[ultimoApagado.U, ultimoApagado.V] = null;
                matAdj[ultimoApagado.V, ultimoApagado.U] = null;
            }
            else if (ultimoApagado.Tipo == "Aresta")
            {
                setAresta(ultimoApagado.U, ultimoApagado.V, ultimoApagado.Peso);
            }
            else if (ultimoApagado.Tipo == "Criacao")
            {
                // vértice criado pelo clique: remove o vértice e suas arestas
                int id = ultimoApagado.U;
                Vertice vc = null;
                foreach (Vertice x in vertices)
                {
                    if (x.getNum() == id) { vc = x; break; }
                }

                for (int k = 0; k < 500; k++)
                {
                    matAdj[id, k] = null;
                    matAdj[k, id] = null;
                }

                if (vc != null)
                {
                    vertices.Remove(vc);
                    this.Controls.Remove(vc);
                    if (vMarcado == vc) vMarcado = null;
                }

                // só recua a contagem se o vértice for o último criado (a pilha garante isso)
                if (id == n - 1) n--;
            }
            else if (ultimoApagado.Tipo == "Vertice")
            {
                
                int idOriginal = ultimoApagado.VerticeObjeto.getNum();
                AbrirIndice(idOriginal);
                vertices.Insert(idOriginal, ultimoApagado.VerticeObjeto);
                for (int i = idOriginal; i < n; i++)
                    vertices[i].setNum(i);
                this.Controls.Add(ultimoApagado.VerticeObjeto);

               
                foreach (int[] aresta in ultimoApagado.ArestasDoVertice)
                {
                    int vizinho = aresta[0];
                    int peso = aresta[1];
                    setAresta(ultimoApagado.VerticeObjeto.getNum(), vizinho, peso);
                }
            }

            this.Refresh();
        }

        private class ItemLixeira
        {
            public string Tipo { get; set; } 
            public int U { get; set; }
            public int V { get; set; }
            public int Peso { get; set; }
            public Vertice VerticeObjeto { get; set; }
            public List<int[]> ArestasDoVertice { get; set; }
        }

        
        private Stack<ItemLixeira> pilhaUndo = new Stack<ItemLixeira>();

        // limpar o grafo (Novo ou Abrir) também esvazia a lixeira
        public override void limpar()
        {
            pilhaUndo.Clear();
            base.limpar();
        }

        protected override void RegistrarCriacaoVertice(int num)
        {
            pilhaUndo.Push(new ItemLixeira { Tipo = "Criacao", U = num });
        }

        protected override void RegistrarCriacaoAresta(int u, int v)
        {
            pilhaUndo.Push(new ItemLixeira { Tipo = "ArestaNova", U = u, V = v });
        }


       
        public void JogarNaLixeira(int u, int v, int peso)
        {
            ItemLixeira item = new ItemLixeira();
            item.Tipo = "Aresta";
            item.U = u;
            item.V = v;
            item.Peso = peso;

            pilhaUndo.Push(item); 
        }

      
        public void JogarNaLixeira(Vertice v, int idRemover)
        {
            ItemLixeira item = new ItemLixeira();
            item.Tipo = "Vertice";
            item.VerticeObjeto = v;
            item.ArestasDoVertice = new List<int[]>();

            
            for (int k = 0; k < 500; k++)
            {
                if (matAdj[idRemover, k] != null)
                {
                    item.ArestasDoVertice.Add(new int[] { k, matAdj[idRemover, k].getPeso() });
                }
            }

            pilhaUndo.Push(item); 
        }



        public void DefinirPesoArestaPorRotulo()
        {
           
            string origem = Microsoft.VisualBasic.Interaction.InputBox("Digite o rótulo da origem:", "Definir Peso");
            string destino = Microsoft.VisualBasic.Interaction.InputBox("Digite o rótulo do destino:", "Definir Peso");

            if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino)) return;

            int u = BuscarIndicePorRotulo(origem);
            int v = BuscarIndicePorRotulo(destino);

            if (u == -1 || v == -1)
            {
                MessageBox.Show("Um ou ambos os vértices não foram encontrados!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string pesoTexto = Microsoft.VisualBasic.Interaction.InputBox("Digite o valor do peso para a aresta:", "Definir Peso", "1");
            if (string.IsNullOrWhiteSpace(pesoTexto)) return;

            
            if (int.TryParse(pesoTexto, out int novoPeso))
            {
                
                Aresta arestaAtual = getAresta(u, v);
                
                if (arestaAtual != null)
                    JogarNaLixeira(u, v, arestaAtual.getPeso());
                else
                    pilhaUndo.Push(new ItemLixeira { Tipo = "ArestaNova", U = u, V = v });

              
                setAresta(u, v, novoPeso);
                setAresta(v, u, novoPeso);

                
                setExibirPesos(true);

                this.Refresh();
            }
            else
            {
                MessageBox.Show("Por favor, digite um número inteiro válido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void IndiceCromatico()
        {
            Color[] coresVisuais = {
        Color.Red, Color.Blue, Color.Green, Color.Purple, Color.Orange,
        Color.Brown, Color.Yellow, Color.Cyan, Color.Magenta, Color.DarkBlue,
        Color.DarkRed, Color.Pink, Color.Teal, Color.Olive, Color.Lime
    };

            
            LimparCores();

           
            bool[] disponivel = new bool[coresVisuais.Length];

            
            for (int i = 0; i < getN(); i++)
            {
                for (int j = i + 1; j < getN(); j++)
                {
                    Aresta arestaAtual = getAresta(i, j);

                    if (arestaAtual != null)
                    {
                        
                        for (int c = 0; c < disponivel.Length; c++) disponivel[c] = true;

                        
                        for (int k = 0; k < getN(); k++)
                        {
                            if (k != j) 
                            {
                                Aresta adj = getAresta(i, k);
                                
                                if (adj != null && adj.getCor() != Color.GreenYellow)
                                {
                                    int idx = Array.IndexOf(coresVisuais, adj.getCor());
                                    if (idx != -1) disponivel[idx] = false;
                                }
                            }
                        }

                       
                        for (int k = 0; k < getN(); k++)
                        {
                            if (k != i) 
                            {
                                Aresta adj = getAresta(j, k);
                                if (adj != null && adj.getCor() != Color.GreenYellow)
                                {
                                    int idx = Array.IndexOf(coresVisuais, adj.getCor());
                                    if (idx != -1) disponivel[idx] = false;
                                }
                            }
                        }

                      
                        int corEscolhida;
                        for (corEscolhida = 0; corEscolhida < disponivel.Length; corEscolhida++)
                        {
                            if (disponivel[corEscolhida]) break;
                        }

                       
                        Color corVisual = coresVisuais[corEscolhida % coresVisuais.Length];
                        arestaAtual.setCor(corVisual);

                        Aresta inversa = getAresta(j, i);
                        if (inversa != null) inversa.setCor(corVisual);
                    }
                }
            }

           
            List<Color> coresUsadas = new List<Color>();
            int totalArestas = 0;

            for (int i = 0; i < getN(); i++)
            {
                for (int j = i + 1; j < getN(); j++)
                {
                    Aresta a = getAresta(i, j);
                    if (a != null)
                    {
                        totalArestas++;
                        if (!coresUsadas.Contains(a.getCor())) coresUsadas.Add(a.getCor());
                    }
                }
            }

            this.Refresh();

            if (totalArestas == 0)
            {
                MessageBox.Show("Não há arestas para colorir!", "Aviso");
                return;
            }

            MessageBox.Show("Índice Cromático X'(G): " + coresUsadas.Count);
        }
    }
}




