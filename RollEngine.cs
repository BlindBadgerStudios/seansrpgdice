using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.XPath;

namespace DiceRoller
{
    public enum CritHighlight
    {
        None = 0,
        CritSuccess = 1,
        CritFailure = 2
    }

    public class RollOutput
    {
        public bool IsEmpty { get; set; }
        public bool IsCommentOnly { get; set; }
        public bool IsFormulaStored { get; set; }
        public string StoredLabel { get; set; }
        public string StoredFormula { get; set; }
        public string RawInput { get; set; }
        public string FormulaText { get; set; }
        public string CommentText { get; set; }
        public List<DiceTermResult> Terms { get; set; }
        public string ExpandedExpression { get; set; }
        public double? FinalValue { get; set; }
        public bool IsStandaloneKeepDrop { get; set; }
        public CritHighlight CritStatus { get; set; }

        public RollOutput()
        {
            Terms = new List<DiceTermResult>();
        }

        public string FormatResultSummary()
        {
            if (IsStandaloneKeepDrop && Terms.Count == 1 && Terms[0].HasDropped)
            {
                return Terms[0].KeptSum + "/" + Terms[0].DroppedSum;
            }
            if (FinalValue.HasValue)
            {
                string valStr = FinalValue.Value.ToString("G15", CultureInfo.InvariantCulture);
                if (ExpandedExpression == valStr)
                {
                    return valStr;
                }
                return ExpandedExpression + " = " + valStr;
            }
            return ExpandedExpression ?? "";
        }

        public string FormatPlainText()
        {
            if (IsEmpty)
            {
                return "";
            }
            if (IsCommentOnly)
            {
                return "# " + CommentText;
            }
            if (IsFormulaStored)
            {
                string stored = "Stored: " + StoredLabel + " = " + StoredFormula;
                if (!string.IsNullOrEmpty(CommentText))
                {
                    stored += " # " + CommentText;
                }
                return stored;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(FormulaText);
            if (!string.IsNullOrEmpty(CommentText))
            {
                sb.Append(" # ");
                sb.Append(CommentText);
            }
            sb.Append(": ");
            foreach (DiceTermResult term in Terms)
            {
                sb.Append(term.FormatRolls());
            }
            sb.Append(" -> ");
            sb.Append(FormatResultSummary());
            return sb.ToString();
        }
    }

    public static class RollEngine
    {
        private static readonly char[] MathOperators = { '+', '*', '/', '(', ')', '-', '%' };
        private static readonly Regex DiceTokenRegex = new Regex(
            @"\b\d+d\d+(?:r\d+|kh\d+|kl\d+|d\d+|o)*\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static void SplitComment(string rawInput, out string formulaPart, out string commentPart)
        {
            if (string.IsNullOrEmpty(rawInput))
            {
                formulaPart = "";
                commentPart = "";
                return;
            }

            int hashIdx = rawInput.IndexOf('#');
            if (hashIdx >= 0)
            {
                formulaPart = rawInput.Substring(0, hashIdx).Trim();
                commentPart = rawInput.Substring(hashIdx + 1).Trim();
            }
            else
            {
                formulaPart = rawInput.Trim();
                commentPart = "";
            }
        }

        public static double Evaluate(string expression)
        {
            string xpathExpr = string.Format(
                CultureInfo.InvariantCulture,
                "number({0})",
                new Regex(@"([\+\-\*])").Replace(expression, " ${1} ").Replace("/", " div ").Replace("%", " mod "));

            object evaluated = new XPathDocument(new StringReader("<r/>"))
                .CreateNavigator()
                .Evaluate(xpathExpr);

            double result = (double)evaluated;
            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                throw new DiceException("Invalid math expression", "Invalid Formula");
            }
            return result;
        }

