using System;
using System.Text;

class Program
{
    static void Main()
    {
        // Параметры из задания
        int LAST2 = 19;
        int LAST4 = 3119;
        int SUM = 26;
        int SEED = 3119;

        // Вычисленные параметры
        int SHIFT = (LAST2 % 25) + 1; // 20
        int KEYLEN = 4 + (SUM % 3);    // 6
        string keyDigits = LAST4.ToString(); // "3119"
        // Построение ключа: цифра -> буква (0->A, 1->B, ...)
        string keyBase = "";
        foreach (char c in keyDigits)
        {
            int digit = c - '0';
            keyBase += (char)('A' + digit);
        }
        // Повторяем до длины KEYLEN и берем первые KEYLEN символов
        string KEY = "";
        while (KEY.Length < KEYLEN)
            KEY += keyBase;
        KEY = KEY.Substring(0, KEYLEN); // "DBBJDB"

        int LEN = 60 + (LAST2 % 21); // 79
        string PREFIX = "LAB2-" + LAST2 + " "; // "LAB2-19 "

        Console.WriteLine($"SHIFT = {SHIFT}");
        Console.WriteLine($"KEYLEN = {KEYLEN}");
        Console.WriteLine($"KEY = {KEY}");
        Console.WriteLine($"LEN = {LEN}");
        Console.WriteLine($"PREFIX = \"{PREFIX}\"");
        Console.WriteLine();

        // Генерация открытого текста P длиной LEN, начинающегося с PREFIX
        Random rnd = new Random(SEED);
        StringBuilder sb = new StringBuilder();
        sb.Append(PREFIX);
        while (sb.Length < LEN)
        {
            // Генерируем заглавные буквы A-Z
            char nextChar = (char)rnd.Next('A', 'Z' + 1);
            sb.Append(nextChar);
        }
        string P = sb.ToString();
        Console.WriteLine($"Open text P (length {P.Length}):");
        Console.WriteLine(P);
        Console.WriteLine();

        // Шифрование Цезаря
        string C_caesar = CaesarEncrypt(P, SHIFT);
        Console.WriteLine("C_caesar:");
        Console.WriteLine(C_caesar);
        // Проверка расшифрования
        string P_dec_caesar = CaesarDecrypt(C_caesar, SHIFT);
        bool caesarOk = (P == P_dec_caesar);
        Console.WriteLine($"Caesar decryption OK: {caesarOk}");
        Console.WriteLine();

        // Шифрование Виженера
        string C_vig = VigenereEncrypt(P, KEY);
        Console.WriteLine("C_vig:");
        Console.WriteLine(C_vig);
        // Проверка расшифрования
        string P_dec_vig = VigenereDecrypt(C_vig, KEY);
        bool vigOk = (P == P_dec_vig);
        Console.WriteLine($"Vigenere decryption OK: {vigOk}");
        Console.WriteLine();

        // Дополнительно: если хотим увидеть результат проверки
        if (caesarOk && vigOk)
            Console.WriteLine("Все проверки пройдены успешно.");
        else
            Console.WriteLine("Ошибка в расшифровании!");

        Console.WriteLine();
        Console.WriteLine("=== Атака на Цезаря (known-plaintext) ===");
        CaesarAttack(C_caesar, PREFIX);

        Console.WriteLine();
        Console.WriteLine("=== Демонстрация для Виженера: известный префикс раскрывает первые буквы ключа ===");
        VigenerePrefixDemo(C_vig, PREFIX, KEY);
    }

    // Шифр Цезаря: только буквы A-Z, остальные символы без изменений
    static string CaesarEncrypt(string text, int shift)
    {
        shift = shift % 26;
        char[] result = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= 'A' && c <= 'Z')
            {
                result[i] = (char)('A' + (c - 'A' + shift) % 26);
            }
            else if (c >= 'a' && c <= 'z')
            {
                // Приводим к верхнему регистру для единообразия (но в нашем тексте все заглавные)
                result[i] = (char)('A' + (c - 'a' + shift) % 26);
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }

    static string CaesarDecrypt(string text, int shift)
    {
        // Дешифрование - сдвиг в обратную сторону
        return CaesarEncrypt(text, 26 - (shift % 26));
    }

