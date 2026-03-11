using System;

namespace Domain.Entities;

public class Mentor
{
public int Id { get; set; }
    public string FirstName { get; set; }=string.Empty;
    public string LastName { get; set; }=string.Empty;
    public string Specialization { get; set; }=string.Empty;
    public string Phone { get; set; }=string.Empty;
    public string Email { get; set; }=string.Empty;
    public DateTime CreatedDate { get; set; }
}
