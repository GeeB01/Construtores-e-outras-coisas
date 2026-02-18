class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    public Pessoa(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

}
class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }

    public Produto(string nome, double preco)
    {
        Nome = nome;
        Preco = preco;
    }
}
class Usuario
{
    public string Nome { get; set; }
    public string Senha { get; set; }

    public Usuario(string nome, string senha)
    {
        Nome = nome;
        Senha = senha;
    }
}

class ContaBancaria
{
    public string Titular { get; set; }
    public double Saldo { get; set; }

    public ContaBancaria(string titular, double saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }
}
class Program
{
    static void Cadastrar()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        Console.Write("Digite a senha: ");
        string senha = Console.ReadLine();

        usuarios.Add(new Usuario(nome, senha));

        Console.WriteLine("Usuário cadastrado!");
    }

    static void MostrarUsuarios()
    {
        Console.WriteLine("Usuarios");
        foreach (var u in usuarios)
        {
            Console.WriteLine(u.Nome);
        }
    }
    static List<Usuario> usuarios = new List<Usuario>();
    static void Main(string[] args)
    {
        Pessoa pessoa = new Pessoa("gabriel", 123);
        Pessoa pessoa2 = new Pessoa("Gabriella", 157);

        Produto produto = new Produto("mesa",15.35);

        produto.Preco = 12.99;
        produto.Nome = "Copo";

        pessoa.Nome = "Gabriel";
        pessoa.Idade = 29;

        pessoa2.Nome = "Gabriella";
        pessoa2.Idade = 29;

        Console.WriteLine(pessoa);
        Console.WriteLine(pessoa.Nome);
        Console.WriteLine(pessoa.Idade);
        Console.WriteLine(pessoa2.Nome);
        Console.WriteLine(pessoa2.Idade);
        Console.WriteLine(produto.Nome);
        Console.WriteLine(produto.Preco);

    }


}