namespace NEXTEP.Gateway.Web.MenuManagement.Language
{
    /// <summary>
    /// Represents a collection of language settings in a tabular/grid form.
    /// ENGLISH  FRENCH     SPANISH
    /// Hello    Bonjour    Hola
    /// Goodbye  Au Revoir  Adiós
    /// </summary>
    public class LanguageGrid
    {
        // A 2D array of strings is used behind the scenes to represent the grid.
        private string[,] _languageGrid;

        // They are indexed by row and column.
        private const int ROW_INDEX = 0;
        private const int COL_INDEX = 1;

        // The first row is always the header row.
        private const int HEADER_ROW = 0;

        // The English column is always the first column.
        private const int ENGLISH_COLUMN = 0;

        // If an index is not found, return -1.
        private const int INDEX_NOT_FOUND = -1;

        // If a string is not found, return empty string.
        private const string STRING_NOT_FOUND = "";

        // Where the data starts.
        public const int FIRST_ROW = 1;
        public const int FIRST_COL = 1;

        /// <summary>
        /// Constructor for the language grid.
        /// </summary>
        /// <param name="settings"></param>
        public LanguageGrid(LanguageSettings settings)
        {
            _languageGrid = settings.GetArray();
        }

        /// <summary>
        /// Returns the number of rows in the grid.
        /// </summary>
        public int RowCount => _languageGrid.GetLength(ROW_INDEX);

        /// <summary>
        /// Returns the number of columns in the grid.
        /// </summary>
        public int ColCount => _languageGrid.GetLength(COL_INDEX);

        /// <summary>
        /// Returns true if the grid is at least 2x2... the minimum size for it to be useful.
        /// </summary>
        public bool IsMinimimumSize => RowCount > 1 && ColCount > 1;

        /// <summary>
        /// Returns the first row that contains a specific english value.
        /// </summary>
        /// <param name="englishValue"></param>
        /// <returns></returns>
        public int GetRowIndex(string englishValue)
        {
            int result = INDEX_NOT_FOUND;
            if (!IsMinimimumSize)
            {
                return result;
            }
            string valueOnRow;
            for (int row = FIRST_ROW; row < RowCount; row++)
            {
                valueOnRow = GetEnglishValue(row);
                if (valueOnRow == englishValue)
                {
                    result = row;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Returns the first column that contains a specific language id, e.g. spanish.
        /// </summary>
        /// <param name="languageId"></param>
        /// <returns></returns>
        public int GetColumnIndex(string languageId)
        {
            int result = INDEX_NOT_FOUND;
            if (!IsMinimimumSize)
            {
                return result;
            }
            string valueOnCol;
            for (int col = FIRST_COL; col < ColCount; col++)
            {
                valueOnCol = _languageGrid[ENGLISH_COLUMN, col];
                if (valueOnCol.ToLower() == languageId.ToLower())
                {
                    result = col;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Returns the language specified in the given column.
        /// </summary>
        /// <param name="columnIndex"></param>
        /// <returns></returns>
        public string GetLanguageId(int columnIndex)
        {
            string result = STRING_NOT_FOUND;
            if (!IsMinimimumSize)
            {
                return result;
            }
            if (columnIndex > ColCount)
            {
                return result;
            }
            return _languageGrid[HEADER_ROW, columnIndex];
        }

        /// <summary>
        /// Returns the value at the specific row and column.
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        public string GetValue(int row, int col)
        {
            string result = STRING_NOT_FOUND;
            if (row < RowCount && col < ColCount)
            {
                result = _languageGrid[row, col];
            }
            return result;
        }

        /// <summary>
        /// Returns the english value in the specified row.
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        public string GetEnglishValue(int row)
        {
            string result = STRING_NOT_FOUND;
            if (!IsMinimimumSize)
            {
                return result;
            }

            result = _languageGrid[row, ENGLISH_COLUMN];

            return result;
        }

        /// <summary>
        /// Returns a translation of the english value into the other language.
        /// </summary>
        /// <param name="englishValue"></param>
        /// <param name="languageId"></param>
        /// <returns></returns>
        public string GetTranslationValue(string englishValue, string languageId)
        {
            string result = STRING_NOT_FOUND;
            if (!IsMinimimumSize)
            {
                return result;
            }
            int rowIndex = GetRowIndex(englishValue);
            int colIndex = GetColumnIndex(languageId);
            if (colIndex != INDEX_NOT_FOUND && rowIndex != INDEX_NOT_FOUND)
            {
                result = _languageGrid[rowIndex, colIndex];
            }
            return result;
        }
    }
}