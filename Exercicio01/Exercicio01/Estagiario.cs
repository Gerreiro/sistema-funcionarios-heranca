class Estagiario : Funcionario
{
    public int HorasTrabalhadas {  get; private set; }
    public double ValorPorHora {  get; private set; }

    public Estagiario(string nome, string cpf, double salarioBase, int horasTrabalhadas, double valorPorHora) : base(nome, cpf, salarioBase)
    {
        HorasTrabalhadas = horasTrabalhadas;
        ValorPorHora = valorPorHora;
    }

    public override double CalcularSalario(double salarioFinal)
    {
       return salarioFinal = HorasTrabalhadas * ValorPorHora;
    }

    public override string ExibirDados()
    {
        return $"Horas trabalhadas: {HorasTrabalhadas}, Salario: {ValorPorHora}";
    }
}