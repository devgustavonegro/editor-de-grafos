# Editor de Grafos

Editor de grafos em C# (Windows Forms, .NET Framework 4.8), com grafos de exemplo em `Grafos_Exemplo/`.

Trabalho realizado na disciplina de **Algoritmos e Estrutura de Dados II**.

## Como executar

No Windows, abra `Editor de Grafos 2026.1 (C#)/Editor de Grafos.sln` no Visual Studio e execute.

## Lixeira e Undo

Antes de apagar um elemento ou alterar um peso, o editor guarda o estado anterior na **lixeira**. O **Undo** recupera o item mais recente. A implementação está em `Grafo.cs`.

A lixeira é uma pilha (`Stack<ItemLixeira>`), ou seja, segue a ordem **LIFO**: o último item que entrou é o primeiro a ser desfeito. Usando Undo várias vezes, as ações são desfeitas uma a uma, da mais recente para a mais antiga.

### `JogarNaLixeira`

Tem duas versões (sobrecarga):

| Método | Quando é usado | O que guarda |
|---|---|---|
| `JogarNaLixeira(int u, int v, int peso)` | Remover uma aresta ou definir um peso | Os dois vértices e o peso anterior |
| `JogarNaLixeira(Vertice v, int idRemover)` | Remover um vértice | O vértice e todas as suas arestas, com os pesos |

### `Desfazer` (opção Undo do menu)

1. Se a pilha estiver vazia, avisa que não há ações para desfazer.
2. Retira o item do topo da pilha.
3. Se for uma **aresta**, recria a aresta com o peso guardado.
4. Se for um **vértice**, recoloca o vértice na tela e recria as suas arestas.
5. Redesenha o grafo.

### O que o Undo cobre

- Remoção de vértice
- Remoção de aresta
- Alteração do peso de uma aresta existente
- Aresta criada por **Definir Peso** (o Undo a remove)
- Criação de vértice e de aresta pelo clique (funcionalidade adicional)

**Funcionalidade adicional** (feita depois da avaliação do trabalho): a criação de vértices (clique no vazio) e de arestas (clique em dois vértices) também é desfeita. Vértices criados pelo clique voltam a usar o número livre seguinte, então a numeração continua consecutiva.

Criar um grafo novo ou abrir um arquivo esvazia a lixeira.
