
namespace PairD
{
    /// <summary>
    /// Класс Pair — представляет пару целых чисел и операции над ними.
    /// </summary>
    public class Pair
    {
        /// <summary>
        /// Первое число пары
        /// </summary>
        public int First { get; set; }

        /// <summary>
        /// Второе число пары
        /// </summary>
        public int Second { get; set; }

        /// <summary>
        /// Конструктор по умолчанию — инициализирует пару нулями
        /// </summary>
        public Pair()
        {
            First = 0;
            Second = 0;
        }

        /// <summary>
        /// Конструктор с параметрами — инициализирует пару заданными значениями
        /// </summary>
        public Pair(int first, int second)
        {
            First = first;
            Second = second;
        }

        /// <summary>
        /// Установка параметров по двум целым числам
        /// </summary>
        public void SetParams(int first, int second)
        {
            First = first;
            Second = second;
        }

        /// <summary>
        /// Установка параметров по другой паре
        /// </summary>
        public void SetParams(Pair other)
        {
            First = other.First;
            Second = other.Second;
        }

        /// <summary>
        /// Сравнение: возвращает true, если текущая пара больше другой
        /// </summary>
        public bool IsGreaterThan(Pair other)
        {
            return (First > other.First) || (First == other.First && Second > other.Second);
        }

        /// <summary>
        /// Строковое представление пары
        /// </summary>
        public override string ToString()
        {
            return $"({First}, {Second})";
        }
    }

}
