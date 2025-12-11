using ErrorOr;

namespace Domain.ValueObjects;

/// <summary>
/// Representa una ventana de tiempo para programación de evaluaciones.
/// Garantiza que EndUtc siempre sea mayor que StartUtc.
/// </summary>
public sealed record EvaluationScheduleWindow
{
    public DateTime StartUtc { get; }
    public DateTime EndUtc { get; }

    /// <summary>
    /// Constructor privado. Usar Create() para instanciar con validaciones.
    /// </summary>
    private EvaluationScheduleWindow(DateTime startUtc, DateTime endUtc)
    {
        StartUtc = startUtc;
        EndUtc = endUtc;
    }

    /// <summary>
    /// Factory method para crear una ventana de evaluación con validaciones.
    /// </summary>
    /// <param name="startUtc">Fecha/hora de inicio en UTC</param>
    /// <param name="endUtc">Fecha/hora de fin en UTC</param>
    /// <returns>ErrorOr con la ventana creada o error de validación</returns>
    public static ErrorOr<EvaluationScheduleWindow> Create(DateTime startUtc, DateTime endUtc)
    {
        if (endUtc <= startUtc)
        {
            return Error.Validation(
                "EvaluationScheduleWindow.InvalidRange",
                "La fecha de fin debe ser posterior a la fecha de inicio.");
        }

        return new EvaluationScheduleWindow(startUtc, endUtc);
    }

    /// <summary>
    /// Crea una ventana de evaluación sin validaciones (para casos donde ya se validó externamente).
    /// Usar con precaución.
    /// </summary>
    public static EvaluationScheduleWindow CreateUnsafe(DateTime startUtc, DateTime endUtc)
    {
        return new EvaluationScheduleWindow(startUtc, endUtc);
    }

    /// <summary>
    /// Duración de la ventana de evaluación.
    /// </summary>
    public TimeSpan Duration => EndUtc - StartUtc;

    /// <summary>
    /// Indica si una fecha/hora específica está dentro de la ventana.
    /// </summary>
    public bool Contains(DateTime dateTimeUtc) => dateTimeUtc >= StartUtc && dateTimeUtc <= EndUtc;

    /// <summary>
    /// Método de deconstrucción para permitir pattern matching y tuple deconstruction.
    /// </summary>
    public void Deconstruct(out DateTime startUtc, out DateTime endUtc)
    {
        startUtc = StartUtc;
        endUtc = EndUtc;
    }
}
