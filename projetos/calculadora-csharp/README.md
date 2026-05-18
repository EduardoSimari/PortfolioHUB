# Calculadora em C#

> Aplicação de console que realiza as 4 operações matemáticas básicas com tratamento de erros.

## Sobre o projeto

Esta calculadora é um dos meus primeiros projetos em C#. O objetivo foi praticar:

- Entrada e saída no console (`Console.WriteLine` / `Console.ReadLine`)
- Conversão de tipos (`double.Parse`)
- Estrutura `switch case`
- Laços de repetição (`while`)
- Tratamento básico de erros (divisão por zero)

## Como executar

### Pré-requisitos
- [.NET SDK](https://dotnet.microsoft.com/download) instalado

### Passos
```bash
# 1. Entre na pasta do projeto
cd projetos/calculadora-csharp

# 2. Execute
dotnet run
```

Ou abra o arquivo `Program.cs` direto no **Visual Studio** e aperte `F5`.

## Exemplo de uso

```
=== CALCULADORA EM C# ===
Autor: Eduardo Simari

Digite o primeiro número: 10
Digite a operação (+, -, *, /): *
Digite o segundo número: 5

Resultado: 10 * 5 = 50

Deseja fazer outra conta? (s/n): n
Obrigado por usar a calculadora!
```

## Conceitos aplicados

- ✅ Estruturas condicionais
- ✅ Loop `while`
- ✅ Manipulação de strings
- ✅ Validação de entrada
- ✅ Boas práticas de comentário

## Próximas melhorias

- [ ] Adicionar operações avançadas (potência, raiz)
- [ ] Histórico de operações
- [ ] Interface gráfica com Windows Forms

---

[← Voltar para o repositório principal](../../README.md)
