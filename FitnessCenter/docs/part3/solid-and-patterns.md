# Part 3 - SOLID and design patterns

## Design patterns

| Pattern | Where | What it gives |
|---|---|---|
| Strategy | `IDiscountStrategy`, `DurationDiscountStrategy`, used by `FeeCalculator` | A promotion is a new class plus one DI line |
| Factory Method | `PlanCreator.CreatePlan()` and its three subclasses, used by `PlanCatalog` | A new plan is a new plan class, a creator and one DI line |
| Observer | `ClassNotifier` (subject), `INotificationObserver` with Email, SMS and Push observers | Channels can be attached or detached without changing the subject |
| Singleton | `IAppLogger` registered with `AddSingleton` | One shared instance, still replaceable in tests (no static `Instance`) |

Example of a promotion:

```csharp
public class SummerPromotion : IDiscountStrategy
{
    public decimal GetRate(MembershipPlan plan, int months) => plan.Code == "VIP" ? 0.20m : 0m;
}
// services.AddSingleton<IDiscountStrategy, SummerPromotion>();
```

`FeeCalculator` takes the highest rate, so discounts never stack.

## SOLID

- **S - Single responsibility:** `FeeCalculator` only calculates fees, `PlanCatalog` only creates plans, `LoggingNotificationSender` only delivers messages.
- **O - Open/closed:** new plans, promotions and notification channels are added as new classes; existing classes are not edited.
- **L - Liskov substitution:** any `MembershipPlan` works in `FeeCalculator`; any `ChannelNotifier` works in `ClassNotifier`.
- **I - Interface segregation:** small interfaces such as `IFeeCalculator`, `INotificationSender`, `INotificationObserver`.
- **D - Dependency inversion:** `Core` defines `INotificationSender` and `IAppLogger`; `Infrastructure` implements them. `Core` references no other project.
