using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace ImageBinarizationLab
{
    /// <summary>
    /// Утилиты для работы с изображениями (упрощённая версия)
    /// </summary>
    public static class ImageUtils
    {
        /// <summary>
        /// Загрузить изображение из файла и преобразовать в массив байтов (градации серого)
        /// </summary>
        public static byte[,] LoadImageAsGrayscale(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");
            
            using (Bitmap bitmap = new Bitmap(filePath))
            {
                int width = bitmap.Width;
                int height = bitmap.Height;
                byte[,] grayscale = new byte[height, width];
                
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Color pixel = bitmap.GetPixel(x, y);
                        // Преобразование в градации серого по формуле luminance
                        byte gray = (byte)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);
                        grayscale[y, x] = gray;
                    }
                }
                
                return grayscale;
            }
        }
        
        /// <summary>
        /// Сохранить бинаризованное изображение (чёрно-белое)
        /// </summary>
        public static void SaveBinaryImage(byte[,] binaryImage, string filePath)
        {
            int height = binaryImage.GetLength(0);
            int width = binaryImage.GetLength(1);
            
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        byte value = binaryImage[y, x];
                        Color color = value == 255 ? Color.White : Color.Black;
                        bitmap.SetPixel(x, y, color);
                    }
                }
                
                ImageFormat format = GetImageFormat(filePath);
                bitmap.Save(filePath, format);
            }
        }
        
        /// <summary>
        /// Получить формат изображения по расширению файла
        /// </summary>
        private static ImageFormat GetImageFormat(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".png" => ImageFormat.Png,
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".bmp" => ImageFormat.Bmp,
                _ => ImageFormat.Png // По умолчанию PNG
            };
        }
        
        /// <summary>
        /// Создать тестовое изображение (градиент)
        /// </summary>
        public static byte[,] CreateTestGradient(int width, int height)
        {
            byte[,] image = new byte[height, width];
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Градиент от чёрного к белому
                    double value = (double)x / width * 255;
                    image[y, x] = (byte)Math.Clamp(value, 0, 255);
                }
            }
            
            return image;
        }
        
        /// <summary>
        /// Вывести информацию об изображении
        /// </summary>
        public static void PrintImageInfo(byte[,] image, string title = "Изображение")
        {
            int height = image.GetLength(0);
            int width = image.GetLength(1);
            
            Console.WriteLine($"=== {title} ===");
            Console.WriteLine($"Размер: {width}x{height}");
            
            // Вычислить статистику
            int min = 255, max = 0;
            long sum = 0;
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    byte val = image[y, x];
                    if (val < min) min = val;
                    if (val > max) max = val;
                    sum += val;
                }
            }
            
            double average = (double)sum / (height * width);
            Console.WriteLine($"Диапазон: {min} - {max}");
            Console.WriteLine($"Среднее: {average:F2}");
            Console.WriteLine();
        }
    }
}