using System;
using System.Collections.Generic;
using System.Text;

namespace ReverseVowls
{
    public class ReverseVowelsSolution
    {
        public string ReverseVowels(string s)
        {
            string vowels = "aeiouAEIOU";
            List<int> indexes = new List<int>();
            List<char> chars = new List<char>();
            List<char> finalWord = new List<char>();

            for (int i = 0; i < s.Length; i++) {
                finalWord.Add(s[i]);
                if (vowels.Any(x=> x == s[i])) { 
                    indexes.Add(i);
                    chars.Add(s[i]);
                }
            
            }
            chars.Reverse();
            for (int i = 0; i < indexes.Count; i++) {
                int index = indexes[i];
                finalWord[index] = chars[i];
            }

            return string.Join("", finalWord);

        }

    }
}
