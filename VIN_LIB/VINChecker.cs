using System;
using System.Collections.Generic;
using System.Linq;

namespace VIN_LIB
{
    public class VINChecker
    {
        // Таблица весов для позиций VIN (нужна для контрольной суммы)
        private static readonly int[] VIN_WEIGHTS = { 8, 7, 6, 5, 4, 3, 2, 10, 0, 9, 8, 7, 6, 5, 4, 3, 2 };

        // Транслитерация букв в цифры для контрольной суммы
        private static readonly Dictionary<char, int> CharToDigitMap = new Dictionary<char, int>
        {
            {'A', 1}, {'B', 2}, {'C', 3}, {'D', 4}, {'E', 5}, {'F', 6},
            {'G', 7}, {'H', 8}, {'J', 1}, {'K', 2}, {'L', 3}, {'M', 4},
            {'N', 5}, {'P', 7}, {'R', 9}, {'S', 2}, {'T', 3}, {'U', 4},
            {'V', 5}, {'W', 6}, {'X', 7}, {'Y', 8}, {'Z', 9}
        };

        // Таблица годов выпуска (символ в VIN -> год)
        private static readonly Dictionary<char, int> YearCodes = new Dictionary<char, int>
        {
            {'A', 1980}, {'B', 1981}, {'C', 1982}, {'D', 1983}, {'E', 1984},
            {'F', 1985}, {'G', 1986}, {'H', 1987}, {'J', 1988}, {'K', 1989},
            {'L', 1990}, {'M', 1991}, {'N', 1992}, {'P', 1993}, {'R', 1994},
            {'S', 1995}, {'T', 1996}, {'V', 1997}, {'W', 1998}, {'X', 1999},
            {'Y', 2000}, {'1', 2001}, {'2', 2002}, {'3', 2003}, {'4', 2004},
            {'5', 2005}, {'6', 2006}, {'7', 2007}, {'8', 2008}, {'9', 2009}
        };

        // Дополнительные коды для циклов (упрощенно)
        private static readonly Dictionary<char, int> ExtendedYearCodes = new Dictionary<char, int>
        {
            {'A', 2010}, {'B', 2011}, {'C', 2012}, {'D', 2013}, {'E', 2014},
            {'F', 2015}, {'G', 2016}, {'H', 2017}, {'J', 2018}, {'K', 2019},
            {'L', 2020}, {'M', 2021}, {'N', 2022}, {'P', 2023}, {'R', 2024},
            {'S', 2025}, {'T', 2026}, {'V', 2027}, {'W', 2028}, {'X', 2029},
            {'Y', 2030}
        };

        /// <summary>
        /// Проверка допустимых символов VIN
        /// </summary>
        private static bool IsValidChar(char c)
        {
            return (c >= '0' && c <= '9') ||
                   (c >= 'A' && c <= 'Z' && c != 'I' && c != 'O' && c != 'Q');
        }

        /// <summary>
        /// Метод проверяет переданный VIN номер и возвращает true или false
        /// в зависимости от правильности VIN номера.
        /// </summary>
        public static bool CheckVIN(string vin)
        {
            if (string.IsNullOrEmpty(vin) || vin.Length != 17)
                return false;

            vin = vin.ToUpper();
            int sum = 0;

            for (int i = 0; i < 17; i++)
            {
                char c = vin[i];
                if (!IsValidChar(c))
                    return false;

                int digitValue;
                if (c >= '0' && c <= '9')
                {
                    digitValue = c - '0';
                }
                else
                {
                    if (!CharToDigitMap.TryGetValue(c, out digitValue))
                        return false;
                }
                sum += digitValue * VIN_WEIGHTS[i];
            }

            int calculatedCheckDigit = sum % 11;
            char actualCheckChar = vin[8];

            if (calculatedCheckDigit == 10)
                return actualCheckChar == 'X';
            else
                return actualCheckChar == (char)(calculatedCheckDigit + '0');
        }

