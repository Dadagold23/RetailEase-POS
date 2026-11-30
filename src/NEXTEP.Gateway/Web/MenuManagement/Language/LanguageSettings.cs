using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace NEXTEP.Gateway.Web.MenuManagement.Language
{
    /// <summary>
    /// Represents a collection of language settings.
    /// </summary>
    public class LanguageSettings
    {
        // Store a dictionary of the english value, and the settings for that english value.
        private Dictionary<string, LanguageSetting> _languageSettings;

        // Store a list of all the languages available.
        private List<string> _languagesFound;

        // Store a grid of the languages.
        private string[,] _languageGrid;

        /// <summary>
        /// Constructor.
        /// </summary>
        public LanguageSettings()
        {
            _languageSettings = new Dictionary<string, LanguageSetting>();
            _languagesFound = new List<string>();
            _languagesFound.Add("english");
        }

        /// <summary>
        /// Return a dictionary of settings.
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, LanguageSetting> GetDictionary()
        {
            // Happens to be stored as a dictionary, so this is simple.
            return _languageSettings;
        }

        /// <summary>
        /// Helper method to put the header on the array.
        /// </summary>
        private void WriteArrayHeader()
        {
            for (int i = 0; i < _languagesFound.Count(); i++)
            {
                _languageGrid[0, i] = _languagesFound[i].ToLower();
            }
        }

        /// <summary>
        /// Size the array.
        /// </summary>
        /// <param name="result"></param>
        private void SizeArray(int languageSettingsCount, int languagesFound)
        {
            // The row count is the number of translations plus the header row.
            int rowCount = languageSettingsCount + 1;
            int colCount = languagesFound;
            _languageGrid = new string[rowCount, colCount];
        }

        /// <summary>
        /// Return a 2D array of the settings. This can be easier to work with sometimes than the dictionary of
        /// settings, which are themselves dictionaries.
        /// </summary>
        /// <returns></returns>
        public string[,] GetArray()
        {
            // Size it.
            SizeArray(_languageSettings.Count(), _languagesFound.Count());

            // Add a header.
            WriteArrayHeader();

            // Fill it with data.
            List<string> keyList = new List<string>(this._languageSettings.Keys);
            string englishValue = String.Empty;
            string languageId = String.Empty;
            int currentLanguage = 0;
            int offsetRow = 0;
            for (int key = 0; key < keyList.Count(); key++)
            {   
                string id = keyList[key]; // could the english value for import, or the attribute name on export for kiosktext elements
                offsetRow = key + 1; // offset for header
                _languageGrid[offsetRow, 0] = englishValue;
                for (currentLanguage = 0; currentLanguage < _languagesFound.Count(); currentLanguage++)
                {
                        languageId = _languagesFound[currentLanguage];
                        _languageGrid[offsetRow, currentLanguage] = _languageSettings[id].Get(languageId);
                  
                }
            }
            return _languageGrid;
        }

        /// <summary>
        /// Clear out the settings.
        /// </summary>
        public void Clear()
        {
            _languageSettings.Clear();
        }

        /// <summary>
        /// Add a single setting.
        /// </summary>
        /// <param name="englishValue"></param>
        /// <param name="languageId"></param>
        /// <param name="value"></param>
        public void Add(string englishValue, string languageId, string value)
        {
            // Guard against bad parameters.
            if (String.IsNullOrWhiteSpace(englishValue))
            {
                throw new ArgumentException(nameof(englishValue));
            }
            if (String.IsNullOrWhiteSpace(languageId))
            {
                throw new ArgumentException(nameof(languageId));
            }
            if (String.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(nameof(value));
            }

            // Add it if it isn't already in the dictionary.
            if (!_languagesFound.Contains(languageId))
            {
                _languagesFound.Add(languageId);
            }
            // Update the setting.
            LanguageSetting setting;
            if (_languageSettings.TryGetValue(englishValue, out setting))
            {
                setting.Add(languageId, value);
            }
            else
            {
                LanguageSetting languageSetting = new LanguageSetting(englishValue);
                languageSetting.Add(languageId, value);
                _languageSettings.Add(englishValue, languageSetting);
            }
        }

        /// <summary>
        /// Add from a tab delimited line. This works when there are only 2 columns of settings.
        /// </summary>
        /// <param name="languageId"></param>
        /// <param name="line"></param>
        public void AddFromLine(string languageId, string line)
        {
            if (String.IsNullOrEmpty(line))
            {
                return;
            }

            string[] pair = line.Split('\t');
            if (pair.Length < 2)
            {
                return;
            }

            string englishValue = pair[0].Trim();
            string otherValue = pair[1].Trim();

            if (!String.IsNullOrWhiteSpace(englishValue) && !String.IsNullOrWhiteSpace(otherValue))
            {
                Add(englishValue, languageId, otherValue);
            }
        }

        /// <summary>
        /// Add from an XML node. This works when the node fits a common format.
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="elementPath"></param>
        /// <param name="attributeName"></param>
        public void AddFromNode(XmlNode parentNode, string elementPath, string attributeName)
        {
            string englishValue;
            string languageId;
            string otherValue;

            // Get the english value.
            XmlElement english = (XmlElement)parentNode.SelectSingleNode($"{elementPath}[@languageid='English']");
            if (english != null)
            {
                englishValue = english.GetAttribute(attributeName);

                if (!String.IsNullOrWhiteSpace(englishValue))
                {
                    englishValue = englishValue.Trim();
                    Add(englishValue, "english", englishValue);
                    // Get all the other values.
                    XmlNodeList nodes = parentNode.SelectNodes($"{elementPath}[@languageid!='English']");
                    foreach (XmlNode node in nodes)
                    {
                        XmlElement element = (XmlElement)node;
                        languageId = element.GetAttribute("languageid");
                        languageId = languageId.Trim();
                        otherValue = element.GetAttribute(attributeName);
                        otherValue = otherValue.Trim();
                        if (!String.IsNullOrEmpty(otherValue))
                        {
                            Add(englishValue, languageId, otherValue);
                        }
                    }
                }
            }
        }
    }
}