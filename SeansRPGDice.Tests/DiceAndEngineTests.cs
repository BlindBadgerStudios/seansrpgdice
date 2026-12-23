using System;
using System.Collections.Generic;
using System.Linq;
using DiceRoller;
using Xunit;

namespace SeansRPGDice.Tests
{
    public class DiceAndEngineTests
    {
        private static Dice DeterministicDice(params int[] sequence)
        {
            int idx = 0;
            return new Dice((sides, reroll) =>
            {
                int val = sequence[idx % sequence.Length];
                idx++;
                return val;
            });
        }

        [Theory]
        [InlineData("1d6", 1, 6, 4000)]
        [InlineData("1d6r1", 2, 6, 4000)]
        [InlineData("1d6r2", 3, 6, 4000)]
        [InlineData("1d6r5", 6, 6, 500)]
        [InlineData("1d20", 1, 20, 8000)]
        [InlineData("1d20r1", 2, 20, 8000)]
        [InlineData("1d100", 1, 100, 15000)]
        [InlineData("1d100r5", 6, 100, 15000)]
        public void Roll_CoversExactMinAndMaxInclusiveBounds_IncludingRerolls(
            string expression, int expectedMin, int expectedMax, int trials)
        {
            Dice dice = new Dice();
            HashSet<int> seen = new HashSet<int>();

            for (int i = 0; i < trials; i++)
            {
                dice.Clear();
                int result = dice.Roll(expression);
                Assert.InRange(result, expectedMin, expectedMax);
                seen.Add(result);
            }

            Assert.Contains(expectedMin, seen);
            Assert.Contains(expectedMax, seen);
            for (int v = expectedMin; v <= expectedMax; v++)
            {
                Assert.Contains(v, seen);
            }
        }

        [Fact]
        public void KeepHighest_MatchesEmailExample_4d6kh3()
        {
            // Maurice's email example: 4d6kh3 -> 4,3,5/2 = 12/2
            Dice dice = DeterministicDice(4, 3, 5, 2);
            RollOutput output = RollEngine.Execute("4d6kh3", dice, null, false);

            Assert.Single(output.Terms);
            DiceTermResult term = output.Terms[0];
            Assert.Equal(KeepDropMode.KeepHighest, term.Mode);
            Assert.Equal(new[] { 4, 3, 5 }, term.KeptRolls);
            Assert.Equal(new[] { 2 }, term.DroppedRolls);
            Assert.Equal(12, term.KeptSum);
            Assert.Equal(2, term.DroppedSum);
            Assert.Equal("[4,3,5/2]", term.FormatRolls());
            Assert.Equal("12/2", output.FormatResultSummary());
            Assert.Equal("4d6kh3: [4,3,5/2] -> 12/2", output.FormatPlainText());
        }

        [Fact]
        public void KeepLowest_MatchesEmailExample_4d10kl2()
        {
            // Maurice's email example: 4d10kl2 -> 6,5/8,7 = 11/15
            Dice dice = DeterministicDice(6, 5, 8, 7);
            RollOutput output = RollEngine.Execute("4d10kl2", dice, null, false);

            Assert.Single(output.Terms);
            DiceTermResult term = output.Terms[0];
            Assert.Equal(KeepDropMode.KeepLowest, term.Mode);
            Assert.Equal(new[] { 6, 5 }, term.KeptRolls);
            Assert.Equal(new[] { 8, 7 }, term.DroppedRolls);
            Assert.Equal(11, term.KeptSum);
            Assert.Equal(15, term.DroppedSum);
            Assert.Equal("[6,5/8,7]", term.FormatRolls());
            Assert.Equal("11/15", output.FormatResultSummary());
            Assert.Equal("4d10kl2: [6,5/8,7] -> 11/15", output.FormatPlainText());
        }

        [Fact]
        public void KeepHighest_CaseInsensitive_AndFeedsIntoLargerFormula()
        {
            Dice dice = DeterministicDice(4, 3, 5, 2);
            RollOutput output = RollEngine.Execute("4d6KH3+2", dice, null, false);

            Assert.Equal(14, output.FinalValue);
            Assert.False(output.IsStandaloneKeepDrop);
            Assert.Equal("12+2 = 14", output.FormatResultSummary());
        }

        [Fact]
        public void KeepHighest_WithReroll_AndMultipleTerms()
        {
            Dice dice = DeterministicDice(5, 6, 2, 4, 3);
            RollOutput output = RollEngine.Execute("4d6r1kh3 + 1d4", dice, null, false);

            Assert.Equal(2, output.Terms.Count);
            Assert.Equal(15, output.Terms[0].KeptSum); // 5+6+4
            Assert.Equal(2, output.Terms[0].DroppedSum);
            Assert.Equal(3, output.Terms[1].KeptSum);
            Assert.Equal(18, output.FinalValue);
        }

