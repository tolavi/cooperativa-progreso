// Cambio 2: nuevo cargo opcional. Se combina con los demás sin agregar parámetros a Cotizar.
public class SeguroIncendio : CargoDecorator
{
    public SeguroIncendio(ICotizacion cotizacion) : base(cotizacion) { }

    public override string Detalle => _cotizacion.Detalle + " + seguro contra incendio";
    public override decimal Total => _cotizacion.Total + Monto * 0.005m;
}
