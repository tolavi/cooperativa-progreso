public class CreditoVivienda : ITipoCredito
{
    public string Nombre => "VIVIENDA";

    public decimal CalcularInteres(decimal monto, int meses)
    {
        return monto * 0.08m * meses / 12;
    }
}
