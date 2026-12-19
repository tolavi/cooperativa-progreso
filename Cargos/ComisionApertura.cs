public class ComisionApertura : CargoDecorator
{
    public ComisionApertura(ICotizacion cotizacion) : base(cotizacion) { }

    public override string Detalle => _cotizacion.Detalle + " + comisión de apertura";
    public override decimal Total => _cotizacion.Total + 50;
}
