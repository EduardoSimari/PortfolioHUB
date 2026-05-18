# Jogo de Adivinhação

> Mini-jogo de console em C# onde o computador sorteia um número e o jogador tenta acertar em até 7 tentativas.

## Sobre o projeto

Pequeno game que serviu para praticar **geração de números aleatórios** e **lógica de comparação** em C#. Foi um dos meus primeiros contatos com a classe `Random` e com a técnica de programação defensiva (validar entrada do usuário).

## Como executar

```bash
cd projetos/jogo-adivinhacao-csharp
dotnet run
```

## Regras do jogo

1. O computador sorteia um número entre **1 e 100**
2. Você tem **7 tentativas** para acertar
3. A cada tentativa o jogo te dá uma dica: "maior" ou "menor"
4. Se acertar antes das 7 tentativas, você vence! 🎉

## Exemplo de uso

```
=== JOGO DE ADIVINHAÇÃO ===
Pense rápido: estou pensando em um número entre 1 e 100.

Tentativa 1/7 - Seu palpite: 50
⬇️  Menor! Tente um número menor.

Tentativa 2/7 - Seu palpite: 25
⬆️  Maior! Tente um número maior.

Tentativa 3/7 - Seu palpite: 37
🎉 PARABÉNS! Você acertou em 3 tentativa(s)!
```

## Conceitos aplicados

- ✅ Classe `Random` para sorteio
- ✅ Loop `while` com múltiplas condições
- ✅ Validação com `int.TryParse`
- ✅ Constantes (`const int`)
- ✅ Estruturas condicionais aninhadas

## Próximas melhorias

- [ ] Níveis de dificuldade (fácil, médio, difícil)
- [ ] Ranking de melhores tentativas
- [ ] Modo multiplayer (2 jogadores)

---

[← Voltar para o repositório principal](../../README.md)
