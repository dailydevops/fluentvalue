namespace NetEvolve.FluentValue.Constraints;

using System;
using System.Text;

internal sealed class StartsWithConstraint : ConstraintBase
{
    private readonly object? _compareValue;
    private readonly StringComparison? _comparison;

    internal StartsWithConstraint(char compareValue) => _compareValue = compareValue;

    internal StartsWithConstraint(string compareValue, StringComparison comparison)
    {
        _compareValue = compareValue;
        _comparison = comparison;
    }

    public override bool IsSatisfiedBy(object? value) =>
        value switch
        {
            string stringValue when _compareValue is char compareValue => stringValue.Length > 0
                && stringValue[0] == compareValue,
            string stringValue when _compareValue is string compareValue => stringValue.StartsWith(
                compareValue,
                _comparison ?? default
            ),
            _ => false,
        };

    public override void SetDescription(StringBuilder builder) =>
        builder.Append(" starts with `").Append(_compareValue).Append('`');
}
