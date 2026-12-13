using System.Collections.Concurrent;

namespace SystemParallelClass
{
    public class TwoThreadTaskScheduler : TaskScheduler, IDisposable
    {       
        private readonly int _n = 2;
        private Thread[] _threads;
        private BlockingCollection<Task> _tasks = new();

        public override int MaximumConcurrencyLevel => _n;

        public TwoThreadTaskScheduler()
        {
            _threads = new Thread[2];

            for(int i = 0; i < _n; i++)
            {
                _threads[i] = new Thread(() =>
                {
                    foreach(var task in _tasks.GetConsumingEnumerable())
                    {
                        TryExecuteTask(task);
                    }
                });

                _threads[i].IsBackground = true;
                _threads[i].Start();
            }
        }


        protected override IEnumerable<Task>? GetScheduledTasks()
        {
            return _tasks.ToArray();
        }

        protected override void QueueTask(Task task)
        {
            _tasks.Add(task);
        }

        protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
        {
            return false;
        }

        public void Dispose()
        {
            if(_threads != null)
            {
                _tasks.CompleteAdding();

                for(int i = 0; i < _n; i++)
                {
                    _threads[i].Join();
                    _threads[i] = null;
                }

                _threads = null;
                _tasks.Dispose();
                _tasks = null;
            }
        }
    }
}
