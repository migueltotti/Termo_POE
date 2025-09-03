using System.Drawing.Drawing2D;
using System.Reflection.Metadata.Ecma335;
using TermoLib;

namespace Termo
{
    public partial class Form1 : Form
    {
        private Dictionary<char, Button> keyboardButtons = [];
        private Button[,] buttonsMatrix = new Button[6, 5];
        private HashSet<Keys> allowedCharacters = new HashSet<Keys>();
        private TermoLib.Termo termo;

        private int currentWord = 0;
        private int currentCharacter = 0;

        public Form1()
        {
            InitializeComponent();

            LoadInputButtons();

            LoadAllowedCharactersSet();

            LoadKeyBoardButtonList();
            keyboardButtons!.Values.ToList().ForEach(btn => SetButtonBorderRadius(btn, 15));

            foreach (var btn in buttonsMatrix)
            {
                SetButtonBorderRadius(btn, 15);
            }

            // Set border radius to backspace and enter buttons
            SetButtonBorderRadius(button53, 15);
            SetButtonBorderRadius(button60, 15);

            termo = new TermoLib.Termo();
            MessageBox.Show(termo.DrawedWord);
        }

        private void LoadKeyBoardButtonList()
        {
            var allowCharacterString = allowedCharacters.Select(c => c.ToString()).ToHashSet();

            foreach (var component in this.Controls)
            {
                if (component is Button)
                {
                    var keyboardButton = (Button)component;

                    if (allowCharacterString.Contains(keyboardButton.Text))
                    {
                        keyboardButtons.Add(keyboardButton.Text[0], keyboardButton);
                    }
                }
            }
        }

        private void LoadInputButtons()
        {
            // Add buttons from line 1:
            buttonsMatrix[0, 0] = button5;
            buttonsMatrix[0, 1] = button4;
            buttonsMatrix[0, 2] = button3;
            buttonsMatrix[0, 3] = button2;
            buttonsMatrix[0, 4] = button1;

            // Add buttons from line 2:
            buttonsMatrix[1, 0] = button10;
            buttonsMatrix[1, 1] = button9;
            buttonsMatrix[1, 2] = button8;
            buttonsMatrix[1, 3] = button7;
            buttonsMatrix[1, 4] = button6;

            // Add buttons from line 3:
            buttonsMatrix[2, 0] = button15;
            buttonsMatrix[2, 1] = button14;
            buttonsMatrix[2, 2] = button13;
            buttonsMatrix[2, 3] = button12;
            buttonsMatrix[2, 4] = button11;

            // Add buttons from line 4:
            buttonsMatrix[3, 0] = button20;
            buttonsMatrix[3, 1] = button19;
            buttonsMatrix[3, 2] = button18;
            buttonsMatrix[3, 3] = button17;
            buttonsMatrix[3, 4] = button16;

            // Add buttons from line 5:
            buttonsMatrix[4, 0] = button25;
            buttonsMatrix[4, 1] = button24;
            buttonsMatrix[4, 2] = button23;
            buttonsMatrix[4, 3] = button22;
            buttonsMatrix[4, 4] = button21;

            // Add buttons from line 6:
            buttonsMatrix[5, 0] = button30;
            buttonsMatrix[5, 1] = button29;
            buttonsMatrix[5, 2] = button28;
            buttonsMatrix[5, 3] = button27;
            buttonsMatrix[5, 4] = button26;
        }

        private void LoadAllowedCharactersSet()
        {
            for (int i = (int)Keys.A; i < (int)Keys.Z; i++)
            {
                allowedCharacters.Add((Keys)i);
            }
        }

        private void SetButtonBorderRadius(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            // Canto superior esquerdo
            path.AddArc(0, 0, radius, radius, 180, 90);
            // Linha superior
            path.AddLine(radius, 0, btn.Width - radius, 0);
            // Canto superior direito
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            // Linha direita
            path.AddLine(btn.Width, radius, btn.Width, btn.Height - radius);
            // Canto inferior direito
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            // Linha inferior
            path.AddLine(btn.Width - radius, btn.Height, radius, btn.Height);
            // Canto inferior esquerdo
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            // Linha esquerda
            path.AddLine(0, btn.Height - radius, 0, radius);

            path.CloseFigure();
            btn.Region = new Region(path);
        }

        private void ChangeCurrentColumnInputPosition(Keys key)
        {
            int oldColumnPosition = 0;
            int newColumnPosition = 0;

            if (key == Keys.Left && currentCharacter > 0)
            {
                oldColumnPosition = currentCharacter;
                currentCharacter--;
                newColumnPosition = currentCharacter;
            }
            else if (key == Keys.Right && currentCharacter < 4)
            {
                oldColumnPosition = currentCharacter;
                currentCharacter++;
                newColumnPosition = currentCharacter;
            }

            Button btn = buttonsMatrix[currentWord, oldColumnPosition];

            btn.FlatAppearance.BorderColor = Color.DarkRed;
            btn.FlatAppearance.BorderSize = 3;

            btn = buttonsMatrix[currentWord, newColumnPosition];

            btn.FlatAppearance.BorderColor = Color.White;
            btn.FlatAppearance.BorderSize = 3;
        }

        private void ChangeCurrentLine()
        {
            Button btn;

            if (currentWord < 5 && IsLineFilled())
            {
                LockLineInput();

                currentWord++;
                currentCharacter = 0;

                btn = buttonsMatrix[currentWord, currentCharacter];

                btn.FlatAppearance.BorderColor = Color.White;
                btn.FlatAppearance.BorderSize = 3;
            }
        }

