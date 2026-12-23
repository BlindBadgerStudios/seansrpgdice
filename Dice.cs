using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DiceRoller
{
    public enum KeepDropMode
    {
        None = 0,
        DropLowest = 1,
        KeepHighest = 2,
        KeepLowest = 3
    }

    // Custom exception created for this specific application.
    public class DiceException : ApplicationException
    {
        private string errorType;

        public DiceException(string message)
            : base(message)
        { }

        public DiceException(string message, string error_type)
            : base(message)
        {
            errorType = error_type;
        }

        public string ErrorType
        {
            get { return this.errorType; }
            set { this.errorType = value; }
        }
    }

    // Structured result for a single dice term (e.g. 4d6kh3, 1d20r1, 1d100o).
    public class DiceTermResult
    {
        public string Expression { get; set; }
        public int DiceCount { get; set; }
        public int Sides { get; set; }
        public int RerollThreshold { get; set; }
        public bool IsOpenRoll { get; set; }
        public KeepDropMode Mode { get; set; }
        public List<int> KeptRolls { get; set; }
        public List<int> DroppedRolls { get; set; }
        public List<int> AllRolls { get; set; }

        public DiceTermResult()
        {
            KeptRolls = new List<int>();
            DroppedRolls = new List<int>();
            AllRolls = new List<int>();
        }

        public int KeptSum
        {
            get { return KeptRolls.Sum(); }
        }

        public int DroppedSum
        {
            get { return DroppedRolls.Sum(); }
        }

        public bool HasDropped
        {
            get { return DroppedRolls != null && DroppedRolls.Count > 0; }
        }

        public string FormatRolls()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            sb.Append(string.Join(",", KeptRolls));
            if (HasDropped)
            {
                sb.Append("/");
                sb.Append(string.Join(",", DroppedRolls));
            }
            sb.Append("]");
            return sb.ToString();
        }
    }

    // Dice class: handles cryptographically random die rolls and modifier parsing.
    public class Dice
    {
        private readonly List<DiceTermResult> term_results;
        private static readonly RandomNumberGenerator gen = RandomNumberGenerator.Create();
        private static readonly Regex dice_parse = new Regex(
            @"\b(?<dice>\d+)d(?<sides>\d+)(?:r(?<reroll>\d+)|kh(?<keepHigh>\d+)|kl(?<keepLow>\d+)|d(?<drop>\d+)|(?<open>o))*\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.RightToLeft);

        private int roll_count;
        private readonly Func<int, int, int> customRoller;

        public Dice()
            : this(null)
        {
        }

        // Optional deterministic roller hook for unit testing: (sides, rerollThreshold) => roll in [rerollThreshold+1, sides]
        public Dice(Func<int, int, int> customRoller)
        {
            this.customRoller = customRoller;
            this.roll_count = 0;
            this.term_results = new List<DiceTermResult>();
        }

        // Rolls a single die of n sides, rerolling results <= m (inclusive range: [m + 1, n]).
        private int RollSingleDie(int n, int m)
        {
            if (customRoller != null)
            {
                return customRoller(n, m);
            }

            uint range = (uint)(n - m);
            if (range == 1)
            {
                return n;
            }

            // Unbiased rejection sampling over [0, range - 1]
            uint limit = uint.MaxValue - (uint.MaxValue % range);
            byte[] temp = new byte[4];
            uint value;
            do
            {
                gen.GetBytes(temp);
                value = BitConverter.ToUInt32(temp, 0);
            } while (value >= limit);

            return m + 1 + (int)(value % range);
        }

        public DiceTermResult RollTerm(int dice, int sides, int reroll, int drop, bool openRoll, KeepDropMode keepMode, int keepCount, string expression)
        {
            if (dice < 1)
            {
                throw new DiceException("The number of dice must be at least 1", "Dice Format Error");
            }
            if (sides < 1)
            {
                throw new DiceException("The number of sides must be at least 1", "Dice Format Error");
            }
            if (reroll < 0 || reroll >= sides)
            {
                throw new DiceException("Reroll value must be less than the number of sides on the die", "Dice Format Error");
            }
            if (openRoll && (dice != 1 || sides != 100))
            {
                throw new DiceException("Only a single d100 can be used with open roll option", "Dice Format Error");
            }

            bool hasDrop = drop > 0;
            bool hasKeep = keepMode == KeepDropMode.KeepHighest || keepMode == KeepDropMode.KeepLowest;
            if (hasDrop && hasKeep)
            {
                throw new DiceException("Cannot combine drop (d) with keep (kh/kl) on the same roll", "Dice Format Error");
            }
            if (hasDrop && drop >= dice)
            {
                throw new DiceException("The number of dice to drop cannot be greater than or equal to the number of dice rolled", "Dice Format Error");
            }
            if (hasKeep && keepCount <= 0)
            {
                throw new DiceException("Keep count must be at least 1", "Dice Format Error");
            }

            List<int> allRolls = new List<int>();
            for (int index = 0; index < dice; index++)
            {
                allRolls.Add(RollSingleDie(sides, reroll));
                if (openRoll && allRolls[allRolls.Count - 1] > 88 + allRolls.Count)
                {
                    index--;
                }
                roll_count++;
            }

            List<int> keptRolls = new List<int>();
            List<int> droppedRolls = new List<int>();
            KeepDropMode effectiveMode = KeepDropMode.None;

            if (hasKeep)
            {
                effectiveMode = keepMode;
                int actualKeep = Math.Min(keepCount, allRolls.Count);
                List<int> rankedIndices;
                if (keepMode == KeepDropMode.KeepHighest)
                {
                    rankedIndices = Enumerable.Range(0, allRolls.Count)
                        .OrderByDescending(i => allRolls[i])
                        .ThenBy(i => i)
                        .ToList();
                }
                else
                {
                    rankedIndices = Enumerable.Range(0, allRolls.Count)
                        .OrderBy(i => allRolls[i])
                        .ThenBy(i => i)
                        .ToList();
                }

                HashSet<int> keptIndexSet = new HashSet<int>(rankedIndices.Take(actualKeep));
                for (int i = 0; i < allRolls.Count; i++)
                {
                    if (keptIndexSet.Contains(i))
                    {
                        keptRolls.Add(allRolls[i]);
                    }
                    else
                    {
                        droppedRolls.Add(allRolls[i]);
                    }
                }
            }
            else if (hasDrop)
            {
                effectiveMode = KeepDropMode.DropLowest;
                List<int> rankedIndices = Enumerable.Range(0, allRolls.Count)
                    .OrderBy(i => allRolls[i])
                    .ThenBy(i => i)
                    .ToList();
                HashSet<int> droppedIndexSet = new HashSet<int>(rankedIndices.Take(drop));
                for (int i = 0; i < allRolls.Count; i++)
                {
                    if (droppedIndexSet.Contains(i))
                    {
                        droppedRolls.Add(allRolls[i]);
                    }
                    else
                    {
                        keptRolls.Add(allRolls[i]);
                    }
                }
            }
            else
            {
                keptRolls.AddRange(allRolls);
            }

            DiceTermResult result = new DiceTermResult
            {
                Expression = expression ?? (dice + "d" + sides),
                DiceCount = dice,
                Sides = sides,
                RerollThreshold = reroll,
                IsOpenRoll = openRoll,
                Mode = effectiveMode,
                KeptRolls = keptRolls,
                DroppedRolls = droppedRolls,
                AllRolls = allRolls
            };

            term_results.Add(result);
            return result;
        }

        public int Roll(int dice, int sides, int reroll, int drop, bool OpenRoll)
        {
            DiceTermResult term = RollTerm(dice, sides, reroll, drop, OpenRoll, KeepDropMode.None, 0, null);
            return term.KeptSum;
        }

        public DiceTermResult RollTerm(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                throw new DiceException("Dice expression is unrecognized", "Dice Format Error");
            }

            string trimmed = str.Trim();
            Match m = dice_parse.Match(trimmed);
            if (!m.Success || m.Length != trimmed.Length)
            {
                throw new DiceException("Dice expression is unrecognized: " + trimmed, "Dice Format Error");
            }

            int dice = int.Parse(m.Groups["dice"].Value);
            int sides = int.Parse(m.Groups["sides"].Value);
            int reroll = m.Groups["reroll"].Success ? int.Parse(m.Groups["reroll"].Value) : 0;
            int drop = m.Groups["drop"].Success ? int.Parse(m.Groups["drop"].Value) : 0;
            bool hasKeepHigh = m.Groups["keepHigh"].Success;
            bool hasKeepLow = m.Groups["keepLow"].Success;
            bool open = m.Groups["open"].Success;

            if (hasKeepHigh && hasKeepLow)
            {
                throw new DiceException("Cannot combine kh (keep highest) and kl (keep lowest) on the same roll", "Dice Format Error");
            }

            KeepDropMode keepMode = KeepDropMode.None;
            int keepCount = 0;
            if (hasKeepHigh)
            {
                keepMode = KeepDropMode.KeepHighest;
                keepCount = int.Parse(m.Groups["keepHigh"].Value);
            }
            else if (hasKeepLow)
            {
                keepMode = KeepDropMode.KeepLowest;
                keepCount = int.Parse(m.Groups["keepLow"].Value);
            }

            return RollTerm(dice, sides, reroll, drop, open, keepMode, keepCount, trimmed);
        }

        public int Roll(string str)
        {
            return RollTerm(str).KeptSum;
        }

        public string RollAll(string str)
        {
            int startCount = term_results.Count;
            foreach (Match m in dice_parse.Matches(str))
            {
                DiceTermResult term = RollTerm(m.Value);
                str = str.Remove(m.Index, m.Value.Length).Insert(m.Index, term.KeptSum.ToString());
            }
            if (term_results.Count > startCount)
            {
                term_results.Reverse(startCount, term_results.Count - startCount);
            }
            return str;
        }

        public bool IsDice(string dice)
        {
            if (string.IsNullOrWhiteSpace(dice))
            {
                return false;
            }
            string trimmed = dice.Trim();
            Match m = dice_parse.Match(trimmed);
            return m.Success && m.Length == trimmed.Length;
        }

        public IList<DiceTermResult> TermResults
        {
            get { return term_results.AsReadOnly(); }
        }

        public string RollResults
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (DiceTermResult term in term_results)
                {
                    sb.Append(term.FormatRolls());
                }
                return sb.ToString();
            }
        }

        // Return how many individual die rolls have occurred since initialization or the last Clear().
        public int RollCount
        {
            get { return roll_count; }
        }

        public void Clear()
        {
            term_results.Clear();
            roll_count = 0;
        }
    }
}
