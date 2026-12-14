using System;
using System.Runtime.CompilerServices;

namespace foriver4725.FormulaCalculator
{
    public static class FormulaCalculator
    {
        /// <summary>
        /// Calculates the result of a mathematical formula represented as a string.
        /// </summary>
        /// <param name="formula">The formula to calculate. Must be a valid formula.</param>
        /// <returns>The result of the calculation. Can be <c>NaN</c> on invalid operations.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe double Calculate(this ReadOnlySpan<char> formula)
        {
            int len = formula.Length;
            if (len == 0) return double.NaN;

            fixed (char* p = formula)
            {
                // Worst case:
                // every meaningful character becomes either a value or an operator.
                double* values = stackalloc double[len];
                char* ops = stackalloc char[len];

                return Calculate(p, values, ops, len);
            }
        }

        /// <summary>
        /// Calculates the result of a mathematical formula represented as a string.
        /// </summary>
        /// <param name="formula">The formula to calculate. Must be a valid formula.</param>
        /// <param name="valuesBuffer">A buffer to store intermediate values. Must be at least formula.Length in size.</param>
        /// <param name="operatorsBuffer">A buffer to store intermediate operators. Must be at least formula.Length in size.</param>
        /// <param name="throwsOnBufferShortage">If true, throws <c>ArgumentException</c> when buffers are too small; otherwise returns <c>NaN</c>.</param>
        /// <returns>The result of the calculation. Can be <c>NaN</c> on invalid operations.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe double Calculate(
            this ReadOnlySpan<char> formula,
            Span<double> valuesBuffer,
            Span<char> operatorsBuffer,
            bool throwsOnBufferShortage = false
        )
        {
            int len = formula.Length;
            if (len == 0) return double.NaN;

            if (valuesBuffer.Length < len || operatorsBuffer.Length < len)
            {
                if (throwsOnBufferShortage)
                    throw new ArgumentException("Provided buffers are too small for the formula length.");

                return double.NaN;
            }

            fixed (char* p = formula)
            fixed (double* values = valuesBuffer)
            fixed (char* ops = operatorsBuffer)
            {
                return Calculate(p, values, ops, len);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe double Calculate(
            char* p,
            double* values,
            char* ops,
            int len
        )
        {
            int vTop = 0;
            int oTop = 0;

            // Calculate() assumes IsValidFormula() has already accepted the syntax.
            // This flag is only needed to distinguish unary +/- after '(' from binary +/-.
            bool previousWasLeftParen = false;

            for (int i = 0; i < len; i++)
            {
                char c = p[i];

                if (c == ' ')
                    continue;

                // Number token
                if (Helpers.IsDigit(c))
                {
                    double number;
                    int end = Helpers.ReadNumberOrMinusOne(p, len, i, &number);
                    if (end < 0)
                        return double.NaN;

                    values[vTop++] = number;
                    i = end;
                    previousWasLeftParen = false;
                    continue;
                }

                // Left parenthesis
                if (c == '(')
                {
                    ops[oTop++] = c;
                    previousWasLeftParen = true;
                    continue;
                }

                // Right parenthesis
                if (c == ')')
                {
                    while (oTop > 0 && ops[oTop - 1] != '(')
                    {
                        if (!ApplyTop(values, ref vTop, ops, ref oTop))
                            return double.NaN;
                    }

                    // Internal safety:
                    // valid syntax should always have a matching '(' here.
                    if (oTop == 0)
                        return double.NaN;

                    oTop--; // pop '('
                    previousWasLeftParen = false;
                    continue;
                }

                // Unary +/- is valid only immediately after '('.
                // Read a following number as a signed token, ignoring spaces after the sign.
                if ((c == '+' || c == '-') && previousWasLeftParen)
                {
                    char next = Helpers.PeekNextNonSpaceOrZero(p, len, i + 1);

                    if (Helpers.IsDigit(next))
                    {
                        double number;
                        int end = Helpers.ReadSignedNumberOrMinusOne(p, len, i, &number);
                        if (end < 0)
                            return double.NaN;

                        values[vTop++] = number;
                        i = end;
                        previousWasLeftParen = false;
                        continue;
                    }

                    // Unary +/- before a parenthesized expression:
                    //   (+(...)) -> (0 + (...))
                    //   (-(...)) -> (0 - (...))
                    //
                    // IsValidFormula() guarantees that the next meaningful char is '('.
                    values[vTop++] = 0.0;
                }

                // Binary operator, or lowered unary +/- before a parenthesized expression.
                while (oTop > 0 && Helpers.ShouldReduce(ops[oTop - 1], c))
                {
                    if (!ApplyTop(values, ref vTop, ops, ref oTop))
                        return double.NaN;
                }

                ops[oTop++] = c;
                previousWasLeftParen = false;
            }

            // Evaluate remaining operators.
            while (oTop > 0)
            {
                // Internal safety:
                // valid syntax should not leave '(' on the operator stack.
                if (ops[oTop - 1] == '(')
                    return double.NaN;

                if (!ApplyTop(values, ref vTop, ops, ref oTop))
                    return double.NaN;
            }

            // Internal safety:
            // a valid expression should reduce to exactly one value.
            return vTop == 1 ? values[0] : double.NaN;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe bool ApplyTop(double* values, ref int vTop, char* ops, ref int oTop)
        {
            // Internal safety against stack underflow.
            if (vTop < 2 || oTop <= 0)
                return false;

            char op = ops[oTop - 1];
            double b = values[vTop - 1];
            double a = values[vTop - 2];
            double result;

            if (op == '+')
            {
                result = a + b;
            }
            else if (op == '-')
            {
                result = a - b;
            }
            else if (op == '*')
            {
                result = a * b;
            }
            else if (op == '/')
            {
                if (b == 0.0)
                    return false;

                result = a / b;
            }
            else if (op == '%')
            {
                // Use the same integers for the positivity check and the remainder.
                if (!Helpers.TryRoundInteger(a, out double left) ||
                    !Helpers.TryRoundInteger(b, out double right) ||
                    left <= 0.0 || right <= 0.0)
                    return false;

                result = left % right;
            }
            else if (op == '^')
            {
                if (a == 0.0)
                {
                    // 0^b is valid only when b is positive.
                    if (b <= 0.0)
                        return false;

                    result = 0.0;
                }
                else if (Helpers.TryRoundInteger(b, out double rounded))
                {
                    // Use fast integer exponentiation only inside Int32 range.
                    // Otherwise, fall back to Math.Pow and allow Infinity.
                    if (rounded > int.MinValue && rounded <= int.MaxValue)
                    {
                        int e = (int)rounded;

                        if (e < 0)
                        {
                            // Divide by each factor separately to preserve subnormal results.
                            int posE = -e;
                            double half = PowInt(a, posE >> 1);
                            double other = (posE & 1) == 0 ? half : half * a;
                            result = (1.0 / half) / other;
                        }
                        else
                        {
                            result = PowInt(a, e);
                        }
                    }
                    else
                    {
                        result = Math.Pow(a, b);
                    }
                }
                else
                {
                    // A negative base with a non-integer exponent is not a real number.
                    if (a < 0.0)
                        return false;

                    result = Math.Pow(a, b);
                }
            }
            else
            {
                return false;
            }

            // Stop before a later operator can mask NaN. Infinity is allowed.
            if (double.IsNaN(result))
                return false;

            values[vTop - 2] = result;
            vTop--;
            oTop--;
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static double PowInt(double a, int e)
        {
            double result = 1.0;
            double baseVal = a;

            while (e > 0)
            {
                if ((e & 1) != 0)
                    result *= baseVal;

                baseVal *= baseVal;
                e >>= 1;
            }

            return result;
        }
    }
}
