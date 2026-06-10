using System;
using System.Collections.Generic;
using StudyTimerApp.Models;

namespace StudyTimerApp.Services;

public enum TimerState
{
    Stopped,
    Running,
    Paused
}

public interface ITimerService
{
    TimerState State { get; }
    TimerTask? CurrentTask { get; }
    TimeSpan RemainingTime { get; }
    IEnumerable<TimerTask> Queue { get; }

    event EventHandler<TimeSpan>? Tick;
    event EventHandler<TimerTask>? TaskCompleted;
    event EventHandler? QueueCompleted;

    void AddToQueue(TimerTask task);
    void RemoveFromQueue(TimerTask task);
    void RemoveAt(int index);
    void MoveTask(int oldIndex, int newIndex);
    void ClearQueue();
    
    void Start();
    void Pause();
    void Stop();
    void Reset();
    void Skip();
}
