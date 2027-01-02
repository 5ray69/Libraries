namespace Libraries.Letter.UserWarningLetter
{
    /// <summary>
    /// В строке содержатся английские буквы
    /// </summary>
    public class StringContainsEnglishLetter
    {
        /// <summary>
        /// Сообщение пользователю
        /// </summary>
        /// <returns></returns>
        public string MessageForUser(string str)
        {
            string message = $@"
В строке {str}
содержатся английские буквы.

Если это буквы-близнецы с русскими буквами,
то есть получилось случайное совпадение,
то запустите код 'замена букв'.

Если вводились наименования английскими буквами,
то нужно их изменить на русские буквы.

Исправьте и запустите код заново.
";

            return message;
        }
    }
}
