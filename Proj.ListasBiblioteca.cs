using System;
using System.Collections.Generic;
using System.Linq;

class Emprestimo
{
    public DateTime DtEmprestimo { get; private set; }
    public DateTime? DtDevolucao { get; private set; }

    public Emprestimo()
    {
        DtEmprestimo = DateTime.Now;
        DtDevolucao = null;
    }

    public bool Devolver()
    {
        if (DtDevolucao == null)
        {
            DtDevolucao = DateTime.Now;
            return true;
        }
        return false;
    }

    public bool EstaAtivo()
    {
        return DtDevolucao == null;
    }

    public override string ToString()
    {
        string devol = DtDevolucao == null ? "Em aberto" : DtDevolucao.Value.ToShortDateString();
        return $"Empréstimo em {DtEmprestimo.ToShortDateString()} - Devolução: {devol}";
    }
}

class Exemplar
{
    public int Tombo { get; private set; }
    private List<Emprestimo> emprestimos;

    public Exemplar(int tombo)
    {
        Tombo = tombo;
        emprestimos = new List<Emprestimo>();
    }

    public bool Emprestar()
    {
        if (Disponivel())
        {
            emprestimos.Add(new Emprestimo());
            return true;
        }
        return false;
    }

    public bool Devolver()
    {
        Emprestimo emp = emprestimos.LastOrDefault(e => e.EstaAtivo());
        if (emp != null)
        {
            emp.Devolver();
            return true;
        }
        return false;
    }

    public bool Disponivel()
    {
        Emprestimo emp = emprestimos.LastOrDefault();
        return emp == null || !emp.EstaAtivo();
    }

    public int QtdeEmprestimos()
    {
        return emprestimos.Count;
    }

    public List<Emprestimo> GetEmprestimos()
    {
        return emprestimos;
    }

    public override string ToString()
    {
        string status = Disponivel() ? "Disponível" : "Emprestado";
        return $"Tombo: {Tombo} - {status} - Total de empréstimos: {QtdeEmprestimos()}";
    }
}

class Livro
{
    public int Isbn { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public string Editora { get; private set; }
    private List<Exemplar> exemplares;

    public Livro(int isbn, string titulo, string autor, string editora)
    {
        Isbn = isbn;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        exemplares = new List<Exemplar>();
    }

    public void AdicionarExemplar(Exemplar exemplar)
    {
        exemplares.Add(exemplar);
    }

    public int QtdeExemplares()
    {
        return exemplares.Count;
    }

    public int QtdeDisponiveis()
    {
        return exemplares.Count(e => e.Disponivel());
    }

    public int QtdeEmprestimos()
    {
        return exemplares.Sum(e => e.QtdeEmprestimos());
    }

    public double PercDisponibilidade()
    {
        if (QtdeExemplares() == 0) return 0;
        return (double)QtdeDisponiveis() / QtdeExemplares() * 100;
    }

    public List<Exemplar> GetExemplares()
    {
        return exemplares;
    }

    public override string ToString()
    {
        return $"ISBN: {Isbn}\nTítulo: {Titulo}\nAutor: {Autor}\nEditora: {Editora}\n" +
               $"Exemplares: {QtdeExemplares()}, Disponíveis: {QtdeDisponiveis()}, " +
               $"Empréstimos: {QtdeEmprestimos()}, Disponibilidade: {PercDisponibilidade():F2}%";
    }

    public override bool Equals(object obj)
    {
        if (obj == null || !(obj is Livro)) return false;
        Livro l = (Livro)obj;
        return this.Isbn == l.Isbn;
    }

    public override int GetHashCode()
    {
        return Isbn.GetHashCode();
    }
}

class Livros
{
    private List<Livro> acervo;

    public Livros()
    {
        acervo = new List<Livro>();
    }

    public void Adicionar(Livro livro)
    {
        if (!acervo.Contains(livro))
            acervo.Add(livro);
    }

