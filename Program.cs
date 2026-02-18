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
    public double Preco { get; private set; }

    public Produto(string nome, double preco)
    {
        Nome = nome;
        Preco = preco;

        if(Preco < 0)
        {
            Console.WriteLine("preço invalido");
            return;
        }
    }
}
class Usuario
{
    public string Nome { get; set; }
    private string Senha { get; set; }

    public Usuario(string nome, string senha)
    {
        Nome = nome;
        Senha = senha;
    }
    
    public bool ValidarSenha(string senha)
    {
        return Senha == senha;
    }
}

class ContaBancaria
{
    public string Titular { get; private set; }
    public double Saldo { get; private set; }

    public ContaBancaria(string titular, double saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }

    public void Depositar(double valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("Valor invalido");
            return;
        }
        Saldo += valor;
    }

    public void Sacar(double valor)
    {
        if (valor > Saldo)
        {
            Console.WriteLine("valor insuficiente");
            return;
        }
        Saldo -= valor;
    }
}

class Aluno
{
    public string Nome { get; private set; }
    public double Nota {  get; private set; }

    public Aluno(string nome, double nota)
    {
        Nome = nome;
        Nota = nota;

        if (nota < 0 || nota > 10 )
        {
            throw new ArgumentException("Nota deve ser entre 0 e 10 ");

        Nome = nome;
        Nota = nota;
            
        }
        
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

        Produto produto = new Produto("mesa",-15.35);

        Usuario u = new Usuario("alguma coisa", "15789");

        Aluno alice = new Aluno("Algo", 10);

        Console.WriteLine(u.ValidarSenha("15789"));
        Console.WriteLine(alice.Nome);
        Console.WriteLine(produto.Preco);
    }


}