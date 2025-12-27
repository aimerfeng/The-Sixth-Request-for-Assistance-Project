namespace AutoCamera.Services;

public class TimerService : ITimerService
{
    private System.Timers.Timer? _timer;
    
    public bool IsRunning { get; private set; }
    public int IntervalSeconds { get; private set; } = 5;
    public int RemainingSeconds { get; private set; }
    
    public const int MinInterval = 1;
    public const int MaxInterval = 60;
    
    public event Action? OnTick;
    public event Action? OnCaptureTrigger;
    
    public void SetInterval(int seconds)
    {
        IntervalSeconds = Math.Clamp(seconds, MinInterval, MaxInterval);
        if (!IsRunning)
        {
            RemainingSeconds = IntervalSeconds;
        }
    }
    
    public void Start()
    {
        if (IsRunning) return;
        
        IsRunning = true;
        RemainingSeconds = IntervalSeconds;
        
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (s, e) =>
        {
            RemainingSeconds--;
            OnTick?.Invoke();
            
            if (RemainingSeconds <= 0)
            {
                OnCaptureTrigger?.Invoke();
                RemainingSeconds = IntervalSeconds;
            }
        };
        _timer.Start();
    }
    
    public void Stop()
    {
        if (!IsRunning) return;
        
        IsRunning = false;
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;
        RemainingSeconds = IntervalSeconds;
    }
}
