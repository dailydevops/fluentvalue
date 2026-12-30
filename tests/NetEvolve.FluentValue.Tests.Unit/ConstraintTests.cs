namespace NetEvolve.FluentValue.Tests.Unit;

using System;
using System.Collections.Generic;
using System.Linq;
using NetEvolve.FluentValue;
using NetEvolve.FluentValue.Operators;
using static System.StringComparison;

public class ConstraintTests
{
    [Test]
    [MethodDataSource(nameof(ChainedInvalidOperationsData))]
    public void Value_ChainedInvalidOperations_ShouldThrowInvalidOperationException(Action constraintAction) =>
        _ = Assert.Throws<InvalidOperationException>(constraintAction);

    public static IEnumerable<Func<Action>> ChainedInvalidOperationsData() =>
        [
            () => () => _ = Value.Not.Not,
            () => () => _ = Value.Null.And.And,
            () => () => _ = Value.Null.And.Or,
            () => () => _ = Value.Null.And.Xor,
            () => () => _ = Value.Null.Or.And,
            () => () => _ = Value.Null.Or.Or,
            () => () => _ = Value.Null.Or.Xor,
            () => () => _ = Value.Null.Xor.And,
            () => () => _ = Value.Null.Xor.Or,
            () => () => _ = Value.Null.Xor.Xor,
        ];

    [Test]
    [MethodDataSource(nameof(NullArgumentData))]
    public void Value_NullArgument_ShouldThrowArgumentNullException(Action constraintAction) =>
        _ = Assert.Throws<ArgumentNullException>(constraintAction);

    public static IEnumerable<Func<Action>> NullArgumentData() =>
        [
            () => () => _ = Value.Parenthesis(null!),
            () => () => _ = Value.Null.And.Parenthesis(null!),
            () => () => _ = Value.Not.Parenthesis(null!),
            () => () => _ = Value.Null.And.SetConstraint(null!),
            () => () => _ = Value.Null.Or.SetConstraint(null!),
            () => () => _ = Value.Null.Xor.SetConstraint(null!),
            () => () => _ = Value.Not.SetConstraint(null!),
            () => () => _ = new AndOperator(null!),
            () => () => _ = new OrOperator(null!),
            () => () => _ = new XorOperator(null!),
        ];

    [Test]
    public void Value_WhenNewObject_ShouldThrowNotSupportedException() =>
        _ = Assert.Throws<NotSupportedException>(() => Value.Contains(new object()).IsSatisfiedBy(new object()));

    [Test]
    [MethodDataSource(nameof(InvalidConstraintData))]
    public void Value_InvalidConstraint_ThrowsInvalidOperationException(IConstraint constraint) =>
        _ = Assert.Throws<InvalidOperationException>(() => constraint.IsSatisfiedBy(true));

    public static Func<IConstraint>[] InvalidConstraintData() =>
        [
            () => Value.Not,
            () => Value.Null.And,
            () => Value.Null.Or,
            () => Value.Null.Xor,
            () => Value.Not.Null.And,
            () => Value.Not.Null.Or,
            () => Value.Not.Null.Xor,
        ];

    [Test]
    [MethodDataSource(nameof(ConstraintValueData))]
    public async Task Value_Theory_Expected(bool expected, IConstraint constraint, object? value)
    {
        constraint = await Assert.That(constraint).IsNotNull();

        var result = constraint.IsSatisfiedBy(value);

        _ = await Assert.That(result).IsEqualTo(expected);
    }

