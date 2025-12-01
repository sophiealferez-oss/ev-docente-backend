namespace Application.Common;

public static class QuestionOptionsService
{
    public static class FirstCutOptions
    {
        // Pregunta 1: ¿Cómo percibe el inicio de la clase en este módulo?
        public static readonly string[] Question1 = new[] { "Muy negativo", "Poco favorable", "Neutral", "Favorable", "Muy positivo" };

        // Pregunta 2: ¿El profesor explicó claramente la estructura y dinámica de la asignatura?
        public static readonly string[] Question2 = new[] { "Totalmente en desacuerdo", "En desacuerdo", "Ni de acuerdo ni en desacuerdo", "De acuerdo", "Totalmente de acuerdo" };

        // Pregunta 3: En las primeras sesiones, ¿los temas se comprendieron con facilidad?
        public static readonly string[] Question3 = new[] { "Muy difícil de comprender", "Algo difícil", "Regular", "Fácil de comprender", "Muy fácil de comprender" };

        // Pregunta 4: ¿El ambiente en clase se ha sentido respetuoso y agradable?
        public static readonly string[] Question4 = new[] { "Nada respetuoso", "Poco respetuoso", "Aceptable", "Respetuoso", "Muy respetuoso y agradable" };

        // Pregunta 5: ¿El profesor ha estado disponible y atento para resolver tus dudas?
        public static readonly string[] Question5 = new[] { "Nunca disponible", "Casi nunca disponible", "A veces disponible", "Casi siempre disponible", "Siempre disponible y atento" };

        // Pregunta 6: ¿Se sientes motivado(a) a continuar participando activamente en esta clase?
        public static readonly string[] Question6 = new[] { "Nada motivado(a)", "Poco motivado(a)", "Neutral", "Motivado(a)", "Muy motivado(a) y entusiasmado(a)" };
    }

    public static class SecondCutOptions
    {
        // Pregunta 1: A medida que avanza el módulo, ¿las explicaciones del profesor siguen siendo claras?
        public static readonly string[] Question1 = new[] { "Nada claras", "Poco claras", "Medianamente claras", "Claras", "Muy claras" };

        // Pregunta 2: ¿Las actividades o ejemplos utilizados han ayudado a comprender mejor los temas?
        public static readonly string[] Question2 = new[] { "No ayudan en absoluto", "Ayudan muy poco", "Ayudan moderadamente", "Ayudan bastante", "Ayudan de manera excelente" };

        // Pregunta 3: ¿La retroalimentación que recibe del profesor ha servido para mejorar su desempeño?
        public static readonly string[] Question3 = new[] { "No sirve para mejorar", "Sirve muy poco", "Sirve de forma moderada", "Sirve bastante", "Es muy útil para mejorar" };

        // Pregunta 4: ¿El ritmo de la clase ha sido adecuado (ni demasiado rápido ni demasiado lento)?
        public static readonly string[] Question4 = new[] { "Muy inadecuado", "Poco adecuado", "Adecuado", "Bastante adecuado", "Totalmente adecuado" };

        // Pregunta 5: Cuando surgen dificultades, ¿el profesor brinda acompañamiento oportuno?
        public static readonly string[] Question5 = new[] { "Nunca brinda acompañamiento", "Rara vez", "A veces", "Casi siempre", "Siempre brinda acompañamiento oportuno" };

        // Pregunta 6: ¿Siente que está avanzando en su aprendizaje dentro de la asignatura?
        public static readonly string[] Question6 = new[] { "No estoy avanzando", "Avanzo muy poco", "Avanzo moderadamente", "Avanzo bastante", "Mi avance es muy significativo" };
    }

    public static class ThirdCutOptions
    {
        // Pregunta 1: ¿Considera que aprende contenidos y habilidades relevantes en esta asignatura?
        public static readonly string[] Question1 = new[] { "Nada relevante", "Poco relevante", "Medianamente relevante", "Relevante", "Muy relevante" };

        // Pregunta 2: ¿El profesor logró integrar los temas para dar coherencia al cierre del módulo?
        public static readonly string[] Question2 = new[] { "No integró los temas", "Integró muy poco", "Integración moderada", "Integración adecuada", "Integración excelente" };

        // Pregunta 3: ¿La forma de evaluación fue coherente con los temas trabajados (sin sorpresas)?
        public static readonly string[] Question3 = new[] { "Nada coherente", "Poco coherente", "Coherencia aceptable", "Coherente", "Muy coherente" };

        // Pregunta 4: ¿Lo aprendido te resulta útil para su vida académica, profesional o personal?
        public static readonly string[] Question4 = new[] { "Nada útil", "Poco útil", "Moderadamente útil", "Útil", "Muy útil" };

        // Pregunta 5: ¿El trato del profesor fue respetuoso y positivo durante todo el módulo?
        public static readonly string[] Question5 = new[] { "Nada respetuoso", "Poco respetuoso", "Aceptable", "Respetuoso", "Muy respetuoso y positivo" };

        // Pregunta 6: En general, ¿cómo califica su experiencia con este profesor durante el módulo?
        public static readonly string[] Question6 = new[] { "Muy negativa", "Negativa", "Neutral", "Positiva", "Muy positiva" };

        // Pregunta 7: ¿Le gustaría volver a tener clases con este profesor en el futuro?
        public static readonly string[] Question7 = new[] { "No me gustaría", "Poco probable", "Indiferente", "Me gustaría", "Me encantaría" };
    }

    public static string[] GetOptionsForQuestion(int cutNumber, int questionOrder)
    {
        return cutNumber switch
        {
            1 => questionOrder switch
            {
                1 => FirstCutOptions.Question1,
                2 => FirstCutOptions.Question2,
                3 => FirstCutOptions.Question3,
                4 => FirstCutOptions.Question4,
                5 => FirstCutOptions.Question5,
                6 => FirstCutOptions.Question6,
                _ => Array.Empty<string>()
            },
            2 => questionOrder switch
            {
                1 => SecondCutOptions.Question1,
                2 => SecondCutOptions.Question2,
                3 => SecondCutOptions.Question3,
                4 => SecondCutOptions.Question4,
                5 => SecondCutOptions.Question5,
                6 => SecondCutOptions.Question6,
                _ => Array.Empty<string>()
            },
            3 => questionOrder switch
            {
                1 => ThirdCutOptions.Question1,
                2 => ThirdCutOptions.Question2,
                3 => ThirdCutOptions.Question3,
                4 => ThirdCutOptions.Question4,
                5 => ThirdCutOptions.Question5,
                6 => ThirdCutOptions.Question6,
                7 => ThirdCutOptions.Question7,
                _ => Array.Empty<string>()
            },
            _ => Array.Empty<string>()
        };
    }

    public static string FormatQuestionWithOptions(string questionStatement, int cutNumber, int questionOrder, int totalQuestions)
    {
        // Si es una pregunta de texto (abierta), no incluir opciones
        var options = GetOptionsForQuestion(cutNumber, questionOrder);

        if (options.Length == 0)
        {
            // Es una pregunta abierta, solo devolver el statement
            return $"{questionStatement}";
        }

        // Es una pregunta de rating, formatear con opciones
        var optionsText = string.Join("\n", options.Select((opt, index) => $"{index + 1}. {opt}"));

        return $"{questionStatement}\n\nPor favor responde:\n\n{optionsText}";
    }
}

