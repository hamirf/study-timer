using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Threading;
using StudyTimerApp.Models;

namespace StudyTimerApp.Services;

public class TimerService : ITimerService
{
    private readonly DispatcherTimer _timer;
    private readonly List<TimerTask> _queue = new();
    
    private TimerState _state = TimerState.Stopped;
    private TimerTask? _currentTask;
    private TimeSpan _remainingTime;

    public TimerState State => _state;
    public TimerTask? CurrentTask => _currentTask;
    public TimeSpan RemainingTime => _remainingTime;
    public IEnumerable<TimerTask> Queue => _queue.AsReadOnly();

    public event EventHandler<TimeSpan>? Tick;
    public event EventHandler<TimerTask>? TaskCompleted;
    public event EventHandler? QueueCompleted;

    public TimerService()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_state != TimerState.Running) return;

        _remainingTime = _remainingTime.Subtract(TimeSpan.FromSeconds(1));
        Tick?.Invoke(this, _remainingTime);

        if (_remainingTime <= TimeSpan.Zero)
        {
            CompleteCurrentTask();
        }
    }

    private void CompleteCurrentTask()
    {
        var completedTask = _currentTask;
        _timer.Stop();
        _state = TimerState.Stopped;

        if (completedTask != null)
        {
            TaskCompleted?.Invoke(this, completedTask);
        }

        if (_queue.Any())
        {
            StartNextTask();
        }
        else
        {
            _currentTask = null;
            QueueCompleted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void StartNextTask()
    {
        if (!_queue.Any()) return;

        _currentTask = _queue[0];
        _queue.RemoveAt(0);
        _remainingTime = _currentTask.Duration;
        
        _state = TimerState.Running;
        _timer.Start();
    }

    public void AddToQueue(TimerTask task)
    {
        _queue.Add(task);
    }

    public void RemoveFromQueue(TimerTask task)
    {
        _queue.Remove(task);
    }

    public void RemoveAt(int index)
    {
        if (index >= 0 && index < _queue.Count)
        {
            _queue.RemoveAt(index);
        }
    }

    public void MoveTask(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= _queue.Count || newIndex < 0 || newIndex >= _queue.Count)
            return;

        var item = _queue[oldIndex];
        _queue.RemoveAt(oldIndex);
        _queue.Insert(newIndex, item);
    }

    public void ClearQueue()
    {
        _queue.Clear();
    }

    public void Start()
    {
        if (_state == TimerState.Running) return;

        if (_currentTask == null)
        {
            if (_queue.Any())
            {
                StartNextTask();
            }
            return;
        }

        _state = TimerState.Running;
        _timer.Start();
    }

    public void Pause()
    {
        if (_state != TimerState.Running) return;

        _timer.Stop();
        _state = TimerState.Paused;
    }

    public void Stop()
    {
        _timer.Stop();
        _state = TimerState.Stopped;
        _currentTask = null;
        _remainingTime = TimeSpan.Zero;
    }

    public void Reset()
    {
        if (_currentTask != null)
        {
            _remainingTime = _currentTask.Duration;
            Tick?.Invoke(this, _remainingTime);
        }
    }

    public void Skip()
    {
        CompleteCurrentTask();
    }
}
