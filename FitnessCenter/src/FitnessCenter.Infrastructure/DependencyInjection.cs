using FitnessCenter.Core.Classes;
using FitnessCenter.Core.Common;
using FitnessCenter.Core.Notifications;
using FitnessCenter.Core.Payments;
using FitnessCenter.Core.Plans;
using FitnessCenter.Core.Pricing;
using FitnessCenter.Core.Repositories;
using FitnessCenter.Core.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessCenter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFitnessCenter(this IServiceCollection services)
    {
        // One shared logger (Singleton pattern, managed by the container).
        services.AddSingleton<IAppLogger, AppLogger>();

        // A new plan or promotion only needs a new class and one line here.
        services.AddSingleton<PlanCreator, BasicPlanCreator>();
        services.AddSingleton<PlanCreator, StandardPlanCreator>();
        services.AddSingleton<PlanCreator, VipPlanCreator>();
        services.AddSingleton<IPlanCatalog, PlanCatalog>();
        services.AddSingleton<IDiscountStrategy, DurationDiscountStrategy>();
        services.AddSingleton<IFeeCalculator, FeeCalculator>();

        services.AddSingleton<INotificationSender, LoggingNotificationSender>();
        services.AddSingleton<INotificationObserver, EmailNotifier>();
        services.AddSingleton<INotificationObserver, SmsNotifier>();
        services.AddSingleton<INotificationObserver, PushNotifier>();
        services.AddSingleton<IClassNotifier, ClassNotifier>();

        // Open generic registration: works for Member, FitnessClass and any other IEntity.
        services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

        // Decorator: callers ask for IClassQueryService and receive the cached version.
        services.AddMemoryCache();
        services.AddSingleton<ClassQueryService>();
        services.AddSingleton(sp => new CachedClassQueryService(
            sp.GetRequiredService<ClassQueryService>(), sp.GetRequiredService<IMemoryCache>()));
        services.AddSingleton<IClassQueryService>(sp => sp.GetRequiredService<CachedClassQueryService>());
        services.AddSingleton<IClassCache>(sp => sp.GetRequiredService<CachedClassQueryService>());

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPaymentGateway, SimulatedPaymentGateway>();
        services.AddSingleton<BookingService>();
        services.AddSingleton<MemberService>();
        services.AddSingleton<MembershipService>();
        services.AddSingleton<ClassService>();

        return services;
    }
}
