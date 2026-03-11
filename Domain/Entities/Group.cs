using System;

namespace Domain.Entities;

public class Group
{
  public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public int StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
