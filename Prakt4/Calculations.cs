using System;
using System.Collections.Generic;
using System.Linq;

namespace Prakt4
{
    public class Calculations
    {
        public string[] AvailablePeriods(
            TimeSpan[] startTimes, int[] durations,
            TimeSpan beginWorkingTime, TimeSpan endWorkingTime,
            int consultationTime)
        {
            if (consultationTime <= 0) return new string[0];

            int workStart = (int)beginWorkingTime.TotalMinutes;
            int workEnd = (int)endWorkingTime.TotalMinutes;

            var busy = new List<(int start, int end)>();
            for (int i = 0; i < startTimes.Length; i++)
            {
                int s = (int)startTimes[i].TotalMinutes;
                int e = s + durations[i];
                if (e <= workStart || s >= workEnd) continue;
                s = Math.Max(s, workStart);
                e = Math.Min(e, workEnd);
                busy.Add((s, e));
            }

            busy = busy.OrderBy(b => b.start).ToList();
            var merged = new List<(int start, int end)>();
            foreach (var b in busy)
            {
                if (merged.Count == 0 || b.start > merged.Last().end)
                    merged.Add(b);
                else
                    merged[merged.Count - 1] = (merged.Last().start, Math.Max(merged.Last().end, b.end));
            }

            var free = new List<(int start, int end)>();
            int current = workStart;
            foreach (var m in merged)
            {
                if (current < m.start)
                    free.Add((current, m.start));
                current = m.end;
            }
            if (current < workEnd)
                free.Add((current, workEnd));

            var result = new List<string>();
            foreach (var f in free)
            {
                int length = f.end - f.start;
                int count = length / consultationTime;
                for (int i = 0; i < count; i++)
                {
                    int slotStart = f.start + i * consultationTime;
                    int slotEnd = slotStart + consultationTime;
                    result.Add($"{slotStart / 60:D2}:{slotStart % 60:D2}-{slotEnd / 60:D2}:{slotEnd % 60:D2}");
                }
            }

            return result.ToArray();
        }
    }
}