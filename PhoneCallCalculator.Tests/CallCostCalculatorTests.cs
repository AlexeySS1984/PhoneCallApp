using NUnit.Framework;
using PhoneCallCalculator.Core;

namespace PhoneCallCalculator.Tests;

/// <summary>
/// Автоматизированные тесты для класса CallCostCalculator.
/// Покрывают: базовый расчёт, скидки, граничные случаи, валидацию входных данных.
/// </summary>
[TestFixture]
public class CallCostCalculatorTests
{
    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_1: Будний день, длительность ≤ 30 мин — без скидок
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_WeekdayShortCall_NoDiscounts()
    {
        // Понедельник, 10 мин, 5 руб/мин → 10 * 5 = 50
        double result = CallCostCalculator.Calculate(10, 5, DayOfWeekRu.Понедельник);
        Assert.That(result, Is.EqualTo(50.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Tuesday_ShortCall_NoDiscounts()
    {
        double result = CallCostCalculator.Calculate(20, 3, DayOfWeekRu.Вторник);
        Assert.That(result, Is.EqualTo(60.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Wednesday_ShortCall_NoDiscounts()
    {
        double result = CallCostCalculator.Calculate(15, 4, DayOfWeekRu.Среда);
        Assert.That(result, Is.EqualTo(60.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Thursday_ShortCall_NoDiscounts()
    {
        double result = CallCostCalculator.Calculate(30, 2, DayOfWeekRu.Четверг);
        Assert.That(result, Is.EqualTo(60.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Friday_ShortCall_NoDiscounts()
    {
        double result = CallCostCalculator.Calculate(25, 6, DayOfWeekRu.Пятница);
        Assert.That(result, Is.EqualTo(150.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_2 / TC_FUNC_3: Выходные дни, ≤ 30 мин → скидка 15%
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_Saturday_ShortCall_WeekendDiscount()
    {
        // Суббота, 10 мин, 10 руб/мин → 100 * 0.85 = 85
        double result = CallCostCalculator.Calculate(10, 10, DayOfWeekRu.Суббота);
        Assert.That(result, Is.EqualTo(85.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Sunday_ShortCall_WeekendDiscount()
    {
        // Воскресенье, 20 мин, 5 руб/мин → 100 * 0.85 = 85
        double result = CallCostCalculator.Calculate(20, 5, DayOfWeekRu.Воскресенье);
        Assert.That(result, Is.EqualTo(85.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_4: Будний день, > 30 мин → 30% скидка на доп. минуты
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_Weekday_LongCall_LongCallDiscount()
    {
        // Понедельник, 40 мин, 10 руб/мин
        // 30 * 10 + 10 * 10 * 0.70 = 300 + 70 = 370
        double result = CallCostCalculator.Calculate(40, 10, DayOfWeekRu.Понедельник);
        Assert.That(result, Is.EqualTo(370.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Friday_LongCall_LongCallDiscount()
    {
        // Пятница, 60 мин, 2 руб/мин
        // 30 * 2 + 30 * 2 * 0.70 = 60 + 42 = 102
        double result = CallCostCalculator.Calculate(60, 2, DayOfWeekRu.Пятница);
        Assert.That(result, Is.EqualTo(102.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_5: Выходной день + > 30 мин → обе скидки
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_Saturday_LongCall_BothDiscounts()
    {
        // Суббота, 40 мин, 10 руб/мин
        // Сначала скидка на длительность: 30*10 + 10*10*0.70 = 370
        // Затем скидка выходного дня: 370 * 0.85 = 314.5
        double result = CallCostCalculator.Calculate(40, 10, DayOfWeekRu.Суббота);
        Assert.That(result, Is.EqualTo(314.5));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_Sunday_LongCall_BothDiscounts()
    {
        // Воскресенье, 60 мин, 2 руб/мин
        // 30*2 + 30*2*0.70 = 102 → 102 * 0.85 = 86.7
        double result = CallCostCalculator.Calculate(60, 2, DayOfWeekRu.Воскресенье);
        Assert.That(result, Is.EqualTo(86.70));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_BOUND_1: Граница ровно 30 минут — скидка НЕ применяется
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Boundary")]
    public void Calculate_Exactly30Minutes_NoLongCallDiscount()
    {
        // 30 мин — граница: скидка за длительность НЕ применяется
        double result = CallCostCalculator.Calculate(30, 10, DayOfWeekRu.Понедельник);
        Assert.That(result, Is.EqualTo(300.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_BOUND_2: 31 минута — скидка начинается с 31-й
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Boundary")]
    public void Calculate_31Minutes_LongCallDiscountOnOnlyOneMinute()
    {
        // 30*10 + 1*10*0.70 = 300 + 7 = 307
        double result = CallCostCalculator.Calculate(31, 10, DayOfWeekRu.Понедельник);
        Assert.That(result, Is.EqualTo(307.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_BOUND_3: Нулевая длительность
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Boundary")]
    public void Calculate_ZeroDuration_ReturnsZero()
    {
        double result = CallCostCalculator.Calculate(0, 10, DayOfWeekRu.Понедельник);
        Assert.That(result, Is.EqualTo(0.0));
    }

    [Test]
    [Category("Boundary")]
    public void Calculate_ZeroDuration_Weekend_ReturnsZero()
    {
        double result = CallCostCalculator.Calculate(0, 10, DayOfWeekRu.Суббота);
        Assert.That(result, Is.EqualTo(0.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_BOUND_4: Нулевая цена
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Boundary")]
    public void Calculate_ZeroPrice_ReturnsZero()
    {
        double result = CallCostCalculator.Calculate(60, 0, DayOfWeekRu.Воскресенье);
        Assert.That(result, Is.EqualTo(0.0));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_VALID_1: Отрицательная длительность → исключение
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Validation")]
    public void Calculate_NegativeDuration_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CallCostCalculator.Calculate(-1, 5, DayOfWeekRu.Понедельник));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_VALID_2: Отрицательная цена → исключение
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Validation")]
    public void Calculate_NegativePrice_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CallCostCalculator.Calculate(10, -5, DayOfWeekRu.Понедельник));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_UTIL_1: Метод IsWeekend — будние дни
    // ─────────────────────────────────────────────────────────────

    [TestCase(DayOfWeekRu.Понедельник)]
    [TestCase(DayOfWeekRu.Вторник)]
    [TestCase(DayOfWeekRu.Среда)]
    [TestCase(DayOfWeekRu.Четверг)]
    [TestCase(DayOfWeekRu.Пятница)]
    [Category("Utility")]
    public void IsWeekend_Weekday_ReturnsFalse(DayOfWeekRu day)
    {
        Assert.That(CallCostCalculator.IsWeekend(day), Is.False);
    }

    // ─────────────────────────────────────────────────────────────
    // TC_UTIL_2: Метод IsWeekend — выходные дни
    // ─────────────────────────────────────────────────────────────

    [TestCase(DayOfWeekRu.Суббота)]
    [TestCase(DayOfWeekRu.Воскресенье)]
    [Category("Utility")]
    public void IsWeekend_Weekend_ReturnsTrue(DayOfWeekRu day)
    {
        Assert.That(CallCostCalculator.IsWeekend(day), Is.True);
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_6: Дробная длительность (неполные минуты)
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_FractionalDuration_CorrectResult()
    {
        // 5.5 мин * 10 руб = 55 руб
        double result = CallCostCalculator.Calculate(5.5, 10, DayOfWeekRu.Среда);
        Assert.That(result, Is.EqualTo(55.0));
    }

    [Test]
    [Category("Functional")]
    public void Calculate_FractionalDurationBeyond30_CorrectResult()
    {
        // 30.5 мин, 10 руб/мин
        // 30*10 + 0.5*10*0.70 = 300 + 3.5 = 303.5
        double result = CallCostCalculator.Calculate(30.5, 10, DayOfWeekRu.Среда);
        Assert.That(result, Is.EqualTo(303.5));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_7: Константы порогов и скидок
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Constants")]
    public void LongCallThreshold_Is30()
    {
        Assert.That(CallCostCalculator.LongCallThresholdMinutes, Is.EqualTo(30));
    }

    [Test]
    [Category("Constants")]
    public void WeekendDiscount_Is15Percent()
    {
        Assert.That(CallCostCalculator.WeekendDiscountRate, Is.EqualTo(0.15));
    }

    [Test]
    [Category("Constants")]
    public void LongCallDiscount_Is30Percent()
    {
        Assert.That(CallCostCalculator.LongCallDiscountRate, Is.EqualTo(0.30));
    }

    // ─────────────────────────────────────────────────────────────
    // TC_FUNC_8: Большая длительность (стресс-тест)
    // ─────────────────────────────────────────────────────────────

    [Test]
    [Category("Functional")]
    public void Calculate_VeryLongCall_CorrectResult()
    {
        // 120 мин, 10 руб/мин, пятница
        // 30*10 + 90*10*0.70 = 300 + 630 = 930
        double result = CallCostCalculator.Calculate(120, 10, DayOfWeekRu.Пятница);
        Assert.That(result, Is.EqualTo(930.0));
    }
}
