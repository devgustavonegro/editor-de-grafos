# Editor de Grafos

Editor gráfico de grafos não direcionados em C# (Windows Forms, .NET Framework 4.8). Permite desenhar um grafo com o mouse, editar pesos e rodar algoritmos clássicos de grafos, com visualização das arestas e dos vértices na tela.

Trabalho realizado na disciplina de **Algoritmos e Estrutura de Dados II**.

Os grafos de exemplo estão em `Grafos_Exemplo/`.

## Sumário

- [Como executar](#como-executar)
- [Como usar](#como-usar)
- [Funcionalidades](#funcionalidades)
- [Formato dos arquivos `.grf`](#formato-dos-arquivos-grf)
- [Estrutura do código](#estrutura-do-código)
- [Descrição dos métodos](#descrição-dos-métodos)
- [Lixeira e Undo](#lixeira-e-undo)
- [Limitações conhecidas](#limitações-conhecidas)

## Como executar

No Windows, com o Visual Studio instalado (carga de trabalho **Desenvolvimento para desktop com .NET**):

1. Abra `Editor de Grafos 2026.1 (C#)/Editor de Grafos.sln`.
2. Pressione **F5**.

Não é preciso instalar bibliotecas extras: o projeto usa só o que já vem com o .NET Framework 4.8 e com o Windows.

## Como usar

| Ação com o mouse | Resultado |
|---|---|
| Clicar em uma área vazia | Cria um vértice. Abre uma caixa para digitar o rótulo; se deixar em branco, o rótulo é `V<n+1>` |
| Clicar em um vértice | Marca o vértice (fica destacado). Clicar de novo desmarca |
| Clicar em um vértice marcado e depois em outro | Cria uma aresta entre os dois (peso 1, ou aleatório se a opção estiver ativa). O segundo vértice fica marcado, então dá para desenhar um caminho encadeado |
| Clicar em um vértice marcado e depois em outro já ligado a ele | Não cria nada: o vértice clicado é desmarcado e o primeiro continua marcado |
| Arrastar um vértice | Move o vértice pela tela |

Os algoritmos que pedem um vértice (Profundidade, Largura) usam o **vértice marcado**. Os que pedem rótulos (Dijkstra, AGM, Remover, Definir Peso) abrem caixas de texto. Os rótulos não são diferenciados por maiúsculas e minúsculas, e espaços nas pontas são ignorados.

## Funcionalidades

### Arquivo

| Opção | O que faz |
|---|---|
| **Novo** (`Ctrl+N`) | Apaga o grafo atual e esvazia a lixeira do Undo |
| **Abrir** (`Ctrl+A`) | Lê um arquivo `.grf` e substitui o grafo atual |
| **Salvar** (`Ctrl+S`) | Grava o grafo em um arquivo `.grf` |
| **Sair** (`Alt+X`) | Fecha o programa |

### Algoritmos

| Opção | Método | O que faz |
|---|---|---|
| **Pares Ordenados** | `ParesOrdenados` | Mostra o conjunto de arestas E = {(i, j)}. Cada aresta aparece duas vezes, uma em cada sentido |
| **Grafo Euleriano** | `IsEuleriano` | Diz se todos os vértices têm grau par |
| **Grafo Unicursal** | `IsUnicursal` | Diz se exatamente 2 vértices têm grau ímpar |
| **Profundidade** | `Profundidade` | Busca em profundidade a partir do vértice marcado; colore as arestas percorridas (caqui) |
| **Largura** | `Largura` | Busca em largura a partir do vértice marcado; colore as arestas percorridas (roxo) |
| **É árvore?** | `eArvore` | Diz se o grafo é conexo e sem ciclos |
| **Número Cromático** | `NumeroCromatico` | Colore os vértices com cores diferentes para vértices adjacentes e mostra quantas cores foram usadas |
| **AGM** | `AGM` | Árvore geradora mínima pelo algoritmo de Prim, a partir do vértice informado; mostra o custo total |
| **Dijkstra** | `CaminhoMinimo` | Menor caminho entre dois vértices informados; colore o caminho de azul e mostra o custo |

### Ferramentas

| Opção | Método | O que faz |
|---|---|---|
| **Exibir Pesos** | `setExibirPesos` | Liga ou desliga os pesos desenhados nas arestas |
| **Gerar Pesos Aleatórios** | `setPesosAleatorios` | Quando ligado, arestas criadas pelo clique recebem peso aleatório de 1 a 99 |
| **Completar Grafo** | `CompletarGrafo` | Liga todos os pares de vértices que ainda não têm aresta. O peso é 1, ou aleatório de 1 a 10 se a opção estiver ativa |
| **Remover → vértice** | `RemoverVerticePorRotulo` | Remove um vértice pelo rótulo, junto com suas arestas |
| **Remover → aresta** | `RemoverArestaPorRotulo` | Remove uma aresta, informando origem e destino |
| **Índice Cromático** | `IndiceCromatico` | Colore as arestas com cores diferentes para arestas que compartilham um vértice e mostra quantas cores foram usadas |
| **Definir Peso** | `DefinirPesoArestaPorRotulo` | Muda o peso de uma aresta, informando origem, destino e novo peso. Se a aresta não existir, ela é criada |
| **Undo** | `Desfazer` | Desfaz a última ação registrada (ver [Lixeira e Undo](#lixeira-e-undo)) |

### Ajuda

| Opção | O que faz |
|---|---|
| **Sobre** (`F1`) | Mostra os dados do trabalho |

## Formato dos arquivos `.grf`

Arquivo de texto com cinco partes, nesta ordem. Exemplo real, `Grafos_Exemplo/Grafos_Exemplo/k5.grf` (5 vértices, todos ligados entre si):

```
5                 <- n: número de vértices
5                 <- n repetido (o leitor ignora esta linha)
                  <- linha em branco
217 62 V1         <- um vértice por linha: x  y  rótulo
141 108 V2
167 201 V3
263 201 V4
289 112 V5
                  <- linha em branco
                  <- matriz 0/1, linha 0 (vazia)
1                 <- linha 1: ligação do vértice 1 com o vértice 0
1 1               <- linha 2: ligações com os vértices 0 e 1
1 1 1             <- linha 3
1 1 1 1           <- linha 4
                  <- matriz de pesos, linha 0 (vazia)
1                 <- linha 1: peso da aresta 1-0
1 1
1 1 1
1 1 1 1
```

Regras:

- A linha `i` das matrizes tem `i` valores, um para cada vértice `j < i` (só o triângulo inferior, porque o grafo não é direcionado).
- Ao **abrir**, o programa lê os vértices e depois **ignora a matriz 0/1**: a existência da aresta vem da **matriz de pesos**. Peso 0 significa sem aresta, e só valores maiores que 0 criam aresta.
- Ao **salvar**, o programa grava as duas matrizes. Um arquivo feito à mão precisa ter a matriz de pesos.

## Estrutura do código

| Arquivo | Papel |
|---|---|
| `Program.cs` | Ponto de entrada: abre a janela `Editor` |
| `Editor.cs` / `Editor.Designer.cs` | Janela principal, menus e botões. Cada opção chama um método de `Grafo` |
| `GrafoBase.cs` | Estrutura do grafo: vértices, matriz de adjacência, desenho, clique, abrir e salvar |
| `Grafo.cs` | Algoritmos (AGM, Dijkstra, coloração, buscas, etc.) e operações de edição com Undo |
| `Vertice.cs` | Um vértice na tela: desenho, arrastar, marcar e reagir ao clique |
| `Aresta.cs` | Uma aresta: peso e cor |
| `Fila.cs` | Fila circular usada pela busca em largura |
| `iGrafo.cs` | Interface com os principais algoritmos que `Grafo` implementa |

Pontos da arquitetura:

- `n`, `vertices`, `matAdj` e `vMarcado` são **estáticos** em `GrafoBase`. Há um único grafo por execução.
- A matriz de adjacência é `Aresta[500, 500]`, então o grafo aceita até 500 vértices.
- O grafo é **não direcionado**: cada aresta é guardada nas duas posições `[i, j]` e `[j, i]`. Por isso `setAresta` sempre escreve nas duas.
- Cada vértice é um controle do Windows Forms e tem um número (`getNum()`) que é o índice na matriz. O rótulo (`Text`) é o nome mostrado.

## Descrição dos métodos

### `GrafoBase` (estrutura e desenho)

| Método | Como funciona |
|---|---|
| `getN()` | Retorna o número de vértices `n` |
| `getVertice(int v)` | Retorna o vértice que está na posição `v` da lista, se o número dele também for `v`; senão, `null` (ver limitações) |
| `getAresta(i, j)` | Retorna a aresta entre `i` e `j`, ou `null` se não houver |
| `getAdjacentes(v)` | Lista os vértices ligados a `v` |
| `grau(v)` | Conta quantas posições da linha `v` da matriz não são nulas |
| `setAresta(i, j, peso)` | Cria uma aresta nova com o peso e a cor rosa, nas duas posições da matriz, e redesenha |
| `AddVertice(num, rotulo, x, y)` | Cria um vértice na posição (x, y), adiciona à lista e aos controles da janela |
| `limpar()` | Zera `n`, a lista de vértices e a matriz, e remove os controles da tela |
| `abrirArquivo(path)` | Limpa o grafo e lê o arquivo `.grf` (ver formato acima). Erros são mostrados numa caixa |
| `SalvarArquivo(path)` | Grava `n`, os vértices (x, y, rótulo), a matriz 0/1 e a matriz de pesos, no formato descrito acima |
| `clicouVertice(v)` | Trata o clique em um vértice: marca, desmarca ou cria uma aresta com o vértice marcado (ver [Como usar](#como-usar)) |
| `OnMouseClick(e)` | Clique no vazio: pede o rótulo, cria o vértice com número `n` e depois incrementa `n` |
| `OnPaint(e)` | Desenha as arestas como linhas, com a cor de cada uma, e os pesos se a exibição estiver ligada |

### `Vertice` (um vértice na tela)

| Método | Como funciona |
|---|---|
| `OnPaint` | Desenha um círculo de 10 px na cor do vértice (ou na cor de marcado) e o rótulo embaixo. Ajusta o próprio tamanho ao texto |
| `OnMouseDown` / `OnMouseMove` / `OnMouseUp` | Guardam o ponto do clique; se o botão esquerdo estiver apertado durante o movimento, movem o vértice |
| `OnClick` | Se não foi um arrasto, chama `clicouVertice` no grafo |
| `marcar()` / `desmarcar()` / `getMarcado()` | Liga, desliga e consulta a marcação |
| `getNum()` / `setNum()` | Número do vértice (índice na matriz) |
| `getRotulo()` / `setRotulo()` | Rótulo mostrado |
| `getX()` / `getY()` / `setXY()` | Posição na tela |
| `setCor()` / `getCor()` / `setCorMarcado()` / `getCorMarcado()` | Cores normal e marcada |

### `Aresta` (uma aresta)

Guarda `peso` e `cor`. `setPeso` e `setCor` redesenham o grafo pelo painel onde a aresta está. Quem desenha a linha é o `OnPaint` de `GrafoBase`, que lê o peso e a cor de cada aresta.

### `Fila` (fila circular)

Vetor de tamanho fixo com índices `inicio` e `fim` que dão a volta (`% tamanho`). Métodos: `enfileirar`, `desenfileirar`, `vazia` e `cheia`. Usada na busca em largura.

### `Grafo` (algoritmos e edições)

**AGM(v)** — algoritmo de **Prim**. Começa em `v` com custo 0 e, a cada passo, escolhe o vértice ainda não selecionado com menor custo de conexão (`menor_custo`), marca-o e atualiza os custos dos vizinhos pelas arestas que saem dele. Depois pinta as arestas da árvore (`pai[i] → i`) de vermelho e mostra a soma dos pesos. Custo O(n²).

**CaminhoMinimo(i, j)** — algoritmo de **Dijkstra**. Inicializa as distâncias com infinito e `dist[i] = 0`. Em cada passo escolhe o vértice não visitado de menor distância, marca-o e relaxa as arestas que saem dele (guardando o predecessor em `anterior`). Ao final, percorre `anterior` de `j` até `i`, pinta esse caminho de azul e mostra `dist[j]`. Custo O(n²).

**CompletarGrafo()** — para cada par `i < j` sem aresta, cria uma aresta com peso 1 (ou aleatório de 1 a 10). Usa `setAresta` nos dois sentidos.

**IsEuleriano()** — retorna verdadeiro se todos os graus são pares.

**IsUnicursal()** — retorna verdadeiro se exatamente dois graus são ímpares.

**Largura(v)** — busca em largura com a `Fila`. Marca `v` como visitado, enfileira; ao retirar um vértice, pinta cada aresta até um vizinho ainda não visitado de roxo e enfileira o vizinho. Usa o vetor `visitado`, que o menu cria antes de chamar o método.

**Ciclo(v, pai)** — busca em profundidade que retorna verdadeiro se encontra um vértice já visitado que não seja o pai do vértice atual. Em grafo não direcionado, isso indica ciclo.

**eArvore()** — retorna falso se não há vértices. Chama `Ciclo(0, -1)`: se achar ciclo, não é árvore. Depois verifica se todos os vértices foram visitados (conexão). É árvore se não tem ciclo e é conexo.

**NumeroCromatico()** — coloração **gulosa**: percorre os vértices na ordem e dá a cada um a menor cor que não esteja em uso por um vizinho já colorido. Pinta os vértices com as cores e mostra `maiorCor + 1`. É uma **aproximação**: o valor pode ser maior que o número cromático real do grafo.

**IndiceCromatico()** — coloração **gulosa de arestas**: para cada aresta (i, j), escolhe a menor cor que não aparece nas outras arestas que saem de `i` ou de `j`. Pinta as arestas e mostra quantas cores diferentes foram usadas. Também é uma aproximação.

**ParesOrdenados()** — monta a string `E=( (i ,j)... )` percorrendo a matriz. Como o grafo é não direcionado, cada aresta aparece duas vezes.

**LimparCores()** — pinta todas as arestas de verde-amarelado, a cor padrão. Os algoritmos chamam antes de colorir.

**Profundidade(v)** — busca em profundidade recursiva. Marca `v`, e para cada vizinho não visitado pinta a aresta de caqui e chama a si mesmo. Retorna sem fazer nada se `visitado` for nulo ou `v` for inválido.

**BuscarIndicePorRotulo(rotulo)** — percorre os vértices e retorna o número do primeiro cujo rótulo, sem espaços e em maiúsculas, é igual ao informado. Retorna -1 se não achar.

**RemoverVerticePorRotulo()** — pede o rótulo, guarda o vértice na lixeira com suas arestas, zera a linha e a coluna dele na matriz, tira-o da lista e dos controles e redesenha. Não diminui `n` (ver limitações).

**RemoverArestaPorRotulo()** — pede origem e destino, guarda a aresta na lixeira e zera as duas posições da matriz.

**DefinirPesoArestaPorRotulo()** — pede origem, destino e peso (inteiro). Se a aresta existir, guarda o peso antigo na lixeira; se não existir, registra que ela foi criada, para o Undo removê-la. Depois grava o novo peso nos dois sentidos e liga a exibição de pesos.

**Desfazer()** — ver [Lixeira e Undo](#lixeira-e-undo).

**JogarNaLixeira(...)** — duas sobrecargas que empilham o estado antes de uma remoção ou alteração.

**limpar()** (sobrescrito em `Grafo`) — esvazia a lixeira e chama o `limpar` da base.

**RegistrarCriacaoVertice / RegistrarCriacaoAresta** — ganchos chamados pelo clique para empilhar a criação de vértices e arestas no Undo.

## Lixeira e Undo

Antes de apagar um elemento ou alterar um peso, o editor guarda o estado anterior na **lixeira**. O **Undo** recupera o item mais recente. A implementação está em `Grafo.cs`.

A lixeira é uma pilha (`Stack<ItemLixeira>`), ou seja, segue a ordem **LIFO**: o último item que entrou é o primeiro a ser desfeito. Usando Undo várias vezes, as ações são desfeitas uma a uma, da mais recente para a mais antiga.

### Tipos de item

| Tipo | Quando é criado | O que o Undo faz |
|---|---|---|
| `Vertice` | Remover um vértice | Recoloca o vértice na lista e na tela e recria as arestas dele com os pesos guardados |
| `Aresta` | Remover uma aresta, ou mudar o peso de uma existente | Recria a aresta com o peso guardado |
| `ArestaNova` | Criar uma aresta pelo clique, ou com Definir Peso numa aresta que não existia | Apaga a aresta |
| `Criacao` | Criar um vértice pelo clique | Remove o vértice e suas arestas, e diminui `n` se ele for o último |

### `Desfazer` (opção Undo do menu)

1. Se a pilha estiver vazia, avisa que não há ações para desfazer.
2. Retira o item do topo da pilha.
3. Executa a ação inversa, conforme o tipo.
4. Redesenha o grafo.

### O que o Undo cobre

- Remoção de vértice e de aresta
- Alteração de peso e criação de aresta por Definir Peso
- Criação de vértice e de aresta pelo clique (**funcionalidade adicional**, feita depois da avaliação do trabalho)

Criar um grafo novo (**Novo**) ou abrir um arquivo esvazia a lixeira.

## Limitações conhecidas

- **Remover um vértice e depois salvar:** a remoção não diminui `n`, e `getVertice` procura o vértice pela posição na lista. Por isso, **Salvar** gera erro e deixa o arquivo vazio. O desenho também pode falhar se houver arestas ligadas a vértices criados depois do removido. O Undo só resolve o problema se o vértice removido era o último da lista.
- **Buscas depois de remover um vértice:** Profundidade e Largura usam a posição do vértice marcado na lista, que pode não ser mais o número dele.
- **AGM em grafo desconexo:** gera erro, porque o Prim não encontra um próximo vértice alcançável.
- **Dijkstra sem caminho até o destino:** mostra `Menor custo: 2147483647` em vez de avisar que não há caminho.
- **Euleriano e unicursal:** verificam só os graus, não se o grafo é conexo.
- **Número e índice cromático:** são colorações gulosas, que podem usar mais cores que o mínimo. O índice cromático tem 15 cores disponíveis.
- **Número Cromático com o grafo vazio:** gera erro.
- **Rótulos:** podem se repetir, e a busca retorna o primeiro encontrado. Rótulos com espaço são cortados ao reabrir o arquivo.
- **Tamanho:** até 500 vértices, por causa da matriz fixa.
