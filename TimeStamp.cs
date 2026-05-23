using System;
using System.Collections.Generic;
using System.Text;

namespace P2_project.app
{
    public class TimeStamp
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public double TotalHours
        {
            get
            {
                return Hours + Minutes / 60.0 + Seconds / 3600.0;
            }
        }

        public TimeStamp()
        {
            Hours = 0;
            Minutes = 0;
            Seconds = 0;
        }

        public TimeStamp(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public TimeStamp Add(TimeStamp other)
        {
            int totalSeconds = ToTotalSeconds() + other.ToTotalSeconds();

            int hours = totalSeconds / 3600;
            // our favourite, the modulo operator
            totalSeconds %= 3600;

            int minutes = totalSeconds / 60;
            
            int seconds = totalSeconds % 60;

            return new TimeStamp(hours, minutes, seconds);
        }

        public int ToTotalSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }

        public static TimeStamp Parse(string text)
        {
            string[] parts = text.Split(':');

            int hours = int.Parse(parts[0]);
            int minutes = int.Parse(parts[1]);
            int seconds = int.Parse(parts[2]);

            return new TimeStamp(hours, minutes, seconds);
        }

        public override string ToString()
        {
            return $"{Hours:00}:{Minutes:00}:{Seconds:00}";
        }
    }
}