        public static RollOutput Execute(
            string rawInput,
            Dice dice,
            IDictionary<string, string> savedFormulas,
            bool openRollsEnabled)
        {
            if (dice == null)
            {
                throw new ArgumentNullException("dice");
            }

            RollOutput output = new RollOutput
            {
                RawInput = rawInput ?? ""
            };

            string formulaPart;
            string commentPart;
            SplitComment(rawInput, out formulaPart, out commentPart);

            output.FormulaText = formulaPart;
            output.CommentText = commentPart;

            if (string.IsNullOrWhiteSpace(formulaPart))
            {
                if (!string.IsNullOrWhiteSpace(commentPart))
                {
                    output.IsCommentOnly = true;
                }
                else
                {
                    output.IsEmpty = true;
                }
                return output;
            }

            // Label / preset assignment: label = formula [# comment]
            if (formulaPart.IndexOf('=') >= 0)
            {
                int eqIdx = formulaPart.IndexOf('=');
                string label = formulaPart.Substring(0, eqIdx).Trim();
                string valueExpr = formulaPart.Substring(eqIdx + 1).Trim();

                if (string.IsNullOrWhiteSpace(label))
                {
                    throw new DiceException("Formula label cannot be empty", "Invalid Formula");
                }
                if (valueExpr.IndexOf('=') >= 0)
                {
                    throw new DiceException("Formula can only contain one '=' character", "Invalid Formula");
                }
                if (string.IsNullOrWhiteSpace(valueExpr))
                {
                    throw new DiceException("Formula value cannot be empty", "Invalid Formula");
                }
                if (Regex.IsMatch(valueExpr, @"\b" + Regex.Escape(label) + @"\b", RegexOptions.IgnoreCase))
                {
                    throw new DiceException("Formula cannot reference itself", "Invalid Formula");
                }

                output.IsFormulaStored = true;
                output.StoredLabel = label;
                output.StoredFormula = string.IsNullOrEmpty(commentPart)
                    ? valueExpr
                    : valueExpr + " # " + commentPart;
                return output;
            }

            // Normalize formula for evaluation
            string str = formulaPart.ToLowerInvariant().Replace(" ", "");
            if (str.Length == 0)
            {
                output.IsEmpty = true;
                return output;
            }

            dice.Clear();

            // Expand saved variables/presets (whole-word, case-insensitive, stripping comments inside referenced presets)
            if (savedFormulas != null && savedFormulas.Count > 0)
            {
                // Order longest labels first so e.g. "str_mod" matches before "str"
                List<KeyValuePair<string, string>> ordered = savedFormulas
                    .Where(kv => !string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                    .OrderByDescending(kv => kv.Key.Length)
                    .ToList();

                for (int pass = 0; pass < 5; pass++)
                {
                    bool changed = false;
                    foreach (KeyValuePair<string, string> kv in ordered)
                    {
                        string varName = kv.Key.Trim().ToLowerInvariant();
                        string varFormula;
                        string varComment;
                        SplitComment(kv.Value, out varFormula, out varComment);
                        string varValue = varFormula.ToLowerInvariant().Replace(" ", "");

                        if (varName == varValue || string.IsNullOrEmpty(varValue))
                        {
                            continue;
                        }

                        // Match variable only when not immediately attached to digits or letters (avoid corrupting 1d20, kh, kl)
                        string pattern = @"(?<![a-z0-9_])" + Regex.Escape(varName) + @"(?![a-z0-9_])";
                        string replaced = Regex.Replace(str, pattern, "(" + varValue + ")", RegexOptions.IgnoreCase);
                        if (replaced != str)
                        {
                            str = replaced;
                            changed = true;
                        }
                    }
                    if (!changed)
                    {
                        break;
                    }
                }
            }

            // Detect whether the entire formula is a standalone keep/drop dice roll (e.g. "4d6kh3")
            bool isSingleDiceExpression = DiceTokenRegex.IsMatch(str) &&
                DiceTokenRegex.Match(str).Length == str.Length;

            // Parse and roll all dice terms left-to-right
            int searchPos = 0;
            while (searchPos < str.Length)
            {
                Match m = DiceTokenRegex.Match(str, searchPos);
                if (!m.Success)
                {
                    break;
                }

                string rollme = m.Value;
                if (openRollsEnabled &&
                    Regex.IsMatch(rollme, @"^1d100(?![0-9])(?!.*o)", RegexOptions.IgnoreCase))
                {
                    rollme = rollme + "o";
                }

                DiceTermResult term = dice.RollTerm(rollme);
                output.Terms.Add(term);

                string replacement = term.KeptSum.ToString(CultureInfo.InvariantCulture);
                str = str.Remove(m.Index, m.Length).Insert(m.Index, replacement);
                searchPos = m.Index + replacement.Length;
            }

            // Validate remaining math expression characters
            string tempstr = str;
            for (int i = 1; i < tempstr.Length; i++)
            {
                if (tempstr[i] == '-' && tempstr[i - 1] != '*' &&
                    tempstr[i - 1] != '/' && tempstr[i - 1] != '+' && tempstr[i - 1] != '(')
                {
                    tempstr = tempstr.Insert(i++, "+");
                }
            }

            for (int i = 0; i < tempstr.Length; i++)
            {
                if (!char.IsDigit(tempstr[i]) && !MathOperators.Contains(tempstr[i]) && tempstr[i] != '.')
                {
                    throw new DiceException("Invalid formula: " + formulaPart, "Invalid Formula");
                }
            }

            // Handle implicit multiplication like 2(3+4) or (3+4)2
            for (int i = 1; i < tempstr.Length - 1; i++)
            {
                if (tempstr[i] == '(' && char.IsDigit(tempstr[i - 1]))
                {
                    tempstr = tempstr.Insert(i, "*");
                }
                if (tempstr[i] == ')' && char.IsDigit(tempstr[i + 1]))
                {
                    tempstr = tempstr.Insert(i + 1, "*");
                }
            }

            double finalVal = Evaluate(tempstr);
            output.ExpandedExpression = str;
            output.FinalValue = finalVal;
            output.IsStandaloneKeepDrop = isSingleDiceExpression &&
                output.Terms.Count == 1 &&
                (output.Terms[0].Mode == KeepDropMode.KeepHighest || output.Terms[0].Mode == KeepDropMode.KeepLowest);

            // Evaluate crit success / crit failure accurately per dice term (fixes multi-term rollme bug)
            bool hasCritSuccess = false;
            bool hasCritFailure = false;
            foreach (DiceTermResult term in output.Terms)
            {
                if (term.IsOpenRoll && term.AllRolls.Count > 1)
                {
                    hasCritSuccess = true;
                }
                if (term.Sides == 20 && term.KeptRolls.Contains(20))
                {
                    hasCritSuccess = true;
                }
                if (term.Sides == 20 && term.KeptRolls.Contains(1))
                {
                    hasCritFailure = true;
                }
                if (term.IsOpenRoll && term.Sides == 100 && term.AllRolls.Count > 0 &&
                    (term.AllRolls[0] == 1 || term.AllRolls[0] == 2 || term.AllRolls[0] == 3))
                {
                    hasCritFailure = true;
                }
            }

            if (hasCritSuccess)
            {
                output.CritStatus = CritHighlight.CritSuccess;
            }
            else if (hasCritFailure)
            {
                output.CritStatus = CritHighlight.CritFailure;
            }
            else
            {
                output.CritStatus = CritHighlight.None;
            }

            return output;
        }
    }
}
