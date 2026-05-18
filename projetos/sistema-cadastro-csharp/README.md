# Sistema de Cadastro de Usuários

> Mini-CRUD em C# que permite cadastrar, listar e remover usuários em memória, aplicando conceitos de POO.

## Sobre o projeto

Sistema simples de console que serve como introdução prática à **Programação Orientada a Objetos** em C#. Aqui pratico:

- Criação de classes com propriedades (`get; set;`)
- Uso de `List<T>` para coleções
- Métodos estáticos e de instância
- Menu interativo com `switch case`
- Busca em listas com expressões lambda (`u => u.Id == id`)

## Como executar

```bash
cd projetos/sistema-cadastro-csharp
dotnet run
```

## Funcionalidades

| Opção | Ação |
|-------|------|
| 1 | Cadastrar novo usuário (nome, email, idade) |
| 2 | Listar todos os usuários |
| 3 | Remover usuário pelo ID |
| 0 | Sair do programa |

## Exemplo de uso

```
=== SISTEMA DE CADASTRO ===
1. Cadastrar usuário
2. Listar usuários
3. Remover usuário
0. Sair
Escolha: 1
Nome: Eduardo Simari
Email: eduardo@email.com
Idade: 22
Usuário cadastrado com sucesso!
```

## Conceitos aplicados

- ✅ Classes e objetos
- ✅ Propriedades automáticas
- ✅ Construtores
- ✅ Listas genéricas
- ✅ Expressões lambda
- ✅ Encapsulamento

## Próximas melhorias

- [ ] Persistir dados em arquivo (JSON ou TXT)
- [ ] Atualizar usuário existente
- [ ] Validar email com regex
- [ ] Migrar para banco de dados (SQLite)

---

[← Voltar para o repositório principal](../../README.md)
