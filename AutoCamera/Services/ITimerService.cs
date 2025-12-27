namespace AutoCamera.Services;

public interface ITimerService
{
    bool IsRunning { get; }
    int IntervalSeconds { get; }
    int RemainingSeconds { get; }
    
    event Action? OnTick;
    event Action? OnCaptureTrigger;
    
    void SetInterval(int seconds);
    void Start();
    void Stop();
}
