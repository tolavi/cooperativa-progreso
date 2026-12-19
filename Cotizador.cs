// El cotizador ya no conoce tipos de crédito ni cargos: solo arma el texto de la cotización.
public class Cotizador
{
    public string Cotizar(ICotizacion cotizacion)
    {
        decimal total = cotizacion.Total;
        return $"{cotizacion.Detalle}: total Bs {total:0.00}, cuota Bs {total / cotizacion.Meses:0.00}";
    }
}
