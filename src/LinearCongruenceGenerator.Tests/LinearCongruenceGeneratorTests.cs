// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LinearCongruenceGeneratorTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="LinearCongruenceGenerator" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace LCG.Tests;

/// <summary>
/// A class to test the <see cref="LinearCongruenceGenerator"/> class.
/// </summary>
[TestClass]
public class LinearCongruenceGeneratorTests
{
    /// <summary>
    /// The m value of the example parameters, 2^32.
    /// </summary>
    private const long ExampleM = 4294967296;

    /// <summary>
    /// The a value of the example parameters.
    /// </summary>
    private const long ExampleA = 1664525;

    /// <summary>
    /// The b value of the example parameters.
    /// </summary>
    private const long ExampleB = 1013904223;

    /// <summary>
    /// The first six values the example parameters produce, starting with the y value 0.
    /// </summary>
    private static readonly long[] ExpectedValues =
    [
        1013904223,
        1196435762,
        3519870697,
        2868466484,
        1649599747,
        2670642822
    ];

    /// <summary>
    /// Checks whether the generator produces the documented sequence for the parameters of the example usage.
    /// </summary>
    [TestMethod]
    public void NextLongReturnsTheExpectedSequence()
    {
        var generator = GetExampleGenerator();

        foreach (var expectedValue in ExpectedValues)
        {
            Assert.AreEqual(expectedValue, generator.NextLong());
        }
    }

    /// <summary>
    /// Checks whether two generators created with the same parameters return the same values, which is the point
    /// of a linear congruence generator over a random number source.
    /// </summary>
    [TestMethod]
    public void NextLongWithTheSameParametersReturnsTheSameSequence()
    {
        var firstGenerator = GetExampleGenerator();
        var secondGenerator = GetExampleGenerator();

        for (var i = 0; i < 100; i++)
        {
            Assert.AreEqual(firstGenerator.NextLong(), secondGenerator.NextLong());
        }
    }

    /// <summary>
    /// Checks whether every generated value stays below the m value and does not become negative for
    /// non-negative parameters.
    /// </summary>
    [TestMethod]
    public void NextLongStaysBelowTheMValue()
    {
        var generator = GetExampleGenerator();

        for (var i = 0; i < 1000; i++)
        {
            var value = generator.NextLong();
            Assert.IsTrue(value >= 0, $"The value {value} is negative.");
            Assert.IsTrue(value < ExampleM, $"The value {value} is not below {ExampleM}.");
        }
    }

    /// <summary>
    /// Checks whether the int overload returns the generated value truncated to 32 bits. The third value of the
    /// example sequence does not fit into an <see cref="int"/>, so it comes back negative.
    /// </summary>
    [TestMethod]
    public void NextIntReturnsTheTruncatedValues()
    {
        var generator = GetExampleGenerator();

        foreach (var expectedValue in ExpectedValues)
        {
            Assert.AreEqual(unchecked((int)expectedValue), generator.NextInt());
        }
    }

    /// <summary>
    /// Checks whether the double overload returns the generated value divided by the m value instead of the
    /// generated value itself, which is what it returned up to version 1.0.9.0.
    /// </summary>
    [TestMethod]
    public void NextDoubleReturnsTheValueDividedByTheMValue()
    {
        var generator = GetExampleGenerator();

        Assert.AreEqual(0.23606797284446657, generator.NextDouble(), 1e-15);
        Assert.AreEqual(0.278566908556968, generator.NextDouble(), 1e-15);
        Assert.AreEqual(0.8195337599609047, generator.NextDouble(), 1e-15);
        Assert.AreEqual(0.6678668977692723, generator.NextDouble(), 1e-15);
        Assert.AreEqual(0.3840773708652705, generator.NextDouble(), 1e-15);
        Assert.AreEqual(0.6218074872158468, generator.NextDouble(), 1e-15);
    }

    /// <summary>
    /// Checks whether the double overload stays inside the range [0, 1) for non-negative parameters.
    /// </summary>
    [TestMethod]
    public void NextDoubleStaysInsideTheUnitInterval()
    {
        var generator = GetExampleGenerator();

        for (var i = 0; i < 1000; i++)
        {
            var value = generator.NextDouble();
            Assert.IsTrue(value >= 0.0, $"The value {value} is negative.");
            Assert.IsTrue(value < 1.0, $"The value {value} is not below 1.");
        }
    }

    /// <summary>
    /// Checks whether an m value of 0 is rejected. Without that check the first generated value would fail with a
    /// <see cref="DivideByZeroException"/> instead.
    /// </summary>
    [TestMethod]
    public void ConstructorWithAnMValueOfZeroThrowsAnArgumentOutOfRangeException()
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LinearCongruenceGenerator(0, -1, -1, 0));

        Assert.AreEqual("m", exception.ParamName);
    }

    /// <summary>
    /// Checks whether a negative m value is rejected.
    /// </summary>
    [TestMethod]
    public void ConstructorWithANegativeMValueThrowsAnArgumentOutOfRangeException()
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LinearCongruenceGenerator(-1, -2, -2, 0));

        Assert.AreEqual("m", exception.ParamName);
    }

    /// <summary>
    /// Checks whether an a value equal to the m value is rejected, the boundary of the check.
    /// </summary>
    [TestMethod]
    public void ConstructorWithTheAValueEqualToTheMValueThrowsAnArgumentOutOfRangeException()
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LinearCongruenceGenerator(ExampleM, ExampleM, ExampleB, 0));

        Assert.AreEqual("a", exception.ParamName);
    }

    /// <summary>
    /// Checks whether an a value larger than the m value is rejected.
    /// </summary>
    [TestMethod]
    public void ConstructorWithTheAValueLargerThanTheMValueThrowsAnArgumentOutOfRangeException()
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LinearCongruenceGenerator(ExampleM, ExampleM + 1, ExampleB, 0));

        Assert.AreEqual("a", exception.ParamName);
    }

    /// <summary>
    /// Checks whether a b value equal to the m value is rejected, the boundary of the check.
    /// </summary>
    [TestMethod]
    public void ConstructorWithTheBValueEqualToTheMValueThrowsAnArgumentOutOfRangeException()
    {
        var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LinearCongruenceGenerator(ExampleM, ExampleA, ExampleM, 0));

        Assert.AreEqual("b", exception.ParamName);
    }

    /// <summary>
    /// Checks whether the y value is not part of the parameter check, although a y value larger than the m value
    /// only shortens the way into the sequence.
    /// </summary>
    [TestMethod]
    public void ConstructorWithTheYValueLargerThanTheMValueDoesNotThrow()
    {
        var generator = new LinearCongruenceGenerator(ExampleM, ExampleA, ExampleB, ExampleM + 1);

        var value = generator.NextLong();
        Assert.IsTrue(value >= 0 && value < ExampleM, $"The value {value} is not inside [0, {ExampleM}).");
    }

    /// <summary>
    /// Gets a generator with the parameters of the example usage.
    /// </summary>
    /// <returns>A new <see cref="LinearCongruenceGenerator"/> with the parameters of the example usage.</returns>
    private static LinearCongruenceGenerator GetExampleGenerator()
    {
        return new LinearCongruenceGenerator(ExampleM, ExampleA, ExampleB, 0);
    }
}
