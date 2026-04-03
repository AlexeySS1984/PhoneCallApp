namespace PhoneCallCalculator.Core;

/// <summary>
/// Перечисление дней недели для расчёта скидки.
/// </summary>
public enum DayOfWeekRu
{
    Понедельник = 0,
    Вторник = 1,
    Среда = 2,
    Четверг = 3,
    Пятница = 4,
    Суббота = 5,
    Воскресенье = 6
}

/// <summary>
/// Класс для расчёта стоимости междугородного телефонного разговора
/// с учётом скидок:
///   - 15% скидка, если разговор в выходной день (суббота/воскресенье)
///   - 30% скидка на 31-ю и последующие минуты, если разговор длится более 30 мин
/// </summary>
public static class CallCostCalculator
{
    /// <summary>
    /// Граничное количество минут, после которых применяется скидка за длительность.
    /// </summary>
    public const int LongCallThresholdMinutes = 30;

    /// <summary>
    /// Скидка за разговор в выходной день (15%).
    /// </summary>
    public const double WeekendDiscountRate = 0.15;

    /// <summary>
    /// Скидка на минуты сверх порога (30%).
    /// </summary>
    public const double LongCallDiscountRate = 0.30;

    /// <summary>
    /// Определяет, является ли указанный день выходным.
    /// </summary>
    /// <param name="day">День недели.</param>
    /// <returns>True, если суббота или воскресенье.</returns>
    public static bool IsWeekend(DayOfWeekRu day)
        => day == DayOfWeekRu.Суббота || day == DayOfWeekRu.Воскресенье;

    /// <summary>
    /// Рассчитывает стоимость телефонного разговора.
    /// </summary>
    /// <param name="durationMinutes">Длительность разговора в минутах (>= 0).</param>
    /// <param name="pricePerMinute">Цена за одну минуту (>= 0).</param>
    /// <param name="day">День недели, в который состоялся разговор.</param>
    /// <returns>Итоговая стоимость с учётом скидок.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///   Выбрасывается, если длительность или цена отрицательны.
    /// </exception>
    public static double Calculate(double durationMinutes, double pricePerMinute, DayOfWeekRu day)
    {
        if (durationMinutes < 0)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes),
                "Длительность не может быть отрицательной.");

        if (pricePerMinute < 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerMinute),
                "Цена за минуту не может быть отрицательной.");

        double cost;

        if (durationMinutes <= LongCallThresholdMinutes)
        {
            // Все минуты оплачиваются по полному тарифу
            cost = durationMinutes * pricePerMinute;
        }
        else
        {
            // Первые 30 минут — полная цена,
            // начиная с 31-й минуты — скидка 30%
            double fullPriceMinutes = LongCallThresholdMinutes * pricePerMinute;
            double discountedMinutes = (durationMinutes - LongCallThresholdMinutes)
                                       * pricePerMinute
                                       * (1 - LongCallDiscountRate);
            cost = fullPriceMinutes + discountedMinutes;
        }

        // Если разговор в выходной — дополнительная скидка 15% на итоговую сумму
        if (IsWeekend(day))
            cost *= (1 - WeekendDiscountRate);

        return Math.Round(cost, 2);
    }
}
