# Salários de Funcionários

Este projeto é a resolução de um exercício de fixação sobre listas, proposto no curso **C# COMPLETO Programação Orientada a Objetos** do professor Nélio Alves na Udemy.

- **Curso:** [C# COMPLETO Programação Orientada a Objetos](https://www.udemy.com/course/programacao-orientada-a-objetos-csharp/)
- **Capítulo:** 6 - Comportamento de memória, array e listas

## Enunciado do Problema

> Fazer um programa para ler um número inteiro N e depois os dados (id, nome e salario) de N funcionários. Não deve haver repetição de id.
>
> Em seguida, efetuar o aumento de X por cento no salário de um determinado funcionário. Para isso, o programa deve ler um id e o valor X. Se o id informado não existir, mostrar uma mensagem e abortar a operação. Ao final, mostrar a listagem atualizada dos funcionários, conforme exemplos.
>
> Lembre-se de aplicar a técnica de encapsulamento para não permitir que o salário possa ser mudado livremente. Um salário só pode ser aumentado com base em uma operação de aumento por porcentagem dada.

## Diagrama de Classe

![Diagrama de Classe](./assets/diagrama-de-classe.webp)

## Como Rodar o Projeto Localmente

Para executar este projeto, você precisará ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.

1.  **Clone o repositório:**
  ```bash
  git clone https://github.com/ericssendelima/salarios-funcionarios.git
  ```

2.  **Navegue até a pasta do projeto:**
  ```bash
  cd SalariosFuncionarios
  ```

3.  **Execute o projeto:**
  ```bash
  dotnet run
  ```