        [Fact]
        public void KeepHighest_EdgeCases_CountGreaterOrEqual_AndZero()
        {
            Dice dice = DeterministicDice(3, 5, 2);
            RollOutput allKept = RollEngine.Execute("3d6kh5", dice, null, false);
            Assert.Equal(10, allKept.FinalValue);
            Assert.Empty(allKept.Terms[0].DroppedRolls);

            Assert.Throws<DiceException>(() => RollEngine.Execute("4d6kh0", new Dice(), null, false));
            Assert.Throws<DiceException>(() => RollEngine.Execute("4d6kl0", new Dice(), null, false));
            Assert.Throws<DiceException>(() => RollEngine.Execute("4d6kh2kl2", new Dice(), null, false));
            Assert.Throws<DiceException>(() => RollEngine.Execute("4d6d1kh3", new Dice(), null, false));
        }

        [Fact]
        public void DropLowest_StillWorksCorrectly()
        {
            Dice dice = DeterministicDice(2, 6, 4, 5);
            RollOutput output = RollEngine.Execute("4d6d1", dice, null, false);

            Assert.Equal(15, output.FinalValue);
            Assert.Equal(new[] { 6, 4, 5 }, output.Terms[0].KeptRolls);
            Assert.Equal(new[] { 2 }, output.Terms[0].DroppedRolls);
        }

        [Fact]
        public void CommentBreakpoint_WorksForRollsCommentsAndPresets()
        {
            Dice dice = DeterministicDice(17);
            RollOutput roll = RollEngine.Execute("1d20+5 # Perception check", dice, null, false);

            Assert.Equal("1d20+5", roll.FormulaText);
            Assert.Equal("Perception check", roll.CommentText);
            Assert.Equal(22, roll.FinalValue);
            Assert.Contains("# Perception check", roll.FormatPlainText());

            RollOutput commentOnly = RollEngine.Execute("# Round 2 begins", new Dice(), null, false);
            Assert.True(commentOnly.IsCommentOnly);
            Assert.Equal("# Round 2 begins", commentOnly.FormatPlainText());

            RollOutput stored = RollEngine.Execute("atk = 1d20+5 # Longsword", new Dice(), null, false);
            Assert.True(stored.IsFormulaStored);
            Assert.Equal("atk", stored.StoredLabel);
            Assert.Equal("1d20+5 # Longsword", stored.StoredFormula);
        }

        [Fact]
        public void VariableExpansion_StripsEmbeddedComments_AndMatchesWholeWords()
        {
            Dictionary<string, string> saved = new Dictionary<string, string>
            {
                { "str", "4 # Strength mod" }
            };
            Dice dice = DeterministicDice(12);
            RollOutput roll = RollEngine.Execute("1d20+str # Melee", dice, saved, false);

            Assert.Equal(16, roll.FinalValue);
            Assert.Equal("Melee", roll.CommentText);
        }

        [Fact]
        public void OpenRolls_ExplodeAtThreshold_AndHighlightCritSuccess()
        {
            // Thresholds: 1st roll > 89 (88+1), 2nd roll > 90 (88+2), 3rd roll <= 91 stops
            Dice dice = DeterministicDice(92, 95, 40);
            RollOutput roll = RollEngine.Execute("1d100", dice, null, true);

            Assert.Single(roll.Terms);
            Assert.True(roll.Terms[0].IsOpenRoll);
            Assert.Equal(new[] { 92, 95, 40 }, roll.Terms[0].AllRolls);
            Assert.Equal(227, roll.FinalValue);
            Assert.Equal(CritHighlight.CritSuccess, roll.CritStatus);
        }

        [Fact]
        public void CritHighlight_MultiTermFormula_DoesNotLoseFirstTermD20CritFail()
        {
            // Previously, rolling 1d20+1d6 with a 1 on d20 missed crit fail because rollme held "1d6"
            Dice dice = DeterministicDice(1, 4);
            RollOutput roll = RollEngine.Execute("1d20+1d6", dice, null, false);

            Assert.Equal(5, roll.FinalValue);
            Assert.Equal(CritHighlight.CritFailure, roll.CritStatus);
        }

        [Fact]
        public void CritHighlight_D100Rolling20_DoesNotTriggerD20CritSuccess()
        {
            Dice dice = DeterministicDice(10, 20);
            RollOutput roll = RollEngine.Execute("1d20+1d100", dice, null, false);

            Assert.Equal(CritHighlight.None, roll.CritStatus);
        }

        [Fact]
        public void OpenRolls_DoesNotApplyToD1000()
        {
            Dice dice = DeterministicDice(950);
            RollOutput roll = RollEngine.Execute("1d1000", dice, null, true);

            Assert.False(roll.Terms[0].IsOpenRoll);
            Assert.Equal(950, roll.FinalValue);
        }
    }
}
