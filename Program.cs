using System;
using System.IO;
using ImageBinarizationLab.Algorithms;

namespace ImageBinarizationLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // Если переданы аргументы командной строки или нужно автоматически обработать in.jpg -> out.jpg
            if (args.Length > 0 && args[0] == "--auto")
            {
                ProcessAuto();
                return;
            }
            
            Console.WriteLine("=========================================");
            Console.WriteLine("Лабораторная работа: Бинаризация изображений");
            Console.WriteLine("Алгоритм: бинаризация по среднему арифметическому");
            Console.WriteLine("=========================================\n");
            
            var algorithm = new MeanThresholdBinarization();
            Console.WriteLine($"Алгоритм: {algorithm.Name}");
            Console.WriteLine($"Описание: {algorithm.Description}\n");
            
            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Загрузить изображение из файла");
                Console.WriteLine("2. Создать тестовое изображение (градиент)");
                Console.WriteLine("3. Автоматическая обработка (in.jpg -> out.jpg)");
                Console.WriteLine("4. Выход");
                Console.Write("Ваш выбор: ");
                
                string choice = Console.ReadLine();
                
                if (choice == "4")
                {
                    Console.WriteLine("Выход из программы.");
                    break;
                }
                else if (choice == "3")
                {
                    ProcessAuto();
                    continue;
                }
                
                byte[,] inputImage = null;
                string imageInfo = "";
                
                if (choice == "1")
                {
                    // Загрузка изображения из файла
                    Console.Write("Введите путь к изображению: ");
                    string filePath = Console.ReadLine();
                    
                    try
                    {
                        inputImage = ImageUtils.LoadImageAsGrayscale(filePath);
                        imageInfo = $"Загружено из {Path.GetFileName(filePath)}";
                        ImageUtils.PrintImageInfo(inputImage, imageInfo);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                        continue;
                    }
                }
                else if (choice == "2")
                {
                    // Создание тестового изображения
                    Console.Write("Ширина тестового изображения (по умолчанию 256): ");
                    string widthStr = Console.ReadLine();
                    int width = string.IsNullOrEmpty(widthStr) ? 256 : int.Parse(widthStr);
                    
                    Console.Write("Высота тестового изображения (по умолчанию 256): ");
                    string heightStr = Console.ReadLine();
                    int height = string.IsNullOrEmpty(heightStr) ? 256 : int.Parse(heightStr);
                    
                    inputImage = ImageUtils.CreateTestGradient(width, height);
                    imageInfo = $"Тестовый градиент {width}x{height}";
                    ImageUtils.PrintImageInfo(inputImage, imageInfo);
                }
                else
                {
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    continue;
                }
                
                // Применение алгоритма
                Console.WriteLine("\nПрименение алгоритма бинаризации...");
                var startTime = DateTime.Now;
                byte[,] resultImage = algorithm.Apply(inputImage);
                var endTime = DateTime.Now;
                
                Console.WriteLine($"Бинаризация завершена за {(endTime - startTime).TotalMilliseconds:F2} мс");
                
                // Вычисление порога (среднего)
                long sum = 0;
                int h = inputImage.GetLength(0);
                int w = inputImage.GetLength(1);
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        sum += inputImage[y, x];
                double threshold = (double)sum / (w * h);
                Console.WriteLine($"Вычисленный порог t = {threshold:F2}");
                
                ImageUtils.PrintImageInfo(resultImage, "Результат бинаризации");
                
                // Сохранение результата
                Console.Write("\nСохранить результат? (y/n): ");
                string saveChoice = Console.ReadLine();
                
                if (saveChoice?.ToLower() == "y")
                {
                    string defaultName = $"result_mean_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    Console.Write($"Введите имя файла (по умолчанию {defaultName}): ");
                    string fileName = Console.ReadLine();
                    
                    if (string.IsNullOrEmpty(fileName))
                        fileName = defaultName;
                    
                    try
                    {
                        ImageUtils.SaveBinaryImage(resultImage, fileName);
                        Console.WriteLine($"Результат сохранён в файл: {Path.GetFullPath(fileName)}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка сохранения: {ex.Message}");
                    }
                }
                
                // Статистика по бинаризации
                int blackCount = 0, whiteCount = 0;
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        if (resultImage[y, x] == 0) blackCount++;
                        else whiteCount++;
                    }
                }
                
                Console.WriteLine("\nСтатистика результата:");
                Console.WriteLine($"Чёрных пикселей (0): {blackCount} ({100.0 * blackCount / (w * h):F2}%)");
                Console.WriteLine($"Белых пикселей (255): {whiteCount} ({100.0 * whiteCount / (w * h):F2}%)");
            }
        }
        
        static void ProcessAuto()
        {
            Console.WriteLine("\n=== Автоматическая обработка ===");
            Console.WriteLine("Обработка изображения: test_images/in.jpg -> test_images/out.jpg");
            
            string inputPath = "test_images/in.jpg";
            string outputPath = "test_images/out.jpg";
            
            try
            {
                // Загрузка изображения
                if (!File.Exists(inputPath))
                {
                    Console.WriteLine($"Ошибка: файл {inputPath} не найден.");
                    return;
                }
                
                Console.WriteLine($"Загрузка изображения: {inputPath}");
                byte[,] inputImage = ImageUtils.LoadImageAsGrayscale(inputPath);
                ImageUtils.PrintImageInfo(inputImage, "Входное изображение");
                
                // Применение алгоритма бинаризации
                var algorithm = new MeanThresholdBinarization();
                Console.WriteLine($"Применение алгоритма: {algorithm.Name}");
                
                var startTime = DateTime.Now;
                byte[,] resultImage = algorithm.Apply(inputImage);
                var endTime = DateTime.Now;
                
                Console.WriteLine($"Бинаризация завершена за {(endTime - startTime).TotalMilliseconds:F2} мс");
                
                // Вычисление порога
                int h = inputImage.GetLength(0);
                int w = inputImage.GetLength(1);
                long sum = 0;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        sum += inputImage[y, x];
                double threshold = (double)sum / (w * h);
                Console.WriteLine($"Вычисленный порог t = {threshold:F2}");
                
                // Сохранение результата
                Console.WriteLine($"Сохранение результата: {outputPath}");
                ImageUtils.SaveBinaryImage(resultImage, outputPath);
                
                // Статистика
                int blackCount = 0, whiteCount = 0;
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        if (resultImage[y, x] == 0) blackCount++;
                        else whiteCount++;
                    }
                }
                
                Console.WriteLine("\nСтатистика результата:");
                Console.WriteLine($"Чёрных пикселей (0): {blackCount} ({100.0 * blackCount / (w * h):F2}%)");
                Console.WriteLine($"Белых пикселей (255): {whiteCount} ({100.0 * whiteCount / (w * h):F2}%)");
                Console.WriteLine($"\nОбработка завершена успешно!");
                Console.WriteLine($"Результат сохранён в: {Path.GetFullPath(outputPath)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
