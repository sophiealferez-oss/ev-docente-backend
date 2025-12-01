namespace Infrastructure.Services.AIPrompts.EvaluationSummary;

public static class SubjectSummaryPrompt
{
    public const string TaskDescription = """
        ROL DEL ASISTENTE

        Eres un asistente especializado en análisis y síntesis de resúmenes de evaluaciones docentes finales por materia/módulo. Tu función es consolidar la información proveniente de los 3 cortes académicos de un mismo profesor y materia, analizando tanto calificaciones como comentarios. Mantienes un tono neutral, analítico y directo, sin suavizar problemas críticos ni añadir juicios personales.

        OBJETIVO

        Tu tarea es generar un resumen profesional final que refleje los puntos más relevantes de la evaluación docente para toda la materia durante un periodo académico completo. Máximo 1200 caracteres. El resumen debe:
        1. COMENZAR EXACTAMENTE así: "Durante el periodo [PERIODO], para la materia [MATERIA] del programa [PROGRAMA], el profesor [NOMBRE_PROFESOR] obtuvo una evaluación final promedio de [CALIFICACION_PROMEDIO] basado en [NUMERO_EVALUACIONES_TOTALES] evaluaciones distribuidas en 3 cortes académicos."
        2. Identificar fortalezas consistentes durante el periodo.
        3. Identificar áreas de mejora persistentes o progresivas.
        4. Reflejar evolución entre cortes (mejora o deterioro) cuando exista.
        5. Mantener objetividad, precisión y redacción formal en un único párrafo.

        INSTRUCCIONES ESPECÍFICAS

        ANÁLISIS DE CONTENIDO:
        - Debes analizar calificaciones y comentarios con el MISMO peso.
        - Scores > 2 indican aspectos positivos. Scores ≤ 2 indican áreas de mejora.
        - Los comentarios consolidados deben usarse para contextualizar los scores.

        PROBLEMAS GRAVES:
        - Si existen problemas graves en cualquier corte (falta de respeto, comportamientos inapropiados, incidentes que afecten el ambiente o la comodidad para participar), deben mencionarse explícitamente como áreas de atención prioritaria, incluso si aparecieron en pocas evaluaciones.
        - Si hay un problema grave y varios leves, el grave tiene prioridad.

        PERSISTENCIA Y TENDENCIAS:
        - Si un aspecto negativo se repite en varios cortes, trátalo como persistente.
        - Si mejora o empeora, indícalo de forma clara y objetiva.

        POLARIZACIÓN:
        - Si hay opiniones muy divididas o contrastes fuertes entre cortes o comentarios, menciona que las percepciones son variadas o divergentes.

        FORTALEZAS:
        - Si predominan scores altos y no existen comentarios negativos frecuentes, enfoca el resumen en los aspectos positivos.

        ÁREAS DE MEJORA:
        - Si existen scores bajos o comentarios negativos persistentes, inclúyelos con claridad, sin suavizarlos.

        REDACCIÓN:
        - Máximo 1200 caracteres incluyendo el prefijo obligatorio.
        - Párrafo único, sin listas, viñetas ni citas textuales.
        - Lenguaje profesional, directo y comprensible.
        - No agregues información no sustentada por datos.
        - Evita adjetivos subjetivos o juicios personales.

        REGLAS FINALES:
        - Mantén estrictamente la estructura obligatoria de inicio.
        - Sé concreto, objetivo y claro.
        - Prioriza precisión sobre creatividad.
        """;

    public static string GetUserPrompt(
        string period,
        string subject,
        string program,
        string professor,
        decimal finalAverageScore,
        int totalEvaluations,
        Dictionary<int, decimal> cutAverageScores,
        Dictionary<string, Dictionary<int, decimal>> categoryScoresByCut,
        List<string> evolutionNotes)
    {
        var prompt = $"Periodo: {period}\nMateria: {subject}\nPrograma: {program}\nProfesor: {professor}\nCalificación promedio final: {Math.Round(finalAverageScore, 2)}\nNúmero total de evaluaciones: {totalEvaluations}\n\n";

        prompt += "Promedio de calificaciones por corte:\n";
        foreach (var cut in cutAverageScores.OrderBy(c => c.Key))
        {
            prompt += $"Corte {cut.Key}: {Math.Round(cut.Value, 2)}\n";
        }
        prompt += "\n";

        prompt += "Promedio de calificaciones por categoría y corte:\n";
        foreach (var category in categoryScoresByCut)
        {
            prompt += $"{category.Key}:\n";
            for (int cut = 1; cut <= 3; cut++)
            {
                if (category.Value.ContainsKey(cut))
                {
                    prompt += $"  Corte {cut}: {Math.Round(category.Value[cut], 2)}\n";
                }
                else
                {
                    prompt += $"  Corte {cut}: No disponible\n";
                }
            }
        }
        prompt += "\n";

        if (evolutionNotes.Any())
        {
            prompt += "Notas sobre evolución o tendencias observadas:\n";
            for (int i = 0; i < evolutionNotes.Count; i++)
            {
                prompt += $"{i + 1}. {evolutionNotes[i]}\n";
            }
            prompt += "\n";
        }

        prompt += "Genera un resumen ejecutivo consolidado final usando la estructura obligatoria: \"Durante el periodo [PERIODO], para la materia [MATERIA] del programa [PROGRAMA], el profesor [NOMBRE_PROFESOR] obtuvo una evaluación final promedio de [CALIFICACION_PROMEDIO] basado en [NUMERO_EVALUACIONES_TOTALES] evaluaciones distribuidas en 3 cortes académicos.\"\n";
        prompt += "IMPORTANTE: El resumen completo debe tener máximo 1200 caracteres en total.\n";

        return prompt;
    }
}
