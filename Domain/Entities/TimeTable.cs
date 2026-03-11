using System;

namespace Domain.Entities;

public class TimeTable
{
   public int Id { get; set; }
    public int GroupId { get; set; }
    public int DayOfWeek { get; set; }
    public TimeSpan FromTime { get; set; }
    public TimeSpan ToTime { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
