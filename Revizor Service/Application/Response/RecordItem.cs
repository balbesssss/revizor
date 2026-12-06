namespace Revizor_Service.Application.Response;

public class RecordItem
{
    public DateTime CreatedAt { get; set; }
    public required string FacilityTitle { get; set; }
    public required string FacilityLocation { get; set; }
    public TimeOnly StartAt { get; set; }
    public TimeOnly EndAt { get; set; }
    public float PassegeWay { get; set; }
    public TimeSpan TotalDuration
    {
        get
        {
            var startTs = StartAt.ToTimeSpan();
            var endTs = EndAt.ToTimeSpan();
            if (endTs < startTs)
                endTs = endTs.Add(TimeSpan.FromHours(24));

            return endTs - startTs;
        }
    }

    public string TotalFormatted =>
        $"{(int)TotalDuration.TotalHours}:{TotalDuration.Minutes:D2}:{TotalDuration.Seconds:D2}";

    public TimeSpan NightHours
    {
        get
        {
            var startTs = StartAt.ToTimeSpan();
            var endTs = EndAt.ToTimeSpan();

            if (endTs < startTs)
                endTs = endTs.Add(TimeSpan.FromHours(24));

            var night1Start = TimeSpan.Zero;
            var night1End = TimeSpan.FromHours(6);
            var night2Start = TimeSpan.FromHours(22);
            var night2End = TimeSpan.FromHours(30);

            var total = TimeSpan.Zero;

            var p1Start = startTs > night1Start ? startTs : night1Start;
            var p1End = endTs < night1End ? endTs : night1End;
            if (p1End > p1Start)
                total += p1End - p1Start;

            var p2Start = startTs > night2Start ? startTs : night2Start;
            var p2End = endTs < night2End ? endTs : night2End;
            if (p2End > p2Start)
                total += p2End - p2Start;

            return total;
        }
    }
}