using System;

namespace Domain.Entities;

public class GroupMentor
{
      public int Id { get; set; }
    public int MentorId { get; set; }
    public int GroupId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string GroupName { get; set; } = "";
}
