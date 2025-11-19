using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio_3
{
    public class Biblioteca
    {


        public List<Livro> Livros {get; set;} = [];

       


        public void AdicionarLivro(Livro livro)
        {
            
            this.Livros.Add((livro));

        }

        public void Listarlivros()
        {
            foreach(Livro livro in Livros)
            {
                Console.WriteLine($"Id: {livro.Id} ,Titulo: {livro.Titulo}, Autor: {livro.Autor}, Ano: {livro.AnoPublicacao}");
            }
        }

        public void BuscarPorId(int id)
        {
            bool livroExiste = false;
            foreach(Livro livro in Livros)
            {
                if(livro.Id == id)
                {
                    Console.WriteLine($"Id: {livro.Id} ,Titulo: {livro.Titulo}, Autor: {livro.Autor}, Ano: {livro.AnoPublicacao}");
                    livroExiste = true;
                }

            }
            if(!livroExiste)
            {
                Console.WriteLine("Livro nao encontrado!");
            }

        }

        public void AtualizaLivro(int id, string novoTitulo,string novoAutor)
        {
            bool livroExiste = false;
            foreach (Livro livro in Livros)
            {
                if (livro.Id == id)
                {
                    livro.Titulo = novoTitulo;
                    livro.Autor = novoAutor;
                    livroExiste = true;
                }

            }
            if (!livroExiste)
            {
                Console.WriteLine("Livro nao encontrado!");
            }

        }

        public void RemoverLivro(int id)
        {
            bool livroExiste = false;
            Livro existe = null;
            foreach (Livro livro in Livros)
            {
                if (livro.Id == id)
                {
                    existe = livro;
                    livroExiste = true;
                }

            }
            if (!livroExiste)
            {
                Console.WriteLine("Livro nao encontrado!");
            }
            else
            {
                Livros.Remove(existe);
            }
        }

        public void QuantidadeLivros()
        {
            int Quantidade = 0;
            foreach(Livro livro in Livros)
            {
                Quantidade++;

            }
            Console.WriteLine("Quantidade de livros: " + Quantidade);
        }


    }
}