    public static Func<(bool, IConstraint, object?)>[] ConstraintValueData() =>
        [
            // .Contains
            () => (false, Value.Contains("Null"), null),
            () => (false, Value.Contains("Hallo", Ordinal), "Hello World!"),
            () => (true, Value.Contains("Hello"), "Hello World!"),
            () => (false, Value.Contains('Z', Ordinal), "Hello World!"),
            () => (true, Value.Contains('W'), "Hello World!"),
            () =>
                (
                    false,
                    Value.Contains(2),
                    new Dictionary<string, object>(StringComparer.Ordinal) { { "Hello", "World!" } }
                ),
            () =>
                (
                    true,
                    Value.Contains("Hello"),
                    new Dictionary<string, object>(StringComparer.Ordinal) { { "Hello", "World!" } }
                ),
            () => (false, Value.Contains(2), new List<string> { "Hello", "World!" }),
            () => (true, Value.Contains("World!"), new List<string> { "Hello", "World!" }),
            () => (false, Value.Contains(2), Enumerable.Range(10, 10)),
            () => (true, Value.Contains(11), Enumerable.Range(10, 10)),
            // .Default
            () => (false, Value.Default, 1),
            () => (false, Value.Default, null),
            () => (false, Value.Default, (int?)3),
            () => (true, Value.Default, 0),
            // .Empty
            () => (false, Value.Empty, "Hello World!"),
            () => (true, Value.Empty, string.Empty),
            () => (false, Value.Empty, Guid.NewGuid()),
            () => (true, Value.Empty, Guid.Empty),
            () => (false, Value.Empty, new List<string> { "Hello", "World!" }),
            () => (true, Value.Empty, new List<string>()),
            () => (false, Value.Empty, Enumerable.Range(10, 10)),
            () => (true, Value.Empty, Enumerable.Empty<int>()),
            () => (false, Value.Empty, null),
            // .EndsWith
            () => (false, Value.EndsWith("Welt!"), "Hello World!"),
            () => (true, Value.EndsWith("World!"), "Hello World!"),
            () => (false, Value.EndsWith('?'), "Hello World!"),
            () => (true, Value.EndsWith('!'), "Hello World!"),
            () => (false, Value.EndsWith('!'), string.Empty),
            () => (true, Value.EndsWith("world!", OrdinalIgnoreCase), "Hello World!"),
            () => (false, Value.EndsWith("123"), 123),
            // .EqualTo
            () => (false, Value.EqualTo("World!"), "Hello World!"),
            () => (true, Value.EqualTo("Hello World!"), "Hello World!"),
            () => (false, Value.EqualTo('H'), "Hello World!"),
            () => (true, Value.EqualTo(123456), "123456"),
            () => (true, Value.EqualTo("hello world!", OrdinalIgnoreCase), "Hello World!"),
            () => (true, Value.EqualTo(123), 123),
            () => (true, Value.EqualTo(null), null),
            // .Matches
            () => (false, Value.Matches(@"\d+"), null),
            () => (true, Value.Matches(@"\d+"), 123456),
            () => (false, Value.Matches(@"\d+"), "Hello World!"),
            () => (true, Value.Matches(@"\w+\s\w+"), "Hello World!"),
            // .Null
            () => (false, Value.Null, 1),
            () => (true, Value.Null, null),
            // .StartsWith
            () => (false, Value.StartsWith("Welt!"), "Hello World!"),
            () => (true, Value.StartsWith("Hello"), "Hello World!"),
            () => (false, Value.StartsWith('?'), "Hello World!"),
            () => (true, Value.StartsWith('H'), "Hello World!"),
            () => (false, Value.StartsWith('H'), string.Empty),
            () => (true, Value.StartsWith("hello", OrdinalIgnoreCase), "Hello World!"),
            () => (false, Value.StartsWith("123"), 123),
            // .WhiteSpace
            () => (false, Value.WhiteSpace, "Hello World!"),
            () => (false, Value.WhiteSpace, null),
            () => (true, Value.WhiteSpace, " "),
            () => (true, Value.WhiteSpace, "\t"),
            () => (true, Value.WhiteSpace, "\n"),
            () => (true, Value.WhiteSpace, '\t'),
            () => (true, Value.WhiteSpace, '\n'),
            () => (false, Value.WhiteSpace, 1),
            // .And Operators
            () => (false, Value.Contains("Hello", OrdinalIgnoreCase).And.Contains("Welt!", Ordinal), "Hello World!"),
            () => (true, Value.Contains("Hello", OrdinalIgnoreCase).And.Contains("World!", Ordinal), "Hello World!"),
            // .Or Operators
            () => (false, Value.Null.Or.Empty, "Hello World!"),
            () => (true, Value.Null.Or.Empty, null),
            () => (true, Value.Null.Or.Empty, string.Empty),
            // .Xor Operators
            () => (false, Value.Null.Xor.Empty, "Hello World!"),
            () => (true, Value.Null.Xor.Empty, string.Empty),
            () => (false, Value.Contains("Hello", OrdinalIgnoreCase).Xor.Contains("World!", Ordinal), "Hello World!"),
            () =>
                (true, Value.Contains("Hello", OrdinalIgnoreCase).Xor.Not.Contains("World!", Ordinal), "Hello World!"),
            // .Not Operators
            () => (false, Value.Not.EqualTo(2), "2"),
            () => (false, Value.Not.EqualTo("Hello World!"), "Hello World!"),
            () => (false, Value.Not.Null, null),
            () => (false, Value.Not.Empty, string.Empty),
            () => (true, Value.Not.Empty, "Hello World!"),
            () => (true, Value.Not.Contains("Hallo", Ordinal), "Hello World!"),
            () => (false, Value.Not.StartsWith("Hello"), "Hello World!"),
            () => (false, Value.Not.EndsWith("World!"), "Hello World!"),
            () => (false, Value.Not.WhiteSpace, " "),
            () => (false, Value.Not.Matches(@"\d+"), 123456),
            () => (true, Value.Not.Default, 1),
            () => (true, Value.Not.Contains('Z'), "Hello World!"),
            () => (true, Value.Not.Contains(123), "Hello World!"),
            () => (true, Value.Not.StartsWith('W'), "Hello World!"),
            () => (true, Value.Not.EndsWith('W'), "Hello World!"),
            // .Parenthesis
            () => (true, Value.Not.Parenthesis(Value.Null.Or.Empty), "Hello World!"),
            () => (false, Value.Not.Parenthesis(Value.Null.Or.Empty), null),
            () => (false, Value.Not.Parenthesis(Value.Null.Or.Empty), string.Empty),
            () => (false, Value.Parenthesis(Value.Null.Or.Empty), "Hello World!"),
            () => (true, Value.Parenthesis(Value.Null.Or.Empty), null),
            () => (true, Value.Parenthesis(Value.Null.Or.Empty), string.Empty),
            // .And.Not
            () => (true, Value.Not.Null.And.Not.Empty, "Hello World!"),
            () => (false, Value.Not.Null.And.Not.Empty, null),
            () => (false, Value.Not.Null.And.Not.Empty, string.Empty),
            // .Or.Not
            () => (false, Value.StartsWith('A').Or.Not.StartsWith('H'), "Hello World!"),
            // .NotDefault
            () => (false, Value.NotDefault, 0),
            () => (true, Value.NotDefault, 1),
            () => (true, Value.NotDefault, null),
            () => (true, Value.NotDefault, "Hello World!"),
            // .NotEmpty
            () => (false, Value.NotEmpty, string.Empty),
            () => (true, Value.NotEmpty, "Hello World!"),
            () => (false, Value.NotEmpty, null),
            () => (false, Value.NotEmpty, 1),
            () => (false, Value.NotEmpty, new List<string>()),
            () => (true, Value.NotEmpty, new List<string> { "Hello", "World!" }),
            () => (false, Value.NotEmpty, Enumerable.Empty<int>()),
            () => (true, Value.NotEmpty, Enumerable.Range(10, 10)),
            () => (true, Value.NotEmpty, Guid.NewGuid()),
            () => (false, Value.NotEmpty, Guid.Empty),
            // .NotNull
            () => (false, Value.NotNull, null),
            () => (true, Value.NotNull, "Hello World!"),
            () => (true, Value.NotNull, 1),
            // .Not.NotDefault
            () => (true, Value.Not.NotDefault, 0),
            () => (false, Value.Not.NotDefault, 1),
            () => (false, Value.Not.NotDefault, null),
            () => (false, Value.Not.NotDefault, "Hello World!"),
            // .Not.NotEmpty
            () => (true, Value.Not.NotEmpty, string.Empty),
            () => (false, Value.Not.NotEmpty, "Hello World!"),
            () => (true, Value.Not.NotEmpty, null),
            () => (true, Value.Not.NotEmpty, 1),
            () => (true, Value.Not.NotEmpty, new List<string>()),
            () => (false, Value.Not.NotEmpty, new List<string> { "Hello", "World!" }),
            () => (true, Value.Not.NotEmpty, Enumerable.Empty<int>()),
            () => (false, Value.Not.NotEmpty, Enumerable.Range(10, 10)),
            // .Not.NotNull
            () => (true, Value.Not.NotNull, null),
            () => (false, Value.Not.NotNull, "Hello World!"),
            () => (false, Value.Not.NotNull, 1),
        ];

