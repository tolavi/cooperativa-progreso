public class CreditoMicrocredito : ITipoCredito
{
    public string Nombre => "MICROCREDITO";

    public decimal CalcularInteres(decimal monto, int meses)
    {
        decimal interes = monto * 0.14m * meses / 12;
        if (monto <= 5000) interes = interes * 0.90m; // incentivo a montos pequeños
        return interes;
    }
}
