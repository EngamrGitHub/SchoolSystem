using System.Threading.Tasks;
using SchoolSystem.Core.Entities;
using System.Collections.Generic;

namespace SchoolSystem.Application.Interfaces;

public interface IPdfReportService
{
    byte[] GenerateExamResultsPdf(IEnumerable<Grade> grades);
    byte[] GenerateSeatNumbersPdf(IEnumerable<SeatNumber> seatNumbers);
    byte[] GenerateCertificatePdf(Student student, IEnumerable<Grade> grades, YearlyActivity activity);
    byte[] GenerateCommitteesPdf(IEnumerable<ExamCommittee> committees);
    byte[] GenerateSeatSlipsPdf(IEnumerable<SeatNumber> seatNumbers);
}
