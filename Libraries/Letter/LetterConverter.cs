using static System.Resources.ResXFileRef;

namespace Libraries.Letter
{
    /// <summary>
    /// Конвертер букв и символов
    /// </summary>
    public class LetterConverter
    {

        /// <summary>
        /// заменяет английские символы в строке на русские<br/>
        /// если input = "" то метод вернёт ""<br/>
        /// если input = null то метод вернёт null<br/>
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string Replace(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Сначала проверяем, есть ли вообще что заменять
            int firstReplaceIndex = -1;
            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                if (MapChar(ch) != ch)
                {
                    firstReplaceIndex = i;
                    break;
                }
            }

            if (firstReplaceIndex == -1)
                return input;

            // Создаём массив символов один раз вместо StringBuilder
            char[] buffer = input.ToCharArray();

            // Начинаем сразу с найденного индекса
            for (int i = firstReplaceIndex; i < buffer.Length; i++)
            {
                char ch = buffer[i];
                char mapped = MapChar(ch);
                if (mapped != ch)
                {
                    buffer[i] = mapped;
                }
            }

            return new string(buffer);
        }


        /// <summary>
        /// <para> Возвращает true если в строке содержится </para>
        /// <para> заглавная или строчная английская буква </para>
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public bool ContainsEnglishLetter(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z'))
                    return true;
            }

            return false;
        }

        
        private static char MapChar(char c)
        {
            //Статический потому что
            //Защита и читаемость: сразу видно, что метод «чистый» и не меняет состояние объекта.
            //Чуть выше скорость: при вызове компилятору не нужно передавать скрытую ссылку на текущий объект (this) и проверять, не равна ли она null.

            //В обычном(нестатическом) классе — можно смешивать статические и нестатические методы:
            //Нестатические(методы экземпляра) — работают с конкретным объектом(converter.Replace(...)) и имеют доступ к его полям и свойствам через this.
            //Статические(static) — принадлежат самому классу, а не конкретному объекту. Они не могут обращаться к нестатическим полям(this), но зато их спокойно можно вызывать из нестатических методов.
            switch (c)
            {
                case 'A': return 'А';
                case 'B': return 'В';
                case 'E': return 'Е';
                case 'K': return 'К';
                case 'M': return 'М';
                case 'H': return 'Н';
                case 'O': return 'О';
                case 'P': return 'Р';
                case 'C': return 'С';
                case 'T': return 'Т';
                case 'X': return 'Х';
                case 'a': return 'а';
                case 'b': return 'в';
                case 'e': return 'е';
                case 'k': return 'к';
                case 'm': return 'м';
                case 'h': return 'н';
                case 'o': return 'о';
                case 'p': return 'р';
                case 'c': return 'с';
                case 't': return 'т';
                case 'x': return 'х';
                default: return c;
            }
        }
    }
}