    // Шифр Виженера: ключ из заглавных букв, обрабатываем только A-Z
    static string VigenereEncrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key)) return text;
        key = key.ToUpper();
        int keyLen = key.Length;
        char[] result = new char[text.Length];
        int keyIndex = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= 'A' && c <= 'Z')
            {
                int shift = key[keyIndex % keyLen] - 'A';
                result[i] = (char)('A' + (c - 'A' + shift) % 26);
                keyIndex++;
            }
            else if (c >= 'a' && c <= 'z')
            {
                int shift = key[keyIndex % keyLen] - 'A';
                result[i] = (char)('a' + (c - 'a' + shift) % 26);
                keyIndex++;
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }

    static string VigenereDecrypt(string text, string key)
    {
        if (string.IsNullOrEmpty(key)) return text;
        key = key.ToUpper();
        int keyLen = key.Length;
        char[] result = new char[text.Length];
        int keyIndex = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= 'A' && c <= 'Z')
            {
                int shift = key[keyIndex % keyLen] - 'A';
                result[i] = (char)('A' + (c - 'A' - shift + 26) % 26);
                keyIndex++;
            }
            else if (c >= 'a' && c <= 'z')
            {
                int shift = key[keyIndex % keyLen] - 'A';
                result[i] = (char)('a' + (c - 'a' - shift + 26) % 26);
                keyIndex++;
            }
            else
            {
                result[i] = c;
            }
        }
        return new string(result);
    }

    static void CaesarAttack(string ciphertext, string knownPrefix)
    {
        // Найдем первую букву в префиксе
        // Известно, что префикс начинается с 'L'
        char knownChar = knownPrefix[0]; // 'L'
        char cipherChar = ciphertext[0];
        if (!char.IsLetter(cipherChar))
        {
            Console.WriteLine("Ошибка: первый символ шифротекста не буква");
            return;
        }
        // Приводим к верхнему регистру
        knownChar = char.ToUpper(knownChar);
        cipherChar = char.ToUpper(cipherChar);
        int knownIndex = knownChar - 'A';
        int cipherIndex = cipherChar - 'A';
        int shift = (cipherIndex - knownIndex + 26) % 26;
        Console.WriteLine($"Предполагаемый сдвиг: {shift}");

        // Проверим на всех символах префикса
        bool ok = true;
        for (int i = 0; i < knownPrefix.Length; i++)
        {
            if (char.IsLetter(knownPrefix[i]))
            {
                char k = char.ToUpper(knownPrefix[i]);
                char c = char.ToUpper(ciphertext[i]);
                int kIdx = k - 'A';
                int cIdx = c - 'A';
                if ((cIdx - kIdx + 26) % 26 != shift)
                {
                    ok = false;
                    Console.WriteLine($"Несовпадение на позиции {i}: {k} -> {c}, ожидаемый сдвиг {shift}, получен {(cIdx - kIdx + 26) % 26}");
                    break;
                }
            }
            else
            {
                // Не буква, должна совпадать
                if (ciphertext[i] != knownPrefix[i])
                {
                    ok = false;
                    Console.WriteLine($"Несовпадение не-буквы на позиции {i}: ожидалось '{knownPrefix[i]}', получено '{ciphertext[i]}'");
                    break;
                }
            }
        }
        if (ok)
        {
            Console.WriteLine("Сдвиг подтвержден.");
            // Расшифровываем весь текст
            string decrypted = CaesarDecrypt(ciphertext, shift);
            Console.WriteLine("Расшифрованный текст P:");
            Console.WriteLine(decrypted);
            // Проверяем, что первые символы совпадают с префиксом
            if (decrypted.StartsWith(knownPrefix))
                Console.WriteLine("Префикс совпадает.");
            else
                Console.WriteLine("Ошибка: префикс не совпадает!");
        }
        else
        {
            Console.WriteLine("Ошибка: сдвиг не подтвержден.");
        }
    }

    static void VigenerePrefixDemo(string ciphertext, string knownPrefix, string actualKey)
    {
        // Находим все позиции букв в префиксе
        int M = 0;
        foreach (char c in knownPrefix)
            if (char.IsLetter(c)) M++;
        Console.WriteLine($"Количество букв в префиксе: {M}");

        // Берем первые M букв префикса (именно букв) и соответствующие буквы шифротекста
        int pos = 0;
        StringBuilder recoveredKey = new StringBuilder();
        for (int i = 0; i < knownPrefix.Length && recoveredKey.Length < M; i++)
        {
            if (char.IsLetter(knownPrefix[i]))
            {
                char p = char.ToUpper(knownPrefix[i]);
                char c = char.ToUpper(ciphertext[i]);
                int pIdx = p - 'A';
                int cIdx = c - 'A';
                int shift = (cIdx - pIdx + 26) % 26;
                char keyChar = (char)('A' + shift);
                recoveredKey.Append(keyChar);
                Console.WriteLine($"Позиция {i}: P='{p}', C='{c}', сдвиг={shift} -> буква ключа '{keyChar}'");
            }
        }

        string recovered = recoveredKey.ToString();
        Console.WriteLine($"Восстановленные первые {M} букв ключа: {recovered}");
        Console.WriteLine($"Фактический ключ: {actualKey}");
        if (recovered == actualKey.Substring(0, M))
            Console.WriteLine("Совпадает с началом ключа.");
        else
            Console.WriteLine("Не совпадает! (но должно, если нет ошибок)");
    }
}