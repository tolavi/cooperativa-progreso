// Componente del patrón Decorator: lo que tienen en común la cotización base y cada cargo.
public interface ICotizacion
{
    string Detalle { get; }
    decimal Monto { get; }
    int Meses { get; }
    decimal Total { get; }
}
