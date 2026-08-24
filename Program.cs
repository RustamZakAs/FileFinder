using System;
using System.IO;
using System.Text;

//For create single exe file
//dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true

// 1. Обязательно вставьте эти 2 строки в начале Main(), 
// чтобы C# умел работать с кодировкой Windows-1251 (CP1251)
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Console.OutputEncoding = Encoding.UTF8;

// Выбираем кодировку файла. 
// Если ваши файлы созданы в старых программах Windows — используйте Encoding.GetEncoding(1251).
// Если файлы современнее — Encoding.UTF8.
Encoding fileEncoding = Encoding.GetEncoding(1251);

// 1. Укажите ваши пути и искомый текст
string sourceFolder = @"C:\Path\To\SourceFolder";  // Где искать
string targetFolder = @"C:\Path\To\TargetFolder";  // Куда перемещать
string searchText = "ВашИскомыйТекст";             // Что искать

// Опции поиска
bool ignoreCase = true; // Игнорировать регистр (true/false)

Console.WriteLine("Программа для поиска и перемещения .txt файлов по содержимому.");

do
{
    Console.WriteLine("Введите путь к исходной папке:");
    sourceFolder = Console.ReadLine(); // Ждем нажатия Enter перед началом
} while (sourceFolder == null || sourceFolder.Length <= 3);
do
{
    Console.WriteLine("Введите путь к целевой папке:");
    targetFolder = Console.ReadLine();
} while (targetFolder == null || targetFolder.Length <= 3);
do
{
    Console.WriteLine("Введите текст для поиска, через запятую ',':");
    searchText = Console.ReadLine();
} while (searchText == null || searchText.Length <= 0);

try
{
    // Проверяем наличие целевой папки, если нет — создаем
    if (!Directory.Exists(targetFolder))
    {
        Console.WriteLine($"Целевая папка не существует. Создаем: {targetFolder}");
        Directory.CreateDirectory(targetFolder);
    }

    // Получаем все .txt файлы в папке
    string[] txtFiles = Directory.GetFiles(sourceFolder, "*.*", SearchOption.TopDirectoryOnly);

    Console.WriteLine($"Найдено всего .txt файлов: {txtFiles.Length}. Начинаем поиск...\n");

    StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    var searchTexts = searchText.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => s.Trim())
                                 .ToArray();

    int totalFiles = txtFiles.Length;
    int processedCount = 0;
    int movedCount = 0;

    // Скрываем мигающий курсор для красоты
    Console.CursorVisible = false;

    foreach (string filePath in txtFiles)
    {
        processedCount++;

        // Расчет процента
        int percent = (int)((double)processedCount / totalFiles * 100);

        // \r возвращает курсор в начало строки
        Console.Write($"\r[Прогресс]: [{percent,3}%] ({processedCount}/{totalFiles}) | Перемещено: {movedCount}");

        try
        {
            if (FileContainsText(filePath, searchTexts, comparison))
            {
                string fileName = Path.GetFileName(filePath);
                string destinationPath = Path.Combine(targetFolder, fileName);

                File.Move(filePath, destinationPath, overwrite: true);
                movedCount++;

                // Очищаем текущую строку статуса и выводим сообщение о перемещении
                Console.Write("\r" + new string(' ', Console.WindowWidth - 1) + "\r");
                Console.WriteLine($"[Перемещен]: {fileName}");
            }
        }
        catch (Exception)
        {
            // Очищаем текущую строку статуса и выводим ошибку
            Console.Write("\r" + new string(' ', Console.WindowWidth - 1) + "\r");
            Console.WriteLine($"[Ошибка чтения]: {filePath}");
        }
    }

    // Возвращаем курсор обратно по завершении
    Console.CursorVisible = true;
    Console.WriteLine($"\n\nГотово! Обработано файлов: {processedCount}, Перемещено: {movedCount}");
    Console.ReadKey();
}
catch (Exception ex)
{
    Console.WriteLine($"Произошла ошибка: {ex.Message}");
}

// Эффективная функция проверки наличия текста в файле
//static bool FileContainsText(string filePath, string textToFind, StringComparison comparison)
//{
//    // ReadLines читает файл лениво (построчно), не загружая 3000 файлов целиком в RAM
//    foreach (string line in File.ReadLines(filePath))
//    {
//        if (line.Contains(textToFind, comparison))
//        {
//            return true; // Нашли совпадение — дальше файл не читаем
//        }
//    }
//    return false;
//}

static bool FileContainsText(string filePath, string[] wordsToFind, StringComparison comparison)
{
    // Создаем копию слов для отслеживания найденных
    var remainingWords = new HashSet<string>(wordsToFind);

    foreach (string line in File.ReadLines(filePath))
    {
        // Проверяем оставшиеся ненайденные слова
        remainingWords.RemoveWhere(word => line.Contains(word, comparison));

        // Если все слова найдены — досрочно выходим
        if (remainingWords.Count == 0)
        {
            return true;
        }
    }

    return false; // Завершили чтение файла, но нашли не все слова
}