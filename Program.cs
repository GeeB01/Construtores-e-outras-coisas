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
        if(Saldo < 0) 
        {
            Console.WriteLine("Saldo não pode ser negativo. Valor inicial definido como 0");
            Saldo = 0;
            return;
        }
    }
    public ContaBancaria(string titular)
    {
        Titular = titular;
        Saldo = 0;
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
        string var1; 
        double var2;
        Console.WriteLine("Digite o nome do titular");
        var1 = Console.ReadLine();
        Console.WriteLine("Digite valor de saldo inicial");
        var2 = double.Parse(Console.ReadLine());
        ContaBancaria conta1 = new ContaBancaria(var1,var2);

        Console.WriteLine("Digite o nome do titular");
        var1 = Console.ReadLine();
        ContaBancaria conta2 = new ContaBancaria(var1);

        Console.WriteLine($"Nome do Titular :{conta1.Titular}\nSaldo:{conta1.Saldo}");
        Console.WriteLine("Escolha valor para depositar");
        var2 = double.Parse(Console.ReadLine());
        conta1.Depositar(var2);
        Console.WriteLine($"Saldo atualizado é de:{conta1.Saldo}");
        Console.WriteLine($"Nome do Titular :{conta2.Titular}\nSaldo restante:{conta2.Saldo}");

    }


}