using System;
using System.Collections.Generic;
using PhoneCallCalculator.Core;

namespace PhoneCallCalculator.TestRunner;

/// <summary>
/// Консольный тест-раннер — дублирует логику NUnit-тестов без внешних зависимостей.
/// Используется для демонстрации и CI без доступа к NuGet.
/// </summary>
class Program
{
    static int _passed = 0;
    static int _failed = 0;
    static readonly List<string> _failures = new();

    static void Main()
    {
        Console.WriteLine("=== Тест-раннер: Стоимость телефонного разговора ===\n");

        // ── Функциональные тесты ──────────────────────────────────
        Run("TC_FUNC_1  Будний день, 10 мин, 5 руб → 50",
            () => Assert(CallCostCalculator.Calculate(10, 5, DayOfWeekRu.Понедельник), 50.0));

        Run("TC_FUNC_2  Вторник, 20 мин, 3 руб → 60",
            () => Assert(CallCostCalculator.Calculate(20, 3, DayOfWeekRu.Вторник), 60.0));

        Run("TC_FUNC_3  Среда, 15 мин, 4 руб → 60",
            () => Assert(CallCostCalculator.Calculate(15, 4, DayOfWeekRu.Среда), 60.0));

        Run("TC_FUNC_4  Четверг, 30 мин, 2 руб → 60",
            () => Assert(CallCostCalculator.Calculate(30, 2, DayOfWeekRu.Четверг), 60.0));

        Run("TC_FUNC_5  Пятница, 25 мин, 6 руб → 150",
            () => Assert(CallCostCalculator.Calculate(25, 6, DayOfWeekRu.Пятница), 150.0));

        // ── Выходные дни: скидка 15% ──────────────────────────────
        Run("TC_FUNC_6  Суббота, 10 мин, 10 руб → 85 (скидка 15%)",
            () => Assert(CallCostCalculator.Calculate(10, 10, DayOfWeekRu.Суббота), 85.0));

        Run("TC_FUNC_7  Воскресенье, 20 мин, 5 руб → 85 (скидка 15%)",
            () => Assert(CallCostCalculator.Calculate(20, 5, DayOfWeekRu.Воскресенье), 85.0));

        // ── Длительный разговор: скидка 30% с 31-й мин ───────────
        Run("TC_FUNC_8  Понедельник, 40 мин, 10 руб → 370",
            () => Assert(CallCostCalculator.Calculate(40, 10, DayOfWeekRu.Понедельник), 370.0));

        Run("TC_FUNC_9  Пятница, 60 мин, 2 руб → 102",
            () => Assert(CallCostCalculator.Calculate(60, 2, DayOfWeekRu.Пятница), 102.0));

        // ── Обе скидки вместе ─────────────────────────────────────
        Run("TC_FUNC_10 Суббота, 40 мин, 10 руб → 314.5 (обе скидки)",
            () => Assert(CallCostCalculator.Calculate(40, 10, DayOfWeekRu.Суббота), 314.5));

        Run("TC_FUNC_11 Воскресенье, 60 мин, 2 руб → 86.70 (обе скидки)",
            () => Assert(CallCostCalculator.Calculate(60, 2, DayOfWeekRu.Воскресенье), 86.70));

        // ── Граничные случаи ──────────────────────────────────────
        Run("TC_BOUND_1 Ровно 30 мин — скидки на длительность НЕТ (300 руб)",
            () => Assert(CallCostCalculator.Calculate(30, 10, DayOfWeekRu.Понедельник), 300.0));

        Run("TC_BOUND_2 31 мин — скидка только на 1 доп. минуту → 307",
            () => Assert(CallCostCalculator.Calculate(31, 10, DayOfWeekRu.Понедельник), 307.0));

        Run("TC_BOUND_3 Нулевая длительность → 0",
            () => Assert(CallCostCalculator.Calculate(0, 10, DayOfWeekRu.Понедельник), 0.0));

        Run("TC_BOUND_4 Нулевая длительность, выходной → 0",
            () => Assert(CallCostCalculator.Calculate(0, 10, DayOfWeekRu.Суббота), 0.0));

        Run("TC_BOUND_5 Нулевая цена → 0",
            () => Assert(CallCostCalculator.Calculate(60, 0, DayOfWeekRu.Воскресенье), 0.0));

        // ── Валидация ─────────────────────────────────────────────
        Run("TC_VALID_1 Отрицательная длительность → ArgumentOutOfRangeException",
            () => AssertThrows<ArgumentOutOfRangeException>(
                () => CallCostCalculator.Calculate(-1, 5, DayOfWeekRu.Понедельник)));

        Run("TC_VALID_2 Отрицательная цена → ArgumentOutOfRangeException",
            () => AssertThrows<ArgumentOutOfRangeException>(
                () => CallCostCalculator.Calculate(10, -5, DayOfWeekRu.Понедельник)));

        // ── Метод IsWeekend ───────────────────────────────────────
        Run("TC_UTIL_1  Понедельник — не выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Понедельник), false));

        Run("TC_UTIL_2  Вторник — не выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Вторник), false));

        Run("TC_UTIL_3  Среда — не выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Среда), false));

        Run("TC_UTIL_4  Четверг — не выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Четверг), false));

        Run("TC_UTIL_5  Пятница — не выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Пятница), false));

        Run("TC_UTIL_6  Суббота — выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Суббота), true));

        Run("TC_UTIL_7  Воскресенье — выходной",
            () => Assert(CallCostCalculator.IsWeekend(DayOfWeekRu.Воскресенье), true));

        // ── Дробная длительность ──────────────────────────────────
        Run("TC_FRAC_1  5.5 мин, 10 руб → 55",
            () => Assert(CallCostCalculator.Calculate(5.5, 10, DayOfWeekRu.Среда), 55.0));

        Run("TC_FRAC_2  30.5 мин, 10 руб → 303.5",
            () => Assert(CallCostCalculator.Calculate(30.5, 10, DayOfWeekRu.Среда), 303.5));

        // ── Константы ─────────────────────────────────────────────
        Run("TC_CONST_1 Порог длительности = 30",
            () => Assert(CallCostCalculator.LongCallThresholdMinutes, 30));

        Run("TC_CONST_2 Скидка за выходной = 15%",
            () => Assert(CallCostCalculator.WeekendDiscountRate, 0.15));

        Run("TC_CONST_3 Скидка за длительность = 30%",
            () => Assert(CallCostCalculator.LongCallDiscountRate, 0.30));

        // ── Большая длительность ──────────────────────────────────
        Run("TC_STRESS_1 Пятница, 120 мин, 10 руб → 930",
            () => Assert(CallCostCalculator.Calculate(120, 10, DayOfWeekRu.Пятница), 930.0));

        // ── Итог ──────────────────────────────────────────────────
        Console.WriteLine($"\n{'─',50}");
        Console.WriteLine($"Результат: {_passed} пройдено, {_failed} провалено из {_passed + _failed}");

        if (_failures.Count > 0)
        {
            Console.WriteLine("\nПровалённые тесты:");
            foreach (var f in _failures)
                Console.WriteLine($"  ✗ {f}");
        }

        Console.WriteLine(_failed == 0 ? "\n✅ Все тесты прошли успешно!" : "\n❌ Есть провалённые тесты!");
        Environment.Exit(_failed == 0 ? 0 : 1);
    }

    static void Run(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine($"  ✓ {name}");
            _passed++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ✗ {name}");
            Console.WriteLine($"      Причина: {ex.Message}");
            _failures.Add($"{name}: {ex.Message}");
            _failed++;
        }
    }

    static void Assert<T>(T actual, T expected)
    {
        if (!EqualityComparer<T>.Default.Equals(actual, expected))
            throw new Exception($"Ожидалось: {expected}, получено: {actual}");
    }

    static void AssertThrows<TException>(Action action) where TException : Exception
    {
        try { action(); }
        catch (TException) { return; }
        catch (Exception ex) { throw new Exception($"Ожидалось {typeof(TException).Name}, получено {ex.GetType().Name}"); }
        throw new Exception($"Ожидалось {typeof(TException).Name}, исключение не было выброшено");
    }
}