    public Livro Pesquisar(Livro livro)
    {
        return acervo.Find(l => l.Equals(livro));
    }
}

class Program
{
    static void Main()
    {
        Livros biblioteca = new Livros();
        int opcao;

        do
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Adicionar livro");
            Console.WriteLine("2. Pesquisar livro (sintético)");
            Console.WriteLine("3. Pesquisar livro (analítico)");
            Console.WriteLine("4. Adicionar exemplar");
            Console.WriteLine("5. Registrar empréstimo");
            Console.WriteLine("6. Registrar devolução");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("ISBN: ");
                    int isbn = int.Parse(Console.ReadLine());
                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();
                    Console.Write("Autor: ");
                    string autor = Console.ReadLine();
                    Console.Write("Editora: ");
                    string editora = Console.ReadLine();

                    biblioteca.Adicionar(new Livro(isbn, titulo, autor, editora));
                    Console.WriteLine("Livro adicionado!");
                    break;

                case 2:
                    Console.Write("ISBN do livro: ");
                    int isbnPesq = int.Parse(Console.ReadLine());
                    Livro livroS = biblioteca.Pesquisar(new Livro(isbnPesq, "", "", ""));
                    if (livroS != null)
                        Console.WriteLine(livroS);
                    else
                        Console.WriteLine("Livro não encontrado.");
                    break;

                case 3:
                    Console.Write("ISBN do livro: ");
                    int isbnAna = int.Parse(Console.ReadLine());
                    Livro livroA = biblioteca.Pesquisar(new Livro(isbnAna, "", "", ""));
                    if (livroA != null)
                    {
                        Console.WriteLine(livroA);
                        foreach (var ex in livroA.GetExemplares())
                        {
                            Console.WriteLine("  " + ex);
                            foreach (var emp in ex.GetEmprestimos())
                                Console.WriteLine("     " + emp);
                        }
                    }
                    else
                        Console.WriteLine("Livro não encontrado.");
                    break;

                case 4:
                    Console.Write("ISBN do livro: ");
                    int isbnEx = int.Parse(Console.ReadLine());
                    Livro livroE = biblioteca.Pesquisar(new Livro(isbnEx, "", "", ""));
                    if (livroE != null)
                    {
                        Console.Write("Tombo do exemplar: ");
                        int tombo = int.Parse(Console.ReadLine());
                        livroE.AdicionarExemplar(new Exemplar(tombo));
                        Console.WriteLine("Exemplar adicionado!");
                    }
                    else
                        Console.WriteLine("Livro não encontrado.");
                    break;

                case 5:
                    Console.Write("ISBN do livro: ");
                    int isbnEmp = int.Parse(Console.ReadLine());
                    Livro livroEmp = biblioteca.Pesquisar(new Livro(isbnEmp, "", "", ""));
                    if (livroEmp != null)
                    {
                        Console.Write("Tombo do exemplar: ");
                        int tomboEmp = int.Parse(Console.ReadLine());
                        Exemplar ex = livroEmp.GetExemplares().Find(x => x.Tombo == tomboEmp);
                        if (ex != null && ex.Emprestar())
                            Console.WriteLine("Empréstimo registrado!");
                        else
                            Console.WriteLine("Exemplar não disponível.");
                    }
                    else
                        Console.WriteLine("Livro não encontrado.");
                    break;

                case 6:
                    Console.Write("ISBN do livro: ");
                    int isbnDev = int.Parse(Console.ReadLine());
                    Livro livroDev = biblioteca.Pesquisar(new Livro(isbnDev, "", "", ""));
                    if (livroDev != null)
                    {
                        Console.Write("Tombo do exemplar: ");
                        int tomboDev = int.Parse(Console.ReadLine());
                        Exemplar ex = livroDev.GetExemplares().Find(x => x.Tombo == tomboDev);
                        if (ex != null && ex.Devolver())
                            Console.WriteLine("Devolução registrada!");
                        else
                            Console.WriteLine("Exemplar não encontrado ou já devolvido.");
                    }
                    else
                        Console.WriteLine("Livro não encontrado.");
                    break;
            }

        } while (opcao != 0);
    }
}