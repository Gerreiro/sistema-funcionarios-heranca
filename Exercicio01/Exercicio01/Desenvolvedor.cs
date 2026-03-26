class Desenvolvedor : Funcionario
{
    public int HorasExtras {  get; private set; }
    public double ValorHoraExtra { get; private set; }

    public Desenvolvedor(string nome, string cpf, double salarioBase, int horasExtras, double valorHoraExtra) : base(nome, cpf, salarioBase)
    {
        HorasExtras = horasExtras;
        ValorHoraExtra = valorHoraExtra;
    }

    public override double CalcularSalario(double salarioFinal)
    {
        return salarioFinal = SalarioBase + (HorasExtras * ValorHoraExtra);
    }

    public override string ExibirDados()
    {
        return $"Toral por Hora Extra: {ValorHoraExtra}";
    }
}
