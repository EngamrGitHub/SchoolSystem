using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using System.Collections.Generic;
using System.Linq;

namespace SchoolSystem.Application.Services;

public class PdfReportService : IPdfReportService
{
    public PdfReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateExamResultsPdf(IEnumerable<Grade> grades)
    {
        var groupedByStage = grades.GroupBy(g => g.Student?.Enrollments?.FirstOrDefault()?.Section?.Class?.Stage?.StageName ?? "Other");

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                
                page.Header().AlignCenter().PaddingBottom(20).Column(col => {
                    col.Item().Background(Colors.Grey.Lighten3).Padding(10).AlignCenter().Text("إحصائي بنتائج الامتحانات").FontSize(22).SemiBold();
                    col.Item().AlignCenter().Text("الفصل الدراسي الثاني 2024/2025").FontSize(14);
                });

                page.Content().Column(col =>
                {
                    foreach (var group in groupedByStage)
                    {
                        col.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(h =>
                            {
                                h.Cell().ColumnSpan(5).Background(Colors.Yellow.Medium).AlignCenter().Text(group.Key).SemiBold();
                                h.Cell().Background(Colors.Grey.Lighten4).AlignCenter().Text("المادة");
                                h.Cell().Background(Colors.Grey.Lighten4).AlignCenter().Text("معدم");
                                h.Cell().Background(Colors.Grey.Lighten4).AlignCenter().Text("غائب");
                                h.Cell().Background(Colors.Grey.Lighten4).AlignCenter().Text("فأكثر 50%");
                                h.Cell().Background(Colors.Grey.Lighten4).AlignCenter().Text("فأقل 50%");
                            });

                            var subjects = group.GroupBy(g => g.Subject?.SubjectName ?? "N/A");
                            foreach (var subject in subjects)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Text(subject.Key);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text(subject.Count().ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text("0");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text(subject.Count(x => x.TotalScore >= 50).ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).AlignCenter().Text(subject.Count(x => x.TotalScore < 50).ToString());
                            }
                        });
                    }
                });
            });
        }).GeneratePdf();
    }

    public byte[] GenerateSeatNumbersPdf(IEnumerable<SeatNumber> seatNumbers)
    {
        // Simple list view
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, Unit.Centimetre);
                page.Header().Text("كشف أرقام الجلوس").FontSize(20).SemiBold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });
                    table.Header(h => {
                        h.Cell().Text("اسم الطالب");
                        h.Cell().Text("رقم الجلوس");
                        h.Cell().Text("اللجنة");
                    });
                    foreach (var sn in seatNumbers)
                    {
                        table.Cell().Text(sn.Student?.Name ?? "N/A");
                        table.Cell().Text(sn.Number);
                        table.Cell().Text(sn.Committee?.Name ?? "N/A");
                    }
                });
            });
        }).GeneratePdf();
    }

    public byte[] GenerateSeatSlipsPdf(IEnumerable<SeatNumber> seatNumbers)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0.5f, Unit.Centimetre);
                
                page.Content().Padding(0.5f, Unit.Centimetre).Grid(grid =>
                {
                    grid.Columns(2);
                    grid.Spacing(10);

                    foreach (var sn in seatNumbers)
                    {
                        grid.Item().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(10).Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text("محافظة الجيزة").FontSize(9).SemiBold();
                                    c.Item().Text("إدارة الهرم التعليمية").FontSize(9).SemiBold();
                                    c.Item().Text("مدارس السنا الخاصة").FontSize(9).SemiBold();
                                });
                                // Add Placeholder for Logo
                                row.ConstantItem(35).Height(35).Placeholder();
                            });

                            col.Item().PaddingTop(5).AlignCenter().Text("الفصل الدراسي الأول 2024-2025").FontSize(10).SemiBold();
                            
                            col.Item().PaddingTop(5).Row(row => {
                                row.RelativeItem().Text($"اللجنة : {sn.Committee?.Name ?? "N/A"}").FontSize(9);
                                row.RelativeItem().AlignRight().Text($"لجنة : {sn.Committee?.Id ?? 0}").FontSize(9);
                            });

                            col.Item().PaddingTop(5).Text($"الطالب : {sn.Student?.Name}").FontSize(10).SemiBold();
                            col.Item().Text($"الصف : {sn.Student?.Enrollments?.FirstOrDefault()?.Section?.Class?.Stage?.StageName}").FontSize(9);
                            
                            col.Item().PaddingTop(5).AlignRight().Text($"رقم الجلوس : {sn.Number}").FontSize(14).SemiBold();
                        });
                    }
                });
            });
        }).GeneratePdf();
    }

    public byte[] GenerateCertificatePdf(Student student, IEnumerable<Grade> grades, YearlyActivity activity)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                
                page.Content().Border(2).BorderColor(Colors.Blue.Darken2).Padding(1, Unit.Centimetre).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Designy School").FontSize(24).SemiBold();
                            c.Item().Text("Official Student Certificate").FontSize(12).Italic();
                        });
                        row.RelativeItem().AlignRight().Text($"Date: {System.DateTime.Now:dd/MM/yyyy}");
                    });

                    col.Item().PaddingVertical(1, Unit.Centimetre).LineHorizontal(1);

                    col.Item().Text($"Student Name: {student.Name}").FontSize(16).SemiBold();
                    
                    col.Item().PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });
                        table.Header(h => { h.Cell().Text("Subject"); h.Cell().Text("Score"); h.Cell().Text("Status"); });
                        foreach (var g in grades)
                        {
                            table.Cell().Text(g.Subject?.SubjectName ?? "N/A");
                            table.Cell().Text(g.TotalScore.ToString());
                            table.Cell().Text(g.TotalScore >= 50 ? "Pass" : "Fail");
                        }
                    });

                    if (activity != null)
                    {
                        col.Item().PaddingTop(1, Unit.Centimetre).Text("Yearly Activities").FontSize(14).SemiBold();
                        col.Item().Text($"Cooperative: {activity.Cooperative}, Behavior: {activity.Behavior}");
                    }
                });
            });
        }).GeneratePdf();
    }

    public byte[] GenerateCommitteesPdf(IEnumerable<ExamCommittee> committees)
    {
        return Document.Create(container =>
        {
            foreach (var c in committees)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    
                    page.Header().Column(col =>
                    {
                        col.Item().AlignCenter().Text("كشف لجنة امتحان").FontSize(20).SemiBold();
                        col.Item().PaddingVertical(5).Row(row =>
                        {
                            row.RelativeItem().Text($"اسم اللجنة: {c.Name}").FontSize(12);
                            row.RelativeItem().AlignCenter().Text($"رقم الغرفة: {c.RoomNumber}").FontSize(12);
                            row.RelativeItem().AlignRight().Text($"المراقب: {c.Supervisor?.FullName ?? "غير محدد"}").FontSize(12);
                        });
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("م").SemiBold();
                            h.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("اسم الطالب").SemiBold();
                            h.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignCenter().Text("رقم الجلوس").SemiBold();
                        });

                        int i = 1;
                        foreach (var sn in c.SeatNumbers.OrderBy(x => x.Number))
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignCenter().Text(i++.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(sn.Student?.Name ?? "N/A");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignCenter().Text(sn.Number);
                        }
                    });

                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("صفحة ");
                        x.CurrentPageNumber();
                    });
                });
            }
        }).GeneratePdf();
    }
}
