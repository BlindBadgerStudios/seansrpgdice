using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DiceRoller
{
    public partial class MainForm : Form
    {
        private int histIndex;
        private readonly List<string> formulaHistory;
        private readonly Dice dice;
        private bool syncingOneClick;

        private static readonly Color CritSuccessBackColor = Color.FromArgb(218, 245, 218);
        private static readonly Color CritFailureBackColor = Color.FromArgb(250, 218, 218);
        private static readonly Color HighDieForeColor = Color.DarkGreen;
        private static readonly Color LowDieForeColor = Color.Crimson;
        private static readonly Color DroppedDieForeColor = Color.Gray;
        private static readonly Color CommentForeColor = Color.SlateGray;

        public MainForm()
        {
            InitializeComponent();
            histIndex = 0;
            formulaHistory = new List<string>();
            dice = new Dice();
            syncingOneClick = false;
        }

        private Dictionary<string, string> GetSavedFormulas()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < gridFormulas.Rows.Count; i++)
            {
                object keyObj = gridFormulas.Rows[i].Cells[0].Value;
                object valObj = gridFormulas.Rows[i].Cells[1].Value;
                if (keyObj != null && valObj != null)
                {
                    string key = keyObj.ToString().Trim();
                    string val = valObj.ToString().Trim();
                    if (!string.IsNullOrEmpty(key))
                    {
                        map[key] = val;
                    }
                }
            }
            return map;
        }

        private void UpsertSavedFormula(string label, string formula)
        {
            for (int i = 0; i < gridFormulas.Rows.Count; i++)
            {
                object keyObj = gridFormulas.Rows[i].Cells[0].Value;
                if (keyObj != null && string.Equals(keyObj.ToString().Trim(), label, StringComparison.OrdinalIgnoreCase))
                {
                    gridFormulas.Rows[i].Cells[0].Value = label;
                    gridFormulas.Rows[i].Cells[1].Value = formula;
                    return;
                }
            }
            gridFormulas.Rows.Add(label, formula);
        }

        private void ExecuteAndAppend(string rawInput, bool recordInFormulaHistory)
        {
            try
            {
                RollOutput result = RollEngine.Execute(rawInput, dice, GetSavedFormulas(), chkOpenRoll.Checked);
                if (result.IsEmpty)
                {
                    return;
                }

                if (result.IsFormulaStored)
                {
                    UpsertSavedFormula(result.StoredLabel, result.StoredFormula);
                }

                AppendRollToHistory(result);

                if (recordInFormulaHistory)
                {
                    formulaHistory.Add(rawInput);
                    histIndex = formulaHistory.Count;
                }
            }
            catch (DiceException ex)
            {
                MessageBox.Show(ex.Message, ex.ErrorType);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void AppendSegment(string text, Color foreColor, Color backColor, FontStyle style)
        {
            rtbHistory.SelectionStart = rtbHistory.TextLength;
            rtbHistory.SelectionLength = 0;
            rtbHistory.SelectionColor = foreColor;
            rtbHistory.SelectionBackColor = backColor;
            Font baseFont = rtbHistory.Font;
            if (baseFont.Style != style)
            {
                rtbHistory.SelectionFont = new Font(baseFont, style);
            }
            else
            {
                rtbHistory.SelectionFont = baseFont;
            }
            rtbHistory.AppendText(text);
        }

        private void ResetHistorySelectionStyle()
        {
            rtbHistory.SelectionStart = rtbHistory.TextLength;
            rtbHistory.SelectionLength = 0;
            rtbHistory.SelectionColor = rtbHistory.ForeColor;
            rtbHistory.SelectionBackColor = rtbHistory.BackColor;
            rtbHistory.SelectionFont = rtbHistory.Font;
        }

        private void AppendRollToHistory(RollOutput result)
        {
            Color defaultFore = rtbHistory.ForeColor;
            Color defaultBack = rtbHistory.BackColor;

            // Ensure new roll starts cleanly on its own line without mangling inline notes
            if (rtbHistory.TextLength > 0 && !rtbHistory.Text.EndsWith("\n"))
            {
                AppendSegment(Environment.NewLine, defaultFore, defaultBack, FontStyle.Regular);
            }

            if (result.IsCommentOnly)
            {
                AppendSegment("# " + result.CommentText + Environment.NewLine, CommentForeColor, defaultBack, FontStyle.Italic);
                ResetHistorySelectionStyle();
                rtbHistory.ScrollToCaret();
                return;
            }

            if (result.IsFormulaStored)
            {
                AppendSegment(result.FormatPlainText() + Environment.NewLine, defaultFore, defaultBack, FontStyle.Regular);
                ResetHistorySelectionStyle();
                rtbHistory.ScrollToCaret();
                return;
            }

            Color lineBack = defaultBack;
            if (chkHighlight.Checked)
            {
                if (result.CritStatus == CritHighlight.CritSuccess)
                {
                    lineBack = CritSuccessBackColor;
                }
                else if (result.CritStatus == CritHighlight.CritFailure)
                {
                    lineBack = CritFailureBackColor;
                }
            }

            // Formula header
            AppendSegment(result.FormulaText, defaultFore, lineBack, FontStyle.Bold);
            if (!string.IsNullOrEmpty(result.CommentText))
            {
                AppendSegment(" # " + result.CommentText, CommentForeColor, lineBack, FontStyle.Italic);
            }
            AppendSegment(": ", defaultFore, lineBack, FontStyle.Regular);

            // Individual dice terms with optional high/low highlighting
            bool highlightHighLow = chkHighlightHighLow.Checked;
            foreach (DiceTermResult term in result.Terms)
            {
                bool canHighlightHighLow = highlightHighLow &&
                    term.AllRolls.Count > 1 &&
                    term.AllRolls.Max() != term.AllRolls.Min();
                int maxVal = canHighlightHighLow ? term.AllRolls.Max() : int.MinValue;
                int minVal = canHighlightHighLow ? term.AllRolls.Min() : int.MaxValue;

                AppendSegment("[", defaultFore, lineBack, FontStyle.Regular);
                for (int i = 0; i < term.KeptRolls.Count; i++)
                {
                    int val = term.KeptRolls[i];
                    Color dieColor = defaultFore;
                    FontStyle dieStyle = FontStyle.Regular;
                    if (canHighlightHighLow)
                    {
                        if (val == maxVal)
                        {
                            dieColor = HighDieForeColor;
                            dieStyle = FontStyle.Bold;
                        }
                        else if (val == minVal)
                        {
                            dieColor = LowDieForeColor;
                            dieStyle = FontStyle.Bold;
                        }
                    }
                    AppendSegment(val.ToString(), dieColor, lineBack, dieStyle);
                    if (i < term.KeptRolls.Count - 1)
                    {
                        AppendSegment(",", defaultFore, lineBack, FontStyle.Regular);
                    }
                }

                if (term.HasDropped)
                {
                    AppendSegment("/", DroppedDieForeColor, lineBack, FontStyle.Regular);
                    for (int i = 0; i < term.DroppedRolls.Count; i++)
                    {
                        int val = term.DroppedRolls[i];
                        Color dieColor = DroppedDieForeColor;
                        FontStyle dieStyle = FontStyle.Regular;
                        if (canHighlightHighLow && val == minVal)
                        {
                            dieColor = LowDieForeColor;
                        }
                        else if (canHighlightHighLow && val == maxVal)
                        {
                            dieColor = HighDieForeColor;
                        }
                        AppendSegment(val.ToString(), dieColor, lineBack, dieStyle);
                        if (i < term.DroppedRolls.Count - 1)
                        {
                            AppendSegment(",", DroppedDieForeColor, lineBack, FontStyle.Regular);
                        }
                    }
                }

                AppendSegment("]", defaultFore, lineBack, FontStyle.Regular);
            }

            // Result summary
            AppendSegment(" -> ", defaultFore, lineBack, FontStyle.Regular);
            AppendSegment(result.FormatResultSummary(), defaultFore, lineBack, FontStyle.Bold);
            AppendSegment(Environment.NewLine, defaultFore, defaultBack, FontStyle.Regular);

            ResetHistorySelectionStyle();
            rtbHistory.ScrollToCaret();
        }

        // Quick-roll toolbar buttons (1d4, 1d6, 1d8, 1d10, 1d12, 1d20, 1d100)
        private void QuickRollButton_Click(object sender, EventArgs e)
        {
            ToolStripButton btn = sender as ToolStripButton;
            if (btn == null || btn.Tag == null)
            {
                return;
            }
            string formula = btn.Tag.ToString();
            ExecuteAndAppend(formula, true);
            txtInput.Focus();
        }

        // Handle Enter key to submit the input
        private void txtInput_OnEnter(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                e.Handled = true;
                string raw = txtInput.Text;
                if (string.IsNullOrWhiteSpace(raw))
                {
                    return;
                }
                ExecuteAndAppend(raw, true);
                txtInput.Clear();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Sean's RPG Dice Roller" + Environment.NewLine +
                "Created by Sean Wells and Thomas Wild." + Environment.NewLine +
                "Send feedback to the GitHub repository:" + Environment.NewLine +
                "https://github.com/BlindBadgerStudios/seansrpgdice" + Environment.NewLine +
                Environment.NewLine +
                "Extra Thanks to..." + Environment.NewLine +
                "Aaron Biegalski" + Environment.NewLine +
                "Trevor Hoagland" + Environment.NewLine +
                "Maurice & Svona (feature ideas, bug reports, and patience!)",
                "About...");
        }

        private void instructionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string helpText =
                "SEAN'S RPG DICE ROLLER — INSTRUCTIONS & REFERENCE" + Environment.NewLine +
                "=================================================" + Environment.NewLine + Environment.NewLine +
                "1. BASIC ROLLS & MATH" + Environment.NewLine +
                "   Type a formula in the bottom box and press Enter (Up/Down recalls past formulas)." + Environment.NewLine +
                "   Standard mathematical order of operations and parentheses are supported:" + Environment.NewLine +
                "     2d6                 Roll two 6-sided dice" + Environment.NewLine +
                "     6d6+24-10/2         Dice with arithmetic modifiers (+, -, *, /, %)" + Environment.NewLine +
                "     10d4+2d6-5+3/2      Multiple dice groups in one formula" + Environment.NewLine +
                "     1d100*1.1           Decimal multipliers" + Environment.NewLine +
                "     10d4+(2d6-5)+3/2    Parentheses and implicit multiplication like 2(1d6+1)" + Environment.NewLine + Environment.NewLine +
                "2. DICE MODIFIERS" + Environment.NewLine +
                "   Modifiers can be combined on a dice term (case-insensitive):" + Environment.NewLine +
                "     rN   Reroll N and lower (e.g. 1d6r1 rolls 2..6; 2d6r2 rolls 3..6)" + Environment.NewLine +
                "     khN  Keep highest N dice (e.g. 4d6kh3 -> [4,3,5/2] -> 12/2)" + Environment.NewLine +
                "     klN  Keep lowest N dice  (e.g. 4d10kl2 -> [6,5/8,7] -> 11/15)" + Environment.NewLine +
                "     dN   Drop lowest N dice  (e.g. 4d6d1 drops the single lowest die)" + Environment.NewLine +
                "     o    Open roll on 1d100  (e.g. 1d100o explodes on 90+, threshold rises +1 each roll)" + Environment.NewLine +
                "   Example combining modifiers: 4d6r1kh3+2 (reroll 1s, keep highest 3, add 2)." + Environment.NewLine + Environment.NewLine +
                "3. COMMENTS WITH #" + Environment.NewLine +
                "   Anything after # is treated as a roll comment and ignored by the dice math:" + Environment.NewLine +
                "     1d20+5 # Perception check" + Environment.NewLine +
                "     # Round 2 begins   (standalone note line)" + Environment.NewLine + Environment.NewLine +
                "4. SAVED PRESETS & VARIABLES" + Environment.NewLine +
                "   Save a formula or stat using '=':" + Environment.NewLine +
                "     cha = 4" + Environment.NewLine +
                "     atk = 1d20+cha # Rapier attack" + Environment.NewLine +
                "   Reference saved variables inside other formulas (e.g. 1d20+cha)." + Environment.NewLine +
                "   - Double-click a preset to load it into the input box." + Environment.NewLine +
                "   - Check 'One-click roll presets' (or Campaign Options -> One-Click Presets) to roll" + Environment.NewLine +
                "     any preset immediately with a single click." + Environment.NewLine +
                "   - Right-click any preset for Roll Now, Load into Input, or Delete Preset." + Environment.NewLine + Environment.NewLine +
                "5. QUICK ROLL BAR & HARD RESET" + Environment.NewLine +
                "   - Use the Quick Roll bar below the menu for instant 1d4, 1d6, 1d8, 1d10, 1d12, 1d20, and 1d100 rolls." + Environment.NewLine +
                "   - Hard Reset (toolbar or File -> Hard Reset...) clears history, presets, and input and" + Environment.NewLine +
                "     restores default options (prompts for confirmation if session data exists)." + Environment.NewLine + Environment.NewLine +
                "6. EDITABLE ROLL HISTORY & SAVING" + Environment.NewLine +
                "   - Click anywhere in the Roll History box to type freeform session notes directly." + Environment.NewLine +
                "   - New rolls always append cleanly at the bottom without overwriting your notes." + Environment.NewLine +
                "   - Save and Load Roll History or Formulas as plain .txt files via File -> Save... / Load...." + Environment.NewLine + Environment.NewLine +
                "7. CAMPAIGN OPTIONS" + Environment.NewLine +
                "   - Open Rolls: automatically applies Anima-style exploding open rolls to 1d100." + Environment.NewLine +
                "   - Highlight Crit Success/Failure: tints Natural 20s / exploding open rolls green and" + Environment.NewLine +
                "     Natural 1s / open-roll fumbles (1-3) red." + Environment.NewLine +
                "   - Highlight High/Low Rolls: highlights the highest (green) and lowest (red) die values" + Environment.NewLine +
                "     when rolling multiple dice at once.";

            using (Form helpForm = new Form())
            {
                helpForm.Text = "Instructions — Sean's RPG Dice Roller";
                helpForm.Size = new Size(680, 540);
                helpForm.StartPosition = FormStartPosition.CenterParent;
                helpForm.MinimizeBox = false;

                TextBox tb = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 9.5F),
                    Text = helpText,
                    BackColor = SystemColors.Window
                };
                tb.SelectionStart = 0;
                tb.SelectionLength = 0;

                Button btnClose = new Button
                {
                    Text = "Close",
                    DialogResult = DialogResult.OK,
                    Dock = DockStyle.Bottom,
                    Height = 32
                };

                helpForm.Controls.Add(tb);
                helpForm.Controls.Add(btnClose);
                helpForm.AcceptButton = btnClose;
                helpForm.ShowDialog(this);
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbHistory.Clear();
            formulaHistory.Clear();
            histIndex = 0;
        }

        private bool HasNonDefaultState()
        {
            return rtbHistory.TextLength > 0
                || gridFormulas.Rows.Count > 0
                || !string.IsNullOrEmpty(txtInput.Text)
                || !chkOpenRoll.Checked
                || !chkHighlight.Checked
                || !chkHighlightHighLow.Checked
                || chkOneClickPresets.Checked;
        }

        private void hardReset_Click(object sender, EventArgs e)
        {
            if (HasNonDefaultState())
            {
                DialogResult confirm = MessageBox.Show(
                    "This will clear all roll history, saved presets, and formula input, and restore all default options.\n\nAre you sure you want to perform a Hard Reset?",
                    "Confirm Hard Reset",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            rtbHistory.Clear();
            formulaHistory.Clear();
            histIndex = 0;
            txtInput.Clear();
            gridFormulas.Rows.Clear();
            dice.Clear();

            chkOpenRoll.Checked = true;
            chkHighlight.Checked = true;
            chkHighlightHighLow.Checked = true;
            SetOneClickPresets(false);
            txtInput.Focus();
        }

        private void SetOneClickPresets(bool enabled)
        {
            if (syncingOneClick)
            {
                return;
            }
            syncingOneClick = true;
            try
            {
                chkOneClickPresets.Checked = enabled;
                chkOneClickPresetsMenu.Checked = enabled;
                colFormula.HeaderText = enabled
                    ? "Saved Presets (Click to roll)"
                    : "Saved Presets (Double-click)";
            }
            finally
            {
                syncingOneClick = false;
            }
        }

        private void chkOneClickPresets_CheckedChanged(object sender, EventArgs e)
        {
            SetOneClickPresets(chkOneClickPresets.Checked);
        }

        private void chkOneClickPresetsMenu_CheckedChanged(object sender, EventArgs e)
        {
            SetOneClickPresets(chkOneClickPresetsMenu.Checked);
        }

        private void gridFormulas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!chkOneClickPresets.Checked || e.RowIndex < 0 || e.RowIndex >= gridFormulas.Rows.Count)
            {
                return;
            }
            object valObj = gridFormulas.Rows[e.RowIndex].Cells[1].Value;
            if (valObj != null)
            {
                ExecuteAndAppend(valObj.ToString(), true);
                txtInput.Focus();
            }
        }

        private void gridFormulas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (chkOneClickPresets.Checked || e.RowIndex < 0 || e.RowIndex >= gridFormulas.Rows.Count)
            {
                return;
            }
            object valObj = gridFormulas.Rows[e.RowIndex].Cells[1].Value;
            if (valObj != null)
            {
                txtInput.Text = valObj.ToString();
                txtInput.Focus();
            }
        }

        private void ctxRollPreset_Click(object sender, EventArgs e)
        {
            if (gridFormulas.SelectedRows.Count == 0)
            {
                return;
            }
            object valObj = gridFormulas.SelectedRows[0].Cells[1].Value;
            if (valObj != null)
            {
                ExecuteAndAppend(valObj.ToString(), true);
                txtInput.Focus();
            }
        }

        private void ctxEditPreset_Click(object sender, EventArgs e)
        {
            if (gridFormulas.SelectedRows.Count == 0)
            {
                return;
            }
            object valObj = gridFormulas.SelectedRows[0].Cells[1].Value;
            if (valObj != null)
            {
                txtInput.Text = valObj.ToString();
                txtInput.Focus();
            }
        }

        private void ctxDeletePreset_Click(object sender, EventArgs e)
        {
            if (gridFormulas.SelectedRows.Count == 0)
            {
                return;
            }
            gridFormulas.Rows.Remove(gridFormulas.SelectedRows[0]);
        }

        private void saveTxtFile(string saveType, string text2save)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.DefaultExt = "txt";
                sfd.Title = "Save " + saveType + " File";
                sfd.FileName = saveType.Replace(" ", "");
                sfd.Filter = "Txt Files|*.txt|All Files|*.*";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, text2save, Encoding.UTF8);
                }
            }
        }

        // Save the roll history (including any inline notes) to a text file
        private void rollHistoryToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string saveme = "Roll History for: " + DateTime.Now + Environment.NewLine + rtbHistory.Text;
            saveTxtFile("Roll History", saveme);
        }

        // Save the stored formulas to a text file
        private void rollHistoryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            StringBuilder saveme = new StringBuilder();
            saveme.AppendLine("Formulas: " + DateTime.Now);
            for (int i = 0; i < gridFormulas.Rows.Count; i++)
            {
                saveme.AppendLine(gridFormulas.Rows[i].Cells[0].Value + "," + gridFormulas.Rows[i].Cells[1].Value);
            }
            saveTxtFile("Formulas", saveme.ToString());
        }

        private void loadTxtFile(string openType)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.DefaultExt = "txt";
                ofd.Title = "Open File...";
                ofd.FileName = openType.Replace(" ", "");
                ofd.Filter = "Txt Files|*.txt|All Files|*.*";

                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string[] lines = File.ReadAllLines(ofd.FileName);
                if (lines.Length == 0)
                {
                    throw new DiceException("The selected file is empty", "Invalid File format");
                }

                switch (openType)
                {
                    case "Formulas":
                        if (!lines[0].StartsWith("Formulas:"))
                        {
                            throw new DiceException("This file was not created by this program", "Invalid File format");
                        }
                        gridFormulas.Rows.Clear();
                        for (int i = 1; i < lines.Length; i++)
                        {
                            int comma = lines[i].IndexOf(',');
                            if (comma > 0)
                            {
                                gridFormulas.Rows.Add(
                                    lines[i].Substring(0, comma),
                                    lines[i].Substring(comma + 1));
                            }
                        }
                        break;

                    case "Roll History":
                        if (!lines[0].StartsWith("Roll History for:"))
                        {
                            throw new DiceException("This file was not created by this program", "Invalid File format");
                        }
                        StringBuilder sb = new StringBuilder();
                        for (int i = 0; i < lines.Length; i++)
                        {
                            sb.AppendLine(lines[i].Replace("|", Environment.NewLine));
                        }
                        rtbHistory.Text = sb.ToString();
                        ResetHistorySelectionStyle();
                        break;
                }
            }
        }

        private void rollHistoryToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                loadTxtFile("Roll History");
            }
            catch (DiceException ex)
            {
                MessageBox.Show(ex.Message, ex.ErrorType);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void formulasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                loadTxtFile("Formulas");
            }
            catch (DiceException ex)
            {
                MessageBox.Show(ex.Message, ex.ErrorType);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Up/Down arrow formula history recall
        private void txtTest(object sender, PreviewKeyDownEventArgs e)
        {
            if (formulaHistory.Count == 0)
            {
                return;
            }

            if (e.KeyCode == Keys.Up)
            {
                if (histIndex > 0)
                {
                    histIndex--;
                }
                txtInput.Text = formulaHistory[histIndex];
                txtInput.SelectionStart = txtInput.Text.Length;
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (histIndex < formulaHistory.Count - 1)
                {
                    histIndex++;
                    txtInput.Text = formulaHistory[histIndex];
                    txtInput.SelectionStart = txtInput.Text.Length;
                }
                else
                {
                    histIndex = formulaHistory.Count;
                    txtInput.Clear();
                }
            }
        }
    }
}
