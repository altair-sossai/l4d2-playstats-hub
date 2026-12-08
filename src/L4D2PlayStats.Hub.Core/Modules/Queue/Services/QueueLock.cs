namespace L4D2PlayStats.Hub.Core.Modules.Queue.Services;

public class QueueLock
{
    public SemaphoreSlim Semaphore { get; } = new(1, 1);
}
