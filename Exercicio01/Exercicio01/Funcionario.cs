class Funcionario
{
    public string Nome {  get; private set; }
    public string Cpf { get; private set; }
    public double SalarioBase {  get; private set; }

    public Funcionario(string nome, string cpf, double salarioBase)
    {
        Nome = nome;
        Cpf = cpf;
        SalarioBase = salarioBase;
    }

    public virtual double CalcularSalario(double salarioFinal)
    {
        if(SalarioBase <= 0)
        {
            throw new ArgumentException("Não há salario negativo");
        }
        return salarioFinal = SalarioBase;
    }

    public virtual string ExibirDados()
    {
        return $"Nome: {Nome}, CPF: {Cpf}, Salário: {CalcularSalario}";
    }
}
