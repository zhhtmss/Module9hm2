using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9hm2
{
    public class EnglishFrenchDictionary
    {
        private Dictionary<string, List<string>> dictionary;
        public EnglishFrenchDictionary()
        {
            dictionary = new Dictionary<string, List<string>>();
        }
        public void AddWord(string englishWord, List<string> frenchTranslations)
        {
            if (dictionary.ContainsKey(englishWord))
            {
                dictionary[englishWord].AddRange(frenchTranslations);
            }
            else
            {
                dictionary[englishWord] = new List<string>(frenchTranslations);
            }
            Console.WriteLine($"Word '{englishWord}' successfully added!");
        }
        public bool RemoveWord(string englishWord)
        {
            if (!dictionary.ContainsKey(englishWord))
            {
                Console.WriteLine("Word not found in the dictionary!");
                return false;
            }
            dictionary.Remove(englishWord);
            Console.WriteLine($"Word '{englishWord}' successfully removed!");
            return true;
        }
        public bool RemoveTranslation(string englishWord, string frenchTranslation)
        {
            if (!dictionary.ContainsKey(englishWord) || !dictionary[englishWord].Contains(frenchTranslation))
            {
                Console.WriteLine("Translation not found in the dictionary!");
                return false;
            }
            dictionary[englishWord].Remove(frenchTranslation);
            Console.WriteLine($"Translation '{frenchTranslation}' for word '{englishWord}' successfully removed!");
            return true;
        }
        public bool UpdateWord(string oldWord, string newWord)
        {
            if (!dictionary.ContainsKey(oldWord))
            {
                Console.WriteLine("Word not found in the dictionary!");
                return false;
            }
            var translations = dictionary[oldWord];
            dictionary.Remove(oldWord);
            dictionary[newWord] = translations;
            Console.WriteLine($"Word '{oldWord}' successfully updated to '{newWord}'!");
            return true;
        }
        public bool UpdateTranslation(string englishWord, string oldTranslation, string newTranslation)
        {
            if (dictionary.ContainsKey(englishWord))
            {
                int index = dictionary[englishWord].IndexOf(oldTranslation);
                if (index != -1)
                {
                    dictionary[englishWord][index] = newTranslation;
                    Console.WriteLine($"Translation changed from '{oldTranslation}' to '{newTranslation}'!");
                    return true;
                }
            }
            Console.WriteLine("Translation not found!");
            return false;
        }
        public List<string> SearchTranslation(string englishWord)
        {
            if (dictionary.TryGetValue(englishWord, out List<string> translations))
            {
                return translations;
            }
            return new List<string>();
        }
        public void DisplayAllWords()
        {
            Console.WriteLine("\nDictionary Contents:");
            foreach (var entry in dictionary)
            {
                Console.WriteLine($"{entry.Key}: {string.Join(", ", entry.Value)}");
            }
        }
    }
}
