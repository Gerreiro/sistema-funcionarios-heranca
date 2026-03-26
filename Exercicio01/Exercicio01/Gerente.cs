class Gerente : Funcionario
{
    public double Bonus {  get; private set; }

    public Gerente(string nome, string cpf, double salarioBase, double bonus) : base(nome, cpf, salarioBase)
    {
        Bonus = bonus;
    }

    public override double CalcularSalario(double salarioFinal)
    {
        return salarioFinal = SalarioBase + Bonus;
    }

    public override string ExibirDados()
    {
        return $"bonus: {Bonus}";
    }
}