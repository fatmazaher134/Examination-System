namespace ExaminationSystem.Helpers
{
    public class MyBackgroundService : IHostedService, IDisposable
    {
        private Timer _timer;
        private List<Func<Task>> _recuringJob = new();
        private List<(Func<Task> Job, TimeSpan Delay)> _delayJobs = new();

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(async _ =>
            {
                foreach (var job in _recuringJob)
                {
                    await job();
                }
            }, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));

                _ = Task.Run(async () =>
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var now = DateTime.UtcNow;
                        var dueJobs = _delayJobs.ToList();
                        _delayJobs.Clear();
                        foreach (var (Job, Delay) in dueJobs)
                        {
                            await Task.Delay(Delay, cancellationToken);
                            await Job.Invoke();
                        }
                        await Task.Delay(1000, cancellationToken);
                    }
                });
            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void EnqueueFireAndForgetJob(Func<Task> job)
        {
            _ = Task.Run(job);
        }

        public void SceduledDelayedJob(Func<Task> job, TimeSpan delay)
        {
            _delayJobs.Add((job, delay));
        }

        public void RecuringJob(Func<Task> job)
        {
            _recuringJob.Add(job);
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
