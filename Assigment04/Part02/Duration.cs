using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment04.Part02
{
    internal class Duration
    {
        #region Properties
        public int Hours { get; private set; }
        public int Minutes { get; private set; }
        public int Seconds { get; private set; }

        #endregion

        #region Constructors

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = Math.Max(0, hours);
            Minutes = Math.Max(0, minutes);
            Seconds = Math.Max(0, seconds);
            NormalizeTime();
        }

        public Duration(int totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;
            Hours = totalSeconds / 3600;
            totalSeconds %= 3600;
            Minutes = totalSeconds / 60;
            Seconds = totalSeconds % 60;
        }
        #endregion

        #region Methods
        private void NormalizeTime()
        {
            if (Seconds >= 60)
            {
                Minutes += Seconds / 60;
                Seconds %= 60;
            }
            if (Minutes >= 60)
            {
                Hours += Minutes / 60;
                Minutes %= 60;
            }
            if (Hours < 0 || Minutes < 0 || Seconds < 0)
            {
                Hours = Minutes = Seconds = 0;
            }
        }

        private int ToTotalSeconds() => Hours * 3600 + Minutes * 60 + Seconds;

        private static Duration FromTotalSecondsClamped(int totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;
            return new Duration(totalSeconds);
        }

        public override string ToString()
        {
            if (Hours > 0)
                return $"Hours: {Hours}, Minutes :{Minutes}, Seconds :{Seconds}";
            if (Minutes > 0)
                return $"Minutes :{Minutes}, Seconds :{Seconds}";
            return $"Seconds :{Seconds}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Duration d) return false;
            return ToTotalSeconds() == d.ToTotalSeconds();
        }

        public override int GetHashCode() => ToTotalSeconds().GetHashCode();

        public static Duration operator +(Duration d1, Duration d2)
            => new Duration(d1.ToTotalSeconds() + d2.ToTotalSeconds());

        public static Duration operator +(Duration d1, int seconds)
            => FromTotalSecondsClamped(d1.ToTotalSeconds() + seconds);

        public static Duration operator +(int seconds, Duration d1)
            => FromTotalSecondsClamped(d1.ToTotalSeconds() + seconds);

        public static Duration operator -(Duration d1, Duration d2)
            => FromTotalSecondsClamped(d1.ToTotalSeconds() - d2.ToTotalSeconds());

        public static Duration operator ++(Duration d)
            => FromTotalSecondsClamped(d.ToTotalSeconds() + 60); // +1 minute

        public static Duration operator --(Duration d)
            => FromTotalSecondsClamped(d.ToTotalSeconds() - 60); // -1 minute

        public static bool operator >(Duration d1, Duration d2)
            => d1.ToTotalSeconds() > d2.ToTotalSeconds();

        public static bool operator <(Duration d1, Duration d2)
            => d1.ToTotalSeconds() < d2.ToTotalSeconds();

        public static bool operator >=(Duration d1, Duration d2)
            => d1.ToTotalSeconds() >= d2.ToTotalSeconds();

        public static bool operator <=(Duration d1, Duration d2)
            => d1.ToTotalSeconds() <= d2.ToTotalSeconds();

        public static bool operator true(Duration d) => d.ToTotalSeconds() > 0;
        public static bool operator false(Duration d) => d.ToTotalSeconds() <= 0;

        public static explicit operator DateTime(Duration d)
            => DateTime.Today.AddHours(d.Hours).AddMinutes(d.Minutes).AddSeconds(d.Seconds);
        #endregion
    }
}
