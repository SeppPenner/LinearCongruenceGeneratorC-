// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LinearCongruenceGenerator.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The linear congruence generator.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace LCG;

/// <summary>
/// The linear congruence generator.
/// </summary>
public class LinearCongruenceGenerator
{
    /// <summary>
    /// The a value.
    /// </summary>
    private long localA;

    /// <summary>
    /// The b value.
    /// </summary>
    private long localB;

    /// <summary>
    /// The m value.
    /// </summary>
    private long localM;

    /// <summary>
    /// The y value.
    /// </summary>
    private long localY;

    /// <summary>
    /// Initializes a new instance of the <see cref="LinearCongruenceGenerator"/> class.
    /// </summary>
    /// <param name="m">The m value.</param>
    /// <param name="a">The a value.</param>
    /// <param name="b">The b value.</param>
    /// <param name="y">The y value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the m value is not larger than 0 or if the a or b value is larger than or equal to the m value.
    /// </exception>
    public LinearCongruenceGenerator(long m, long a, long b, long y)
    {
        this.Init(m, a, b, y);
    }

    /// <summary>
    /// Generates a new <see cref="long"/> value.
    /// </summary>
    /// <returns>A new <see cref="long"/> value.</returns>
    public long NextLong()
    {
        this.localY = ((this.localA * this.localY) + this.localB) % this.localM;
        return this.localY;
    }

    /// <summary>
    /// Generates a new <see cref="int"/> value.
    /// </summary>
    /// <returns>A new <see cref="int"/> value.</returns>
    public int NextInt()
    {
        return (int)this.NextLong();
    }

    /// <summary>
    /// Generates a new <see cref="double"/> value.
    /// </summary>
    /// <returns>
    /// A new <see cref="double"/> value, the generated value divided by the m value. The result is in the
    /// range [0, 1) as long as the a, b and y values are not negative.
    /// </returns>
    public double NextDouble()
    {
        return (double)this.NextLong() / this.localM;
    }

    /// <summary>
    /// Checks whether there is an initialized error or not.
    /// </summary>
    /// <param name="m">The m value.</param>
    /// <param name="a">The a value.</param>
    /// <param name="b">The b value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the m value is not larger than 0 or if the a or b value is larger than or equal to the m value.
    /// </exception>
    /// <returns>A value indicating whether there is an initialized error or not.</returns>
    private static bool CheckForInitError(long m, long a, long b)
    {
        if (m <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(m), m, "Parameter m must be larger than 0");
        }

        if (a >= m)
        {
            throw new ArgumentOutOfRangeException(nameof(a), a, "Parameter a must not be larger than or equal to m");
        }

        if (b >= m)
        {
            throw new ArgumentOutOfRangeException(nameof(b), b, "Parameter b must not be larger than or equal to m");
        }

        return false;
    }

    /// <summary>
    /// Initializes the generator.
    /// </summary>
    /// <param name="m">The m value.</param>
    /// <param name="a">The a value.</param>
    /// <param name="b">The b value.</param>
    /// <param name="y">The y value.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if the m value is not larger than 0 or if the a or b value is larger than or equal to the m value.
    /// </exception>
    private void Init(long m, long a, long b, long y)
    {
        if (!CheckForInitError(m, a, b))
        {
            this.SetInit(m, a, b, y);
        }
    }

    /// <summary>
    /// Sets the initialized values.
    /// </summary>
    /// <param name="m">The m value.</param>
    /// <param name="a">The a value.</param>
    /// <param name="b">The b value.</param>
    /// <param name="y">The y value.</param>
    private void SetInit(long m, long a, long b, long y)
    {
        this.localM = m;
        this.localA = a;
        this.localB = b;
        this.localY = y;
    }
}
