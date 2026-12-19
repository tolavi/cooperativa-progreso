// Patrón Strategy: cada tipo de crédito encapsula su propia forma de calcular el interés.
public interface ITipoCredito
{
    string Nombre { get; }
    decimal CalcularInteres(decimal monto, int meses);
}
