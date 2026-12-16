namespace FitnessCenter.Core.Common;

/// <summary>Thrown when an operation breaks a business rule. The message is safe to show to users.</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}
