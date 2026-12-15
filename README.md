# Jogo de Plataforma 2D na Unity

Este projeto consiste no desenvolvimento de um jogo de plataforma 2D utilizando a Unity, no contexto da disciplina de Game Development. Desenvolvido com recursos da Unity e scripts em C#, o projeto reúne mecânicas de movimentação, corrida, salto, escalada, coleta de itens e combate com inimigos. O jogo conta com três fases de dificuldade progressiva, além de uma cena final que apresenta o encerramento da jornada. O projeto busca unir habilidades técnicas e criativas no uso da engine Unity a partir da demonstração de design de níveis, mecânicas de jogo e experiência do usuário.



## Escopo do projeto

As principais funcionalidades e recursos desenvolvidos a partir dos requisitos foram:

- Mecânicas de movimentação:
    - Implementação de controles responsivos, com movimentação horizontal, corrida, salto e escalada em escadas.
    - Animações de acordo ações do jogador, como por exemplo os pulos.
- Design de níveis:
    - Desenvolvimento de no mínimo três níveis com progressão de dificuldade.
    - Inclusão de obstáculos.
    - Implementação de sistema de coleta de itens e pontuação.
- Interatividade e feedback:
    - Implementação de condições de Game Over e reinício da fase.
    - Inclusão de efeitos sonoros para ações e eventos do jogo, além de música de fundo.
    - Criação de elementos de interface para apresentar pontuação, vidas e mensagens ao jogador.
- Arte e animação:
    - Criação e personalização dos personagens e dos cenários.
    - Implementação de animações para o personagem principal e os inimigos.



## Descrição do jogo

Com o foco em explorar as habilidades tecnicas do uso da Unity a partir de criatividade, o jogo segue uma narrativa simples porém que dá contexto ao personagem e ao universo em que ele está inserido. O jogo faz uma breve alusão a grandes jogos de RPG, e acompanha a protagonista, uma menina coelha, em uma jornada para encontrar e resgatar sua amiga. Para avançar, a personagem precisa explorar os cenários, superar obstáculos, enfrentar inimigos e coletar flores, que seriam as pistas que levam ao caminho percorrido por sua amiga.

As fases apresentam desafios que aumentam progressivamente, a partir da velocidade dos inimigos, distância das plataformas e adição de obstáculos, como espinhos. Durante o percurso, o jogador deve administrar as vidas disponíveis e utilizar as mecânicas de movimentação para alcançar o final de cada etapa.



## Demonstração do jogo

A seguir, são apresentadas algumas capturas de tela das fases e das principais telas desenvolvidas no projeto.

### Fase 1

![Fase 1](Prints/fase1.png)

### Fase 2

![Fase 2](Prints/fase2.png)

### Fase 3

![Fase 3](Prints/fase3.png)

### Tela de Game Over

![Game Over](Prints/tela_gameover.png)

### Tela final

![Tela final](Prints/tela_final.png)



## Mecânicas principais

- **Movimentação:** deslocamento horizontal pela fase.
- **Corrida:** aumento da velocidade de movimentação.
- **Salto:** pulo que permite atravessar obstáculos e alcançar plataformas.
- **Escalada:** permite subir e descer por escadas.
- **Coleta de flores:** itens coletáveis que aumentam a pontuação.
- **Interação com inimigos:** a personagem pode receber dano ao encostar nos inimigos ou eliminá-los ao saltar sobre eles.
- **Obstáculos:** espinhos que causam dano quando a personagem entra em contato.
- **Game Over:** ocorre quando todas as vidas são perdidas, permitindo reiniciar a fase.



## Controles

| Ação | Tecla |
|---|---|
| Movimentar para a esquerda | A / Seta esquerda |
| Movimentar para a direita | D / Seta direita |
| Pular | Espaço |
| Correr | Shift esquerdo |
| Subir e descer escadas | W / S ou setas para cima e para baixo |



## Requisitos e tecnologias utilizadas

- **Engine:** Unity 6 (versão utilizada: 6000.0.85f2).
- **Linguagem de programação:** C#.
- **Desenvolvimento:** Unity Editor e Visual Studio Code.



## Instruções de execução

1. Clone ou baixe este repositório.
2. Abra o Unity Hub.
3. Selecione a opção para adicionar ou abrir um projeto existente.
4. Selecione a pasta raiz do projeto.
5. Abra o projeto utilizando a versão Unity 6000.0.85f2.
6. No painel Project, localize a pasta de cenas e abra a cena inicial do jogo; "Level 1".
7. Clique em **Play** no Unity Editor para iniciar a execução.



## Elementos visuais

Todos os elementos visuais utilizados nesse projeto, incluindo personagens, cenários, plataformas, objetos e demais sprites, foram desenhados e desenvolvidos por mim, a autora do projeto, utilizando pixel art. Portanto, os assets visuais são de autoria própria não tendo utilização de assets gráficos ou sprites de terceiros.



## Elementos sonoros; áudios, efeitos e música

Os áudios utilizados no projeto foram obtidos de fontes externas e são utilizados para complementar a ambientação e fornecer feedback durante a jogabilidade. Todos os arquivos utilizados foram baixados a partir de plataformas de distribuição gratuita e estão de acordo com as diretrizes do site e dos respectivos criadores.

- **Música de fundo:** Candy Day by Haruta -- https://opengameart.org/content/candy-day. -- License: Creative Commons 0
- **Som de pulo:** Jump Sound 3 by LazyLizard95 -- https://freesound.org/s/738257/ -- License: Creative Commons 0
- **Som de dano:** Jump Sound by LazyLizard95 -- https://freesound.org/s/738255/ -- License: Creative Commons 0
- **Som de coleta:** item-pickup-v2.wav by DeltaCode -- https://freesound.org/s/678385/ -- License: Creative Commons 0
- **Som de eliminação de inimigo:** Echoing Retro Impact by IndyArts -- https://freesound.org/s/756357/ -- License: Creative Commons 0
- **Som de Game Over:** Game Over Arcade by Mountain_Man -- https://freesound.org/s/382310/ -- License: Creative Commons 0



## Licença

- Este projeto está licenciado sob a licença MIT:

Copyright 2026 Lais

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
