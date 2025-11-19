

using Exercicio_3;

Biblioteca biblioteca = new Biblioteca();

Livro livro1 = new Livro(1, "Harry Potter", "JK R", 1997);
Livro livro2 = new Livro(2, "Senhor dos Aneis", "GGq", 2000);
Livro livro3 = new Livro(3, "Game of Thrones", "JD P", 2005);

biblioteca.AdicionarLivro(livro1);
biblioteca.AdicionarLivro(livro2);
biblioteca.AdicionarLivro(livro3);

biblioteca.Listarlivros();

biblioteca.AtualizaLivro(2, "Teste ", "Eu");

biblioteca.BuscarPorId(2);

biblioteca.RemoverLivro(2);

biblioteca.QuantidadeLivros();