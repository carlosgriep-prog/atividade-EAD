using System.Text.Json.Serialization;




interface Ilogger{
    void log(string message);
}


delegate int Calculate(int a, int b);



class contaBanco
{
    private string nome{ get; set; }
    private readonly Ilogger logger;
    private decimal saldo;
    public string Branch { get; set; }

    public string Name { get{ return nome; } }
    public decimal Balance { get { return saldo; } }

    [JsonConstructor]
    public contaBanco(string name, decimal balance)
        : this(name, balance, new ConsoleLogger())
    {
    }

    public contaBanco(string nome, decimal saldo, Ilogger logger)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome Invalido.", nameof(nome));
        }

        if (saldo < 0)
        {
            throw new Exception("Saldo não pode ser negativo");
        }

        this.nome = nome;
        this.saldo = saldo;
        this.logger = logger;
    }

    public void Depositar(decimal amontoado)
    {
        if (amontoado <= 0)
        {
            logger.log($"Não é possivel depositar {amontoado} na conta de {nome}");
            return;
        }
        saldo += amontoado;
    }

    public decimal GetSaldo(){
        return saldo;
    }
}



class FileLogger : Ilogger
{
    private readonly string filePath;
    public FileLogger(string filePath)
    {
        this.filePath = filePath;
    }

    public void log(string message)
    {
        File.AppendAllText(filePath, $"{message}{Environment.NewLine}");
    }
}

class ConsoleLogger : Ilogger
{
    public void log(string message)
    {
        Console.WriteLine("LOGGER: " + message);
    }
}



class DataStore<T>
{
    public T Value { get; set; }
}





class Program
{
    static void Main()
    {

        int[] numbers = {1,4,8,10,42};
        var n = numbers.OrderByDescending(num => num);

        var accounts = new List<contaBanco>{
            new contaBanco("Fredi", 100){Branch="123"},
            new contaBanco("Mariana",50){Branch="321"},
            new contaBanco("Isabella",50){Branch="321"}
        };

        var acc = accounts.GroupBy(account => account.Branch);
        foreach(var g in acc)
        {
            Console.WriteLine("Agência: "+g.Key);
            Console.WriteLine("----");
            foreach (var conta in g)
            {
                Console.WriteLine($"{conta.Name} possui ${conta.Balance}");
            }
            Console.WriteLine("----");
        }

        var nameQuery = accounts.Select(a => new { a.Name, a.Branch });
        var test = Enumerable.Empty<int>();
        var range = Enumerable.Range(0,26).Select(x => (char)('a'+x));

        RunAsync().GetAwaiter().GetResult();

        var multiply = (int a, int b)=>a*b;
        Run(multiply);

        var printString = (string texto)=> Console.WriteLine(texto);
        printString("Testando lambda string");

    }

    static async Task RunAsync()
    {
        Console.WriteLine("Executando...");
        var task = Task.Run(() => {
            Thread.Sleep(5000);
            Console.WriteLine("Acordou..");
            return 42;
        });

        var result = await task;
        Console.WriteLine("Pronto");
        Console.WriteLine(result);
        Console.WriteLine();
    }

    static void Run(Func<int,int,int> calc)
    {
        Console.WriteLine(calc(10,5));
    }

    static int Multiply(int x, int y){
        return x*y;
    }

    static int Sum(int a,int b){
        return a+b;
    }

}
