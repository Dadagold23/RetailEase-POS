using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Web.MenuManagement.Language
{
    /// <summary>
    /// Represents a single language setting.
    /// </summary>
    public class LanguageSetting
    {
        // Value to return if no translation is found.
        public const string NO_TRANSLATION_FOUND = "";

        // All the translation pairs, e.g.
        // {english: Hello, spanish: Hola, french: Bonjour}
        private Dictionary<string, string> _languagePairs;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="englishValue"></param>
        public LanguageSetting(string englishValue)
        {
            _languagePairs = new Dictionary<string, string>();
            _languagePairs.Add("english", englishValue);
        }

        private bool CheckPreConditions(string languageId, string otherValue)
        {
            bool result = true;
            if (string.IsNullOrEmpty(languageId))
            {
                result = false;
            }
            else if (string.IsNullOrEmpty(otherValue))
            {
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Add a language pair, e.g. {French,Bonjour}
        /// </summary>
        /// <param name="languageId"></param>
        /// <param name="otherValue"></param>
        public void Add(string languageId, string otherValue)
        {
            if (CheckPreConditions(languageId, otherValue))
            {
                languageId = languageId.ToLower();
                if (_languagePairs.ContainsKey(languageId))
                {
                    _languagePairs[languageId] = otherValue;
                }
                else
                {
                    _languagePairs.Add(languageId, otherValue);
                }
            }
        }


        /// <summary>
        /// Gets the translated value of the string.
        /// </summary>
        /// <param name="languageId"></param>
        /// <returns></returns>
        public string Get(string languageId)
        {
            string result = NO_TRANSLATION_FOUND;

            if (string.IsNullOrWhiteSpace(languageId))
            {
                return result;
            }

            if (HasTranslation(languageId.ToLower()))
            {
                _languagePairs.TryGetValue(languageId.ToLower(), out result);
            }     

            return result;
        }

        /// <summary>
        /// Returns true if there is a translation for the specified language.
        /// </summary>
        /// <param name="languageId"></param>
        /// <returns></returns>
        public bool HasTranslation(string languageId)
        {
            return _languagePairs.ContainsKey(languageId);
        }
    }

}