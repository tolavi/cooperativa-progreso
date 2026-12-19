// Cambio 1: nuevo tipo de crédito. Solo se agrega esta clase; Cotizar no se modifica.
public class CreditoEducativo : ITipoCredito
{
    public string Nombre => "EDUCATIVO";

    public decimal CalcularInteres(decimal monto, int meses)
    {
        return monto * 0.06m * meses / 12;
    }
}
