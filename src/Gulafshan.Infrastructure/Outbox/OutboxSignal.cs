namespace Gulafshan.Infrastructure.Outbox;

/// <summary>
/// Outbox processor'ni "uyg'otish" uchun in-process signal. SaveChanges yangi outbox
/// yozuvini commit qilganda processor darhol turtiladi — ish bo'lmaganda esa u uxlab
/// turadi (bo'sh polling yo'q). Signallar coalesce qilinadi (ko'pi bilan 1 ta kutilayotgan).
/// </summary>
public sealed class OutboxSignal
{
    private readonly SemaphoreSlim _semaphore = new(0, 1);

    /// <summary>Processor'ni uyg'otadi. Allaqachon signal kutilayotgan bo'lsa — e'tiborsiz qoldiriladi.</summary>
    public void Notify()
    {
        try
        {
            _semaphore.Release();
        }
        catch (SemaphoreFullException)
        {
            // Signal allaqachon kutilmoqda — qo'shimcha turtish shart emas.
        }
    }

    /// <summary>Signal kelguncha yoki timeout tugaguncha kutadi.</summary>
    public Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken)
        => _semaphore.WaitAsync(timeout, cancellationToken);
}
