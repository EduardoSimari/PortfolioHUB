using System;
using System.Collections.Generic;

namespace SistemaCadastro
{
    /// <summary>
    /// Sistema simples de cadastro de usuários em C#.
    /// Demonstra uso de classes, listas e POO básica.
    /// Autor: Eduardo Simari
    /// </summary>
    class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public int Idade { get; set; }

        public Usuario(int id, string nome, string email, int idade)
        {
            Id = id;
            Nome = nome;
            Email = email;
            Idade = idade;
        }

        public void ExibirInfo()
        {
            Console.WriteLine($"[{Id}] {Nome} | {Email} | {Idade} anos");
        }
    }

    class Program
    {
        static List<Usuario> usuarios = new List<Usuario>();
        static int proximoId = 1;

        static void Main(string[] args)
        {
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n=== SISTEMA DE CADASTRO ===");
                Console.WriteLine("1. Cadastrar usuário");
                Console.WriteLine("2. Listar usuários");
                Console.WriteLine("3. Remover usuário");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": Cadastrar(); break;
                    case "2": Listar(); break;
                    case "3": Remover(); break;
                    case "0": executando = false; break;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            }

            Console.WriteLine("Programa encerrado.");
        }

        static void Cadastrar()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            usuarios.Add(new Usuario(proximoId++, nome, email, idade));
            Console.WriteLine("Usuário cadastrado com sucesso!");
        }

        static void Listar()
        {
            if (usuarios.Count == 0)
            {
                Console.WriteLine("Nenhum usuário cadastrado.");
                return;
            }

            Console.WriteLine("\n--- Usuários cadastrados ---");
            foreach (var u in usuarios)
            {
                u.ExibirInfo();
            }
        }

        static void Remover()
        {
            Console.Write("ID do usuário a remover: ");
            int id = int.Parse(Console.ReadLine());

            Usuario alvo = usuarios.Find(u => u.Id == id);
            if (alvo != null)
            {
                usuarios.Remove(alvo);
                Console.WriteLine("Usuário removido.");
            }
            else
            {
                Console.WriteLine("Usuário não encontrado.");
            }
        }
    }
}
