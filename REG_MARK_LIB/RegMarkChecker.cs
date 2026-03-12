using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace REG_MARK_LIB
{
    public class RegMarkChecker
    {
        // Допустимые буквы для номеров (кириллица, имеющая латинские аналоги)
        private static readonly char[] AllowedLetters = { 'А', 'В', 'Е', 'К', 'М', 'Н', 'О', 'Р', 'С', 'Т', 'У', 'Х' };

        // Соответствие кириллицы латинице для внутреннего представления
        private static readonly Dictionary<char, char> CyrillicToLatin = new Dictionary<char, char>
        {
            {'А', 'A'}, {'В', 'B'}, {'Е', 'E'}, {'К', 'K'}, {'М', 'M'},
            {'Н', 'H'}, {'О', 'O'}, {'Р', 'P'}, {'С', 'C'}, {'Т', 'T'},
            {'У', 'Y'}, {'Х', 'X'}
        };

        // Соответствие латиницы кириллице для вывода
        private static readonly Dictionary<char, char> LatinToCyrillic = new Dictionary<char, char>
        {
            {'A', 'А'}, {'B', 'В'}, {'E', 'Е'}, {'K', 'К'}, {'M', 'М'},
            {'H', 'Н'}, {'O', 'О'}, {'P', 'Р'}, {'C', 'С'}, {'T', 'Т'},
            {'Y', 'У'}, {'X', 'Х'}
        };

        // Коды регионов из файла Region Codes.xlsx (колонка D "Code")
        private static readonly HashSet<string> ValidRegionCodes = new HashSet<string>
        {
            "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13", "14", "15", "16", "17",
            "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34",
            "35", "36", "37", "38", "39", "40", "41", "42", "43", "44", "45", "46", "47", "48", "49", "50", "51",
            "52", "53", "54", "55", "56", "57", "58", "59", "60", "61", "62", "63", "64", "65", "66", "67", "68",
            "69", "70", "71", "72", "73", "74", "75", "76", "77", "78", "79", "80", "81", "82", "83", "84", "85",
            "86", "87", "88", "89", "90", "91", "92", "93", "94", "95", "96", "97", "98", "99", "102", "111", "113",
            "116", "121", "123", "124", "125", "126", "134", "136", "138", "142", "150", "152", "154", "156", "159",
            "161", "163", "164", "173", "174", "177", "178", "186", "190", "196", "197", "199", "750", "777"
        };

        /// <summary>
        /// Проверяет корректность номерного знака формата a999aa999
        /// </summary>
        public static bool CheckMark(string mark)
        {
            if (string.IsNullOrEmpty(mark))
                return false;

            // Приводим к верхнему регистру для проверки
            mark = mark.ToUpper();

            // Регулярное выражение для формата: буква + 3 цифры + 2 буквы + 2-3 цифры
            // На латинице для проверки, но на вход может быть кириллица
            string pattern = @"^[ABEKMHOPCTYX]\d{3}[ABEKMHOPCTYX]{2}\d{2,3}$";

            // Конвертируем кириллицу в латиницу для проверки по регулярному выражению
            string latinMark = ConvertToLatin(mark);

            if (!Regex.IsMatch(latinMark, pattern))
                return false;

            // Извлекаем код региона (последние 2-3 цифры)
            string regionCode = ExtractRegionCode(mark);

            // Проверяем существование кода региона
            return ValidRegionCodes.Contains(regionCode);
        }

        /// <summary>
        /// Возвращает следующий номер в серии
        /// </summary>
        public static string GetNextMarkAfter(string mark)
        {
            if (!CheckMark(mark))
                throw new ArgumentException("Некорректный номерной знак");

            // Приводим к верхнему регистру
            mark = mark.ToUpper();

            // Разбираем номер на части
            char letter1 = mark[0];
            string digits = mark.Substring(1, 3);
            char letter2 = mark[4];
            char letter3 = mark[5];
            string region = mark.Substring(6);

            // Увеличиваем номер
            int number = int.Parse(digits);
            number++;

            if (number <= 999)
            {
                // Просто увеличили цифры
                return $"{letter1}{number:D3}{letter2}{letter3}{region}";
            }

            // Цифры переполнились - переходим к следующей комбинации букв
            number = 1;

            // Увеличиваем последние две буквы
            var (newLetter2, newLetter3) = GetNextLetterPair(letter2, letter3);

            if (newLetter2 != letter2 || newLetter3 != letter3)
            {
                return $"{letter1}{number:D3}{newLetter2}{newLetter3}{region}";
            }

            // Последние буквы переполнились - меняем первую букву
            char newLetter1 = GetNextLetter(letter1);

            // Если первая буква тоже переполнилась, начинаем новую серию
            if (newLetter1 == letter1)
            {
                // Теоретически здесь нужно увеличить код региона,
                // но по заданию достаточно вернуть "out of stock" в таких случаях
                return "out of stock";
            }

            return $"{newLetter1}{number:D3}{AllowedLetters[0]}{AllowedLetters[0]}{region}";
        }

        /// <summary>
        /// Возвращает следующий номер в заданном диапазоне
        /// </summary>
        public static string GetNextMarkAfterInRange(string prevMark, string rangeStart, string rangeEnd)
        {
            if (!CheckMark(prevMark) || !CheckMark(rangeStart) || !CheckMark(rangeEnd))
                throw new ArgumentException("Некорректный номерной знак");

            // Проверяем, что prevMark находится в диапазоне
            if (CompareMarks(prevMark, rangeStart) < 0 || CompareMarks(prevMark, rangeEnd) > 0)
                return "out of stock";

            string next = GetNextMarkAfter(prevMark);

            if (next == "out of stock")
                return "out of stock";

            // Проверяем, что следующий номер не выходит за rangeEnd
            if (CompareMarks(next, rangeEnd) > 0)
                return "out of stock";

            return next;
        }

        /// <summary>
        /// Возвращает количество возможных номеров между двумя номерами (включительно)
        /// </summary>
        public static int GetCombinationsCountInRange(string mark1, string mark2)
        {
            if (!CheckMark(mark1) || !CheckMark(mark2))
                throw new ArgumentException("Некорректный номерной знак");

            // Убеждаемся, что mark1 <= mark2
            if (CompareMarks(mark1, mark2) > 0)
            {
                string temp = mark1;
                mark1 = mark2;
                mark2 = temp;
            }

            int count = 0;
            string current = mark1;

            while (CompareMarks(current, mark2) <= 0)
            {
                count++;
                string next = GetNextMarkAfter(current);
                if (next == "out of stock")
                    break;
                current = next;
            }

            return count;
        }

        #region Private Helper Methods

        /// <summary>
        /// Конвертирует кириллические буквы номера в латиницу
        /// </summary>
        private static string ConvertToLatin(string mark)
        {
            char[] result = new char[mark.Length];
            for (int i = 0; i < mark.Length; i++)
            {
                if (CyrillicToLatin.ContainsKey(mark[i]))
                    result[i] = CyrillicToLatin[mark[i]];
                else
                    result[i] = mark[i];
            }
            return new string(result);
        }

        /// <summary>
        /// Конвертирует латинские буквы номера в кириллицу
        /// </summary>
        private static string ConvertToCyrillic(string mark)
        {
            char[] result = new char[mark.Length];
            for (int i = 0; i < mark.Length; i++)
            {
                if (LatinToCyrillic.ContainsKey(mark[i]))
                    result[i] = LatinToCyrillic[mark[i]];
                else
                    result[i] = mark[i];
            }
            return new string(result);
        }

        /// <summary>
        /// Извлекает код региона из номера
        /// </summary>
        private static string ExtractRegionCode(string mark)
        {
            // Код региона может быть 2 или 3 цифры в конце
            for (int i = mark.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(mark[i]))
                {
                    return mark.Substring(i + 1);
                }
            }
            return mark;
        }

        /// <summary>
        /// Возвращает следующую букву из допустимого набора
        /// </summary>
        private static char GetNextLetter(char current)
        {
            int index = Array.IndexOf(AllowedLetters, current);
            if (index == -1)
            {
                // Если пришла латиница, конвертируем
                if (LatinToCyrillic.ContainsKey(current))
                {
                    current = LatinToCyrillic[current];
                    index = Array.IndexOf(AllowedLetters, current);
                }
            }

            if (index == -1 || index == AllowedLetters.Length - 1)
                return AllowedLetters[0]; // Возвращаем первую букву как признак переполнения

            return AllowedLetters[index + 1];
        }

        /// <summary>
        /// Возвращает следующую пару букв
        /// </summary>
        private static (char, char) GetNextLetterPair(char first, char second)
        {
            char newSecond = GetNextLetter(second);

            if (newSecond != AllowedLetters[0])
            {
                // Вторая буква увеличилась без переполнения
                return (first, newSecond);
            }

            // Вторая буква переполнилась - увеличиваем первую
            char newFirst = GetNextLetter(first);

            // Возвращаем новую пару
            return (newFirst, newSecond);
        }

        /// <summary>
        /// Сравнивает два номерных знака
        /// Возвращает: -1 если mark1 < mark2, 0 если равны, 1 если mark1 > mark2
        /// </summary>
        private static int CompareMarks(string mark1, string mark2)
        {
            // Приводим к латинице для корректного сравнения
            string m1 = ConvertToLatin(mark1);
            string m2 = ConvertToLatin(mark2);

            // Сравниваем посимвольно
            for (int i = 0; i < Math.Min(m1.Length, m2.Length); i++)
            {
                if (m1[i] < m2[i]) return -1;
                if (m1[i] > m2[i]) return 1;
            }

            // Если все символы равны, сравниваем по длине
            if (m1.Length < m2.Length) return -1;
            if (m1.Length > m2.Length) return 1;

            return 0;
        }

        #endregion
    }
}