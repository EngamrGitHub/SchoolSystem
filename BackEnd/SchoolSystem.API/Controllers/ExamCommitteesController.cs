using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using SchoolSystem.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/examcommittees")]
[ApiController]
public class ExamCommitteesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ExamCommitteesController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var committees = await _context.ExamCommittees
            .Include(c => c.Supervisor)
            .Include(c => c.Supervisor2)
            .Include(c => c.SeatNumbers)
                .ThenInclude(sn => sn.Student)
            .ToListAsync();

        var dtos = committees.Select(c => new ExamCommitteeDto
        {
            Id = c.Id,
            Name = c.Name,
            RoomNumber = c.RoomNumber,
            Capacity = c.Capacity,
            SupervisorName = c.Supervisor?.FullName ?? "N/A",
            SupervisorId = c.SupervisorId,
            Supervisor2Name = c.Supervisor2?.FullName ?? "N/A",
            Supervisor2Id = c.Supervisor2Id,
            StudentCount = c.SeatNumbers.Count,
            MuslimCount = c.SeatNumbers.Count(sn => sn.Student?.Religion == "Muslim"),
            ChristianCount = c.SeatNumbers.Count(sn => sn.Student?.Religion == "Christian"),
            SeatNumberRange = c.SeatNumbers.Any() 
                ? $"{c.SeatNumbers.Min(sn => sn.Number)} - {c.SeatNumbers.Max(sn => sn.Number)}"
                : "N/A"
        });

        return Ok(dtos);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateExamCommitteeDto dto)
    {
        var committee = new ExamCommittee
        {
            Name = dto.Name,
            RoomNumber = dto.RoomNumber,
            Capacity = dto.Capacity,
            SupervisorId = dto.SupervisorId,
            Supervisor2Id = dto.Supervisor2Id
        };
        _context.ExamCommittees.Add(committee);
        await _context.SaveChangesAsync();
        return Ok(committee);
    }

    [HttpPost("{id}/add-students")]
    public async Task<IActionResult> AddStudents(int id, AddStudentsToCommitteeRequest request)
    {
        var committee = await _context.ExamCommittees.FindAsync(id);
        if (committee == null) return NotFound();

        foreach (var item in request.Students)
        {
            var existing = await _context.SeatNumbers.FirstOrDefaultAsync(sn => sn.StudentId == item.StudentId);
            if (existing != null)
            {
                existing.CommitteeId = id;
                existing.Number = item.SeatNumber;
            }
            else
            {
                _context.SeatNumbers.Add(new SeatNumber
                {
                    StudentId = item.StudentId,
                    CommitteeId = id,
                    Number = item.SeatNumber
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
}
