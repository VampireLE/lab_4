// Снимок исходной структуры до рефакторинга (фрагмент из Lab.Part1, Assignment4).
// Логика оплаты и логирования была объединена в статические классы без DI.
// В Lab4.Core код разделён на Domain / Services / Abstractions / Infrastructure.

namespace Lab4.Legacy;

public interface IPayable
{
    void Pay(decimal amount);
}

public static class PaymentProcessor
{
    public static void ProcessPayment(IPayable method, decimal amount) => method.Pay(amount);
}

public interface ILogger
{
    void Log(string message);
}

public static class WorkRunner
{
    public static void DoWork(ILogger logger)
    {
        logger.Log("Начало работы.");
        logger.Log("Промежуточный шаг выполнен.");
        logger.Log("Работа завершена.");
    }
}