        /// <summary>
        /// Метод возвращает страну, в которой было изготовлено транспортное средство.
        /// </summary>
        public static string GetVINCountry(string vin)
        {
            if (string.IsNullOrEmpty(vin) || vin.Length < 2)
                return "Unknown";

            vin = vin.ToUpper();
            char first = vin[0];
            char second = vin[1];

            // Africa: A-H
            if (first >= 'A' && first <= 'H')
            {
                if (first == 'A' && second >= 'A' && second <= 'H') return "South Africa";
                return "Africa";
            }

            // Asia: J-R
            if (first >= 'J' && first <= 'R')
            {
                if (first == 'J' && second >= 'A' && second <= 'T') return "Japan";
                if (first == 'K' && second >= 'A' && second <= 'E') return "Sri Lanka";
                if (first == 'K' && second >= 'F' && second <= 'K') return "Israel";
                if (first == 'K' && second >= 'L' && second <= 'R') return "South Korea";
                if (first == 'K' && second == 'S') return "Kazakhstan";
                if (first == 'L') return "China";
                if (first == 'M' && second >= 'A' && second <= 'E') return "India";
                if (first == 'M' && second >= 'F' && second <= 'K') return "Indonesia";
                if (first == 'M' && second >= 'L' && second <= 'R') return "Thailand";
                if (first == 'N' && second >= 'F' && second <= 'K') return "Pakistan";
                if (first == 'N' && second >= 'L' && second <= 'R') return "Turkey";
                if (first == 'P' && second >= 'A' && second <= 'E') return "Philippines";
                if (first == 'P' && second >= 'F' && second <= 'K') return "Singapore";
                if (first == 'P' && second >= 'L' && second <= 'R') return "Malaysia";
                if (first == 'R' && second >= 'A' && second <= 'E') return "UAE";
                if (first == 'R' && second >= 'F' && second <= 'K') return "Taiwan";
                if (first == 'R' && second >= 'L' && second <= 'R') return "Vietnam";
                if (first == 'R' && second == 'S') return "Saudi Arabia";
                return "Asia";
            }

            // Europe: S-Z
            if (first >= 'S' && first <= 'Z')
            {
                if (first == 'S' && second >= 'A' && second <= 'M') return "United Kingdom";
                if (first == 'S' && second >= 'N' && second <= 'T') return "Germany";
                if (first == 'S' && second >= 'U' && second <= 'Z') return "Poland";
                if (first == 'S' && second >= '1' && second <= '4') return "Latvia";
                if (first == 'T' && second >= 'A' && second <= 'H') return "Switzerland";
                if (first == 'T' && second >= 'J' && second <= 'P') return "Czech Republic";
                if (first == 'T' && second >= 'R' && second <= 'V') return "Hungary";
                if (first == 'T' && second >= 'W' && second <= '1') return "Portugal";
                if (first == 'U' && second >= 'H' && second <= 'M') return "Denmark";
                if (first == 'U' && second >= 'N' && second <= 'T') return "Ireland";
                if (first == 'U' && second >= 'U' && second <= 'Z') return "Romania";
                if (first == 'U' && second >= '5' && second <= '7') return "Slovakia";
                if (first == 'V' && second >= 'A' && second <= 'E') return "Austria";
                if (first == 'V' && second >= 'F' && second <= 'R') return "France";
                if (first == 'V' && second >= 'S' && second <= 'W') return "Spain";
                if (first == 'V' && second >= 'X' && second <= '2') return "Serbia";
                if (first == 'V' && second >= '3' && second <= '5') return "Croatia";
                if (first == 'V' && second >= '6' && second <= '0') return "Estonia";
                if (first == 'W') return "Germany";
                if (first == 'X' && second >= 'A' && second <= 'E') return "Bulgaria";
                if (first == 'X' && second >= 'F' && second <= 'K') return "Greece";
                if (first == 'X' && second >= 'L' && second <= 'R') return "Netherlands";
                if (first == 'X' && second >= 'S' && second <= 'W') return "USSR/CIS";
                if (first == 'X' && second >= 'X' && second <= '2') return "Luxembourg";
                if (first == 'X' && second >= '3' && second <= '0') return "Russia";
                if (first == 'Y' && second >= 'A' && second <= 'E') return "Belgium";
                if (first == 'Y' && second >= 'F' && second <= 'K') return "Finland";
                if (first == 'Y' && second >= 'L' && second <= 'R') return "Malta";
                if (first == 'Y' && second >= 'S' && second <= 'W') return "Sweden";
                if (first == 'Y' && second >= 'X' && second <= '2') return "Norway";
                if (first == 'Y' && second >= '3' && second <= '5') return "Belarus";
                if (first == 'Y' && second >= '6' && second <= '0') return "Ukraine";
                if (first == 'Z' && second >= 'A' && second <= 'R') return "Italy";
                if (first == 'Z' && second >= 'X' && second <= '2') return "Slovenia";
                if (first == 'Z' && second >= '3' && second <= '5') return "Lithuania";
                if (first == 'Z' && second >= '6' && second <= '0') return "Russia";
                return "Europe";
            }

            // North America: 1-5
            if (first >= '1' && first <= '5')
            {
                if (first == '1') return "USA";
                if (first == '2') return "Canada";
                if (first == '3' && second >= 'A' && second <= 'W') return "Mexico";
                if (first == '3' && second >= 'X' && second <= '7') return "Costa Rica";
                if (first == '3' && second >= '8' && second <= '0') return "Cayman Islands";
                if (first == '4') return "USA";
                if (first == '5') return "USA";
                return "North America";
            }

            // Oceania: 6-7
            if (first >= '6' && first <= '7')
            {
                if (first == '6' && second >= 'A' && second <= 'W') return "Australia";
                if (first == '7' && second >= 'A' && second <= 'E') return "New Zealand";
                return "Oceania";
            }

            // South America: 8-9
            if (first >= '8' && first <= '9')
            {
                if (first == '8' && second >= 'A' && second <= 'E') return "Argentina";
                if (first == '8' && second >= 'F' && second <= 'K') return "Chile";
                if (first == '8' && second >= 'L' && second <= 'R') return "Ecuador";
                if (first == '8' && second >= 'S' && second <= 'W') return "Peru";
                if (first == '8' && second >= 'X' && second <= '2') return "Venezuela";
                if (first == '9' && second >= 'A' && second <= 'E') return "Brazil";
                if (first == '9' && second >= 'F' && second <= 'K') return "Colombia";
                if (first == '9' && second >= 'L' && second <= 'R') return "Paraguay";
                if (first == '9' && second >= 'S' && second <= 'W') return "Uruguay";
                if (first == '9' && second >= 'X' && second <= '2') return "Trinidad and Tobago";
                if (first == '9' && second >= '3' && second <= '9') return "Brazil";
                return "South America";
            }

            return "Unknown";
        }

        /// <summary>
        /// Метод возвращает год, в который было выпущено транспортное средство.
        /// </summary>
        public static int? GetTransportYear(string vin)
        {
            if (string.IsNullOrEmpty(vin) || vin.Length < 10)
                return null;

            vin = vin.ToUpper();
            char yearCode = vin[9]; // 10-й символ

            // Пытаемся определить год с учетом 30-летних циклов
            // Упрощенная логика: если код есть в ExtendedYearCodes, используем его,
            // иначе используем YearCodes
            if (ExtendedYearCodes.TryGetValue(yearCode, out int extendedYear))
            {
                return extendedYear;
            }
            else if (YearCodes.TryGetValue(yearCode, out int year))
            {
                return year;
            }
            else
            {
                return null;
            }
        }
    }
}