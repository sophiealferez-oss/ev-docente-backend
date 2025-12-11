using System.Reflection;
using Application.Common.Services;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(UnitOfWorkBehavior<,>));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register Application Services
        services.AddScoped<IEvaluationSummaryService, EvaluationSummaryService>();
        services.AddScoped<ICustomQuestionGeneratorService, CustomQuestionGeneratorService>();
        services.AddScoped<IEvaluationFlowService, EvaluationFlowService>();

        return services;
    }
}