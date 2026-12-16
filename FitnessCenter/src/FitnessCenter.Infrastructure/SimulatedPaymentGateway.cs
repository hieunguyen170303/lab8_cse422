using FitnessCenter.Core.Common;
using FitnessCenter.Core.Payments;

namespace FitnessCenter.Infrastructure;

/// <summary>Stands in for a real provider. The method "Declined card" always fails.</summary>
public class SimulatedPaymentGateway : IPaymentGateway
{
    public const string DeclinedMethod = "Declined card";

    private readonly IAppLogger _logger;

    public SimulatedPaymentGateway(IAppLogger logger) => _logger = logger;

    public bool Charge(string memberCode, decimal amount, string method)
    {
        bool succeeded = method != DeclinedMethod;
        _logger.Log($"Payment {amount:N0} VND by {memberCode}: {(succeeded ? "paid" : "failed")}");
        return succeeded;
    }
}
