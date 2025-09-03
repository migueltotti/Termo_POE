using System.Runtime.CompilerServices;

namespace TermoLib
{
    public class Termo  
    {
        public List<string> Words = [];
        //public char[,] table;
        public List<List<Letter>> Table = [];
        public string DrawedWord;
        public Dictionary<char, TypedStatus> Keyboard = [];
        int CurrentWord = 0;

        public Termo()
        {
            LoadWordsFromFile("words.txt");

            LoadKeyboard();

            DrawWord();
        }

        public void LoadWordsFromFile(string fileName)
        {
            Words = File.ReadAllLines(fileName).ToList();
        }

        private void LoadKeyboard()
        {
            for(int i = 65; i <= 90; i++)
            {
                Keyboard.Add((char)i, TypedStatus.NOT_TYPED);
            }
        }

        public void DrawWord()
        {
            Random rdn = new Random();
            var index = rdn.Next(0, Words.Count);

            DrawedWord = Words[index];
        }

        public void VerifyWord(string word)
        {
            if(word.Length != 5)
            {
                throw new ArgumentException("Incorret word lenght");
            }

            var characters = new List<Letter>();

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == DrawedWord[i])
                {
                    characters.Add(new Letter(word[i], TypedStatus.RIGHT_POSITION));
                    Keyboard[word[i]] = TypedStatus.RIGHT_POSITION;
                }
                else if (DrawedWord.Contains(word[i]))
                {
                    characters.Add(new Letter(word[i], TypedStatus.WRONG_POSITION));
                    Keyboard[word[i]] = TypedStatus.WRONG_POSITION;
                }
                else
                {
                    characters.Add(new Letter(word[i], TypedStatus.NOT_IN_WORD));
                    Keyboard[word[i]] = TypedStatus.NOT_IN_WORD;
                }
            }

            Table.Add(characters);   
            CurrentWord++;
        }

        public bool IsWordCorret(string word)
        {
            return DrawedWord.Equals(word);
        }
    }
}
