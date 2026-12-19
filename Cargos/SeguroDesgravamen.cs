public class SeguroDesgravamen : CargoDecorator
{
    public SeguroDesgravamen(ICotizacion cotizacion) : base(cotizacion) { }

    public override string Detalle => _cotizacion.Detalle + " + seguro de desgravamen";
    public override decimal Total => _cotizacion.Total + Monto * 0.01m;
}
