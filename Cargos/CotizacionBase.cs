// Componente concreto: monto + interés según la estrategia del tipo de crédito.
public class CotizacionBase : ICotizacion
{
    private readonly ITipoCredito _tipo;

    public CotizacionBase(ITipoCredito tipo, decimal monto, int meses)
    {
        _tipo = tipo;
        Monto = monto;
        Meses = meses;
    }

    public decimal Monto { get; }
    public int Meses { get; }
    public string Detalle => _tipo.Nombre;
    public decimal Total => Monto + _tipo.CalcularInteres(Monto, Meses);
}
