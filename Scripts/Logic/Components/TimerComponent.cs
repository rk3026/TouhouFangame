using System.Timers;

namespace BulletHellGame.Logic.Components
{
    public class TimerComponent : IComponent
    {
        private System.Timers.Timer _timer;
        public bool TimeElapsed = false;

        public TimerComponent(int duration)
        {
            _timer = new System.Timers.Timer(duration);
            _timer.Elapsed += OnTimerElapsed;
            _timer.Start();
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            TimeElapsed = true;
        }
    }
}
