public class CreditoConsumo : ITipoCredito
{
    public string Nombre => "CONSUMO";

    public decimal CalcularInteres(decimal monto, int meses)
    {
        return monto * 0.18m * meses / 12;
    }
}
