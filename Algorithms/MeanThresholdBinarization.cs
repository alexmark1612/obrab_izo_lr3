namespace ImageBinarizationLab.Algorithms
{
    /// <summary>
    /// Бинаризация по среднему арифметическому (порог = среднее значение пикселей)
    /// </summary>
    public class MeanThresholdBinarization
    {
        /// <summary>
        /// Применить бинаризацию к изображению
        /// </summary>
        /// <param name="image">Входное монохромное изображение [0..255]</param>
        /// <returns>Бинарное изображение [0 или 255]</returns>
        public byte[,] Apply(byte[,] image)
        {
            int h = image.GetLength(0); // высота
            int w = image.GetLength(1); // ширина
            
            // 1. Вычислить среднее арифметическое всех пикселей (порог t)
            long sum = 0;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    sum += image[y, x];
                }
            }
            
            double t = (double)sum / (w * h);
            
            // 2. Сформировать выходное изображение B
            byte[,] result = new byte[h, w];
            
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // B(x,y) = 0 (черный), если I(x,y) <= t
                    // B(x,y) = 255 (белый), если I(x,y) > t
                    result[y, x] = image[y, x] <= t ? (byte)0 : (byte)255;
                }
            }
            
            return result;
        }
        
        /// <summary>
        /// Название алгоритма
        /// </summary>
        public string Name => "Бинаризация по среднему арифметическому";
        
        /// <summary>
        /// Описание алгоритма
        /// </summary>
        public string Description => "Порог t вычисляется как среднее арифметическое всех пикселей изображения. " +
                                    "B(x,y) = 0, если I(x,y) <= t, иначе B(x,y) = 255.";
    }
}