using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMentorService
{
   Task<string> CreateMentorAsync(Mentor mentor);
    Task<List<Mentor>> GetMentorsAsync();
    Task<Mentor?> GetMentorByIdAsync(int id);
    Task<string> UpdateMentorAsync(int id, Mentor mentor);
    Task<string> DeleteMentorAsync(int id);
}
