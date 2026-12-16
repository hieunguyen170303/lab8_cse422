namespace FitnessCenter.Core.Payments;

public interface IPaymentGateway
{
    bool Charge(string memberCode, decimal amount, string method);
}
