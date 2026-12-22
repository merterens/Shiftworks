using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13D.1, EK-3) Splits an already-rounded TOTAL charged cost across N tiles by
    /// length-proportional "largest remainder" (Hamilton) apportionment, so
    /// Sum(cost_i) === chargedTotal EXACTLY, by construction — never by re-rounding the sum
    /// later. This is the fix for the rounding-drift risk the approved design flagged (three
    /// equal-length tiles each individually rounded from a $10 total could sum to $9 or $11
    /// depending on how each tile's own float cost happened to round): apportioning the
    /// ALREADY-ROUNDED total, instead of independently rounding each tile's raw float cost,
    /// guarantees the sum always matches what the player was actually charged. As a direct
    /// consequence every ConveyorSegment.PurchaseCost this produces is an exact integer value
    /// (stored as float only because the field's type predates this stage) — so Stage 13D's
    /// refund-summing code never needs a separate "round once at the end" workaround either;
    /// summing individually-exact PurchaseCost values already sums to an exact integer.
    ///
    /// Pure and EditMode-tested, same discipline as ConveyorCurveCalculator/
    /// ConveyorLineReversal — touches no scene state, never called with anything but already-
    /// computed tile lengths and an already-rounded total.
    /// </summary>
    public static class ConveyorCostApportionment
    {
        /// <summary>Returns one integer cost per entry in tileLengths, summing to EXACTLY
        /// chargedTotal. Order of the result matches the order of tileLengths — callers may
        /// rely on index correspondence. Deterministic for a given input: ties in leftover-
        /// unit assignment are broken by lowest index, never by enumeration/iteration order
        /// of any unordered collection, so the same route always apportions the same way
        /// regardless of host/client or run.</summary>
        public static int[] Apportion(IReadOnlyList<float> tileLengths, int chargedTotal)
        {
            int n = tileLengths?.Count ?? 0;
            var result = new int[n];
            if (n == 0)
            {
                return result;
            }

            float totalLength = 0f;
            for (int i = 0; i < n; i++)
            {
                totalLength += Mathf.Max(0f, tileLengths[i]);
            }

            if (totalLength <= 0.0001f)
            {
                // Degenerate input (shouldn't happen via the real build flow — every real
                // tile has a positive length): give the whole charge to the first tile
                // rather than divide by zero, so the sum invariant still holds.
                result[0] = chargedTotal;
                return result;
            }

            var shares = new float[n];
            var bases = new int[n];
            int baseSum = 0;

            for (int i = 0; i < n; i++)
            {
                shares[i] = (Mathf.Max(0f, tileLengths[i]) / totalLength) * chargedTotal;
                bases[i] = Mathf.FloorToInt(shares[i]);
                baseSum += bases[i];
            }

            int leftover = chargedTotal - baseSum;

            var order = new int[n];
            for (int i = 0; i < n; i++)
            {
                order[i] = i;
            }

            Array.Sort(order, (a, b) =>
            {
                float remainderA = shares[a] - bases[a];
                float remainderB = shares[b] - bases[b];
                int cmp = remainderB.CompareTo(remainderA);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

            for (int i = 0; i < n; i++)
            {
                result[i] = bases[i];
            }

            for (int i = 0; i < leftover && i < n; i++)
            {
                result[order[i]] += 1;
            }

            return result;
        }
    }
}
