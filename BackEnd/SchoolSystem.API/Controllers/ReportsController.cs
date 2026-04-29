namespace SchoolSystem.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using SchoolSystem.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IGenericService<Grade> _gradeService;
    private readonly IGenericService<SeatNumber> _seatService;
    private readonly IGenericService<Student> _studentService;
    private readonly IGenericService<YearlyActivity> _activityService;
    private readonly IPdfReportService _pdfService;
    private readonly ApplicationDbContext _context;

    public ReportsController(
        IGenericService<Grade> gradeService, 
        IGenericService<SeatNumber> seatService, 
        IGenericService<Student> studentService,
        IGenericService<YearlyActivity> activityService,
        IPdfReportService pdfService,
        ApplicationDbContext context)
    {
        _gradeService = gradeService;
        _seatService = seatService;
        _studentService = studentService;
        _activityService = activityService;
        _pdfService = pdfService;
        _context = context;
    }

    [HttpGet("student-certificate/{studentId}")]
    public async Task<IActionResult> GetStudentCertificate(int studentId)
    {
        var student = await _studentService.GetByIdAsync(studentId);
        if (student == null) return NotFound();

        var grades = await _gradeService.GetAllAsync(g => g.Subject);
        var studentGrades = grades.Where(g => g.StudentId == studentId).ToList();

        var activities = await _activityService.GetAllAsync();
        var studentActivity = activities.FirstOrDefault(a => a.StudentId == studentId);

        var pdf = _pdfService.GenerateCertificatePdf(student, studentGrades, studentActivity);
        return File(pdf, "application/pdf", $"Certificate_{student.Name}.pdf");
    }

    [AllowAnonymous]
    [HttpGet("exam-results/pdf")]
    public async Task<IActionResult> GetExamResultsPdf()
    {
        var results = await _gradeService.GetAllAsync(e => e.Student, e => e.Subject);
        var pdf = _pdfService.GenerateExamResultsPdf(results);
        return File(pdf, "application/pdf", "ExamResultsStatistics.pdf");
    }

    [AllowAnonymous]
    [HttpGet("seat-numbers/pdf")]
    public async Task<IActionResult> GetSeatNumbersPdf()
    {
        var numbers = await _seatService.GetAllAsync(s => s.Student, s => s.Committee);
        var pdf = _pdfService.GenerateSeatNumbersPdf(numbers);
        return File(pdf, "application/pdf", "SeatNumbersList.pdf");
    }

    [AllowAnonymous]
    [HttpGet("seat-slips/pdf")]
    public async Task<IActionResult> GetSeatSlipsPdf()
    {
        var numbers = await _seatService.GetAllAsync(s => s.Student, s => s.Committee);
        var pdf = _pdfService.GenerateSeatSlipsPdf(numbers);
        return File(pdf, "application/pdf", "SeatSlipsCards.pdf");
    }

    [AllowAnonymous]
    [HttpGet("committees/pdf")]
    public async Task<IActionResult> GetCommitteesPdf()
    {
        var committees = await _context.ExamCommittees
            .Include(c => c.Supervisor)
            .Include(c => c.SeatNumbers)
                .ThenInclude(sn => sn.Student)
            .ToListAsync();
        var pdf = _pdfService.GenerateCommitteesPdf(committees);
        return File(pdf, "application/pdf", "Committees.pdf");
    }

    [AllowAnonymous]
    [HttpGet("committees/{id}/pdf")]
    public async Task<IActionResult> GetCommitteePdf(int id)
    {
        var committee = await _context.ExamCommittees
            .Include(c => c.Supervisor)
            .Include(c => c.SeatNumbers)
                .ThenInclude(sn => sn.Student)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (committee == null) return NotFound();

        var pdf = _pdfService.GenerateCommitteesPdf(new List<ExamCommittee> { committee });
        return File(pdf, "application/pdf", $"Committee_{committee.Name}.pdf");
    }
}