        private void AddLetter(string letter)
        {
            Button btn;

            if (currentCharacter < 5)
            {
                btn = buttonsMatrix[currentWord, currentCharacter];

                if (btn.Text == "")
                {
                    btn.Text = letter;

                    if (currentCharacter < 4)
                    {
                        btn.FlatAppearance.BorderColor = Color.DarkRed;
                        btn.FlatAppearance.BorderSize = 3;

                        currentCharacter++;

                        btn = buttonsMatrix[currentWord, currentCharacter];

                        btn.FlatAppearance.BorderColor = Color.White;
                        btn.FlatAppearance.BorderSize = 3;
                    }

                }
            }
        }

        private bool CheckWordsMatch()
        {
            string word = "";

            for (int i = 0; i < 5; i++)
            {
                word += buttonsMatrix[currentWord, i].Text;
            }

            termo.VerifyWord(word);

            PaintVirtualKeyBoard();
            PaintTableWord();

            return termo.IsWordCorret(word);
        }

        private void PaintTableWord()
        {
            Button tableLetter;
            var currentWordFromTable = termo.Table[currentWord];

            for (int i = 0; i < 5; i++)
            {
                tableLetter = buttonsMatrix[currentWord, i];

                var color = PaintLetter(currentWordFromTable[i].Status);

                tableLetter.BackColor = color;
                tableLetter.FlatAppearance.BorderColor = color;
            }
        }

        private void PaintVirtualKeyBoard()
        {
            Button virtualKeyBoardLetter;

            foreach (var keyBoardLetter in termo.Keyboard)
            {
                if (keyboardButtons.TryGetValue(keyBoardLetter.Key, out virtualKeyBoardLetter))
                {
                    virtualKeyBoardLetter.BackColor = PaintLetter(keyBoardLetter.Value);
                }
            }
        }

        private Color PaintLetter(TypedStatus letterTypedStatus)
        {
            return letterTypedStatus switch
            {
                TypedStatus.NOT_TYPED => Color.DarkRed,
                TypedStatus.NOT_IN_WORD => Color.Gray,
                TypedStatus.WRONG_POSITION => Color.Yellow,
                TypedStatus.RIGHT_POSITION => Color.Green,
            };
        }

        private bool IsLineFilled()
        {
            for (int i = 0; i < 4; i++)
            {
                if (buttonsMatrix[currentWord, i].Text == "")
                {
                    return false;
                }
            }

            return true;
        }

        private void LockLineInput()
        {
            Button btn;

            for (int i = 0; i < 5; i++)
            {
                btn = buttonsMatrix[currentWord, i];
                //btn.FlatAppearance.BorderColor = Color.DarkRed;
                btn.Enabled = false;
            }
        }

        private void CleanInputPosition()
        {
            Button currentInputBtn;

            if (0 < currentCharacter && currentCharacter < 5)
            {
                currentInputBtn = buttonsMatrix[currentWord, currentCharacter];

                if (currentCharacter < 4 || currentInputBtn.Text == "")
                {
                    currentInputBtn.Text = "";
                    currentInputBtn.FlatAppearance.BorderColor = Color.DarkRed;

                    currentCharacter--;

                    currentInputBtn = buttonsMatrix[currentWord, currentCharacter];
                    currentInputBtn.Text = "";
                    currentInputBtn.FlatAppearance.BorderColor = Color.White;
                }
                else
                {
                    currentInputBtn.Text = "";
                    currentInputBtn.FlatAppearance.BorderColor = Color.White;
                }
            }
        }

        private void EndMatch()
        {
            foreach (var btn in buttonsMatrix)
            {
                btn.Enabled = true;
                btn.FlatAppearance.BorderColor = Color.DarkRed;
                btn.BackColor = Color.DarkRed;
                btn.Text = "";
            }

            var firtsWordLetterButton = buttonsMatrix[0, 0];
            firtsWordLetterButton.FlatAppearance.BorderColor = Color.White;
            firtsWordLetterButton.FlatAppearance.BorderSize = 3;

            foreach (var btn in keyboardButtons.Values)
            {
                btn.FlatAppearance.BorderColor = Color.DarkRed;
                btn.BackColor = Color.DarkRed;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (allowedCharacters.Contains(e.KeyCode))
            {
                AddLetter(e.KeyCode.ToString());
            }
            else if (e.KeyCode is Keys.Left or Keys.Right)
            {
                ChangeCurrentColumnInputPosition(e.KeyCode);
            }
            else if (e.KeyCode is Keys.Enter)
            {
                if (CheckWordsMatch())
                {
                    MessageBox.Show("Parab�ns, voc� acertou a palavra!");
                    EndMatch();
                }
                else if (currentWord == 5 && IsLineFilled())
                {
                    MessageBox.Show($"Voc� errou, a palavra certa era: {termo.DrawedWord}");
                    EndMatch();
                }

                ChangeCurrentLine();
            }
            else if (e.KeyCode is Keys.Back)
            {
                CleanInputPosition();
            }
        }

        private void VirtualKeyboard_Letter_Click(object sender, EventArgs e)
        {
            Button letter = (Button)sender;

            AddLetter(letter.Text);
        }

        private void VirtualKeyboard_Enter_Click(object sender, EventArgs e)
        {
            ChangeCurrentLine();

            if (CheckWordsMatch())
            {
                MessageBox.Show("Parab�ns, voc� acertou a palavra!");
                EndMatch();
            }
            else if (currentWord == 5 && IsLineFilled())
            {
                MessageBox.Show($"Voc� errou, a palavra certa era: {termo.DrawedWord}");
                EndMatch();
            }
        }

        private void VirtualKeyboard_BackSpace_Click(object sender, EventArgs e)
        {
            CleanInputPosition();
        }
    }
}