    [Test]
    [MethodDataSource(nameof(ConstraintToStringData))]
    public async Task ToString_Theory_Expected(string expected, IConstraint constraint)
    {
        _ = await Assert.That(expected).IsNotNull();
        constraint = await Assert.That(constraint).IsNotNull();

        var result = constraint.ToString();

        _ = await Assert.That(result).IsEqualTo(expected);
    }

    public static Func<(string, IConstraint)>[] ConstraintToStringData() =>
        [
            // .Contains
            () => ("\"{Value} contains `Hello`.\"", Value.Contains("Hello")),
            () => ("\"{Value} contains `W`.\"", Value.Contains('W')),
            () => ("\"{Value} contains `2`.\"", Value.Contains(2)),
            // .Default
            () => ("\"{Value} is <default>.\"", Value.Default),
            // .Empty
            () => ("\"{Value} is <empty>.\"", Value.Empty),
            // .EndsWith
            () => ("\"{Value} ends with `World!`.\"", Value.EndsWith("World!")),
            () => ("\"{Value} ends with `!`.\"", Value.EndsWith('!')),
            // .EqualTo
            () => ("\"{Value} is equal to `Hello World!`.\"", Value.EqualTo("Hello World!")),
            () => ("\"{Value} is equal to `123456`.\"", Value.EqualTo(123456)),
            // .Matches
            () => ("\"{Value} matches `\\d+`.\"", Value.Matches(@"\d+")),
            () => ("\"{Value} matches `\\w+\\s\\w+`.\"", Value.Matches(@"\w+\s\w+")),
            // .Null
            () => ("\"{Value} is <null>.\"", Value.Null),
            // .StartsWith
            () => ("\"{Value} starts with `Hello`.\"", Value.StartsWith("Hello")),
            () => ("\"{Value} starts with `H`.\"", Value.StartsWith('H')),
            // .WhiteSpace
            () => ("\"{Value} is <whitespace>.\"", Value.WhiteSpace),
            // .And Operators
            () =>
                ("\"{Value} contains `Hello` and contains `World!`.\"", Value.Contains("Hello").And.Contains("World!")),
            () => ("\"{Value} is <null>.\"", Value.Null.And),
            // .Or Operators
            () => ("\"{Value} is <null>.\"", Value.Null.Or),
            () => ("\"{Value} is <null> or is <empty>.\"", Value.Null.Or.Empty),
            // .Xor Operators
            () => ("\"{Value} is <null>.\"", Value.Null.Xor),
            () => ("\"{Value} is <null> xor is <empty>.\"", Value.Null.Xor.Empty),
            // .Not.Null
            () => ("\"{Value} not is <null>.\"", Value.Not.Null),
            // .Not.Empty
            () => ("\"{Value} not is <empty>.\"", Value.Not.Empty),
            // .Not.Contains
            () => ("\"{Value} not contains `Hello`.\"", Value.Not.Contains("Hello")),
            () => ("\"{Value} not contains `W`.\"", Value.Not.Contains('W')),
            () => ("\"{Value} not contains `2`.\"", Value.Not.Contains(2)),
            // .Parenthesis
            () => ("\"{Value} not (is <null> or is <empty>).\"", Value.Not.Parenthesis(Value.Null.Or.Empty)),
            // Extreme case
            () =>
                (
                    "\"{Value} not is <null> and (starts with `H` and ends with `!`).\"",
                    Value.Not.Null.And.Parenthesis(Value.StartsWith('H').And.EndsWith('!'))
                ),
            // .NotDefault
            () => ("\"{Value} is not <default>.\"", Value.NotDefault),
            // .Not.NotDefault
            () => ("\"{Value} not is not <default>.\"", Value.Not.NotDefault),
            // .NotEmpty
            () => ("\"{Value} is not <empty>.\"", Value.NotEmpty),
            // .Not.NotEmpty
            () => ("\"{Value} not is not <empty>.\"", Value.Not.NotEmpty),
            // .NotNull
            () => ("\"{Value} is not <null>.\"", Value.NotNull),
            // .Not.NotNull
            () => ("\"{Value} not is not <null>.\"", Value.Not.NotNull),
        ];
}
