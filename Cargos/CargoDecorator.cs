// Decorador abstracto: envuelve una cotización y le agrega un cargo.
public abstract class CargoDecorator : ICotizacion
{
    protected readonly ICotizacion _cotizacion;

    protected CargoDecorator(ICotizacion cotizacion)
    {
        _cotizacion = cotizacion;
    }

    public decimal Monto => _cotizacion.Monto;
    public int Meses => _cotizacion.Meses;
    public abstract string Detalle { get; }
    public abstract decimal Total { get; }
}
