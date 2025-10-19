using GrapeCity.ActiveReports.SectionReportModel;
using GrapeCity.ActiveReports.Document.Section;
using GrapeCity.ActiveReports;

namespace Tree.Reports;

public class OverviewReport : SectionReport
{
    public OverviewReport(
        List<string> monthLabels,
        List<int> monthValues,
        List<string> categoryLabels,
        List<int> categoryValues,
        List<string> monthNotes
    )
    {
        // Cấu hình trang
        this.PageSettings.PaperKind = GrapeCity.ActiveReports.Printing.PaperKind.A4;
        this.PageSettings.Orientation = PageOrientation.Portrait;
        this.PageSettings.Margins.Top = 0.5f;
        this.PageSettings.Margins.Bottom = 0.5f;
        this.PageSettings.Margins.Left = 0.5f;
        this.PageSettings.Margins.Right = 0.5f;

        // Tạo các section
        var header = new ReportHeader();
        var detail = new Detail();
        var footer = new ReportFooter();

        // Cho phép section tự mở rộng
        detail.CanGrow = true;

        this.Sections.Add(header);
        this.Sections.Add(detail);
        this.Sections.Add(footer);

        // Tiêu đề
        var title = new Label
        {
            Text = "BÁO CÁO TỔNG QUAN",
            Top = 0.2f,
            Left = 0.2f,
            Width = 6f,
            Height = 0.3f,
            Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 16, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Bold),
            Alignment = TextAlignment.Center
        };
        header.Controls.Add(title);

        float top = 0.2f;

        // Biểu đồ cột: cây theo tháng
        detail.Controls.Add(new Label
        {
            Text = "Số lượng cây theo tháng:",
            Top = top,
            Left = 0.2f,
            Width = 6f,
            Height = 0.3f,
            Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 12, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Bold)
        });
        top += 0.35f;

        if (monthLabels.Count == 0)
        {
            detail.Controls.Add(new Label
            {
                Text = "Không có dữ liệu cây theo tháng.",
                Top = top,
                Left = 0.5f,
                Width = 6f,
                Height = 0.3f,
                Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 11, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Italic)
            });
            top += 0.3f;
        }
        else
        {
            for (int i = 0; i < monthLabels.Count; i++)
            {
                var note = string.IsNullOrWhiteSpace(monthNotes[i]) ? "" : $" {monthNotes[i]}";
                detail.Controls.Add(new Label
                {
                    Text = $"{monthLabels[i]}: {monthValues[i]} cây{note}",
                    Top = top,
                    Left = 0.5f,
                    Width = 6f,
                    Height = 0.3f,
                    Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 11)
                });
                top += 0.3f;
            }
        }

        top += 0.5f;

        // Biểu đồ tròn: tỷ lệ loại cây
        detail.Controls.Add(new Label
        {
            Text = "Tỷ lệ loại cây:",
            Top = top,
            Left = 0.2f,
            Width = 6f,
            Height = 0.3f,
            Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 12, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Bold)
        });
        top += 0.35f;

        if (categoryLabels.Count == 0)
        {
            detail.Controls.Add(new Label
            {
                Text = "Không có dữ liệu loại cây.",
                Top = top,
                Left = 0.5f,
                Width = 6f,
                Height = 0.3f,
                Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 11, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Italic)
            });
            top += 0.3f;
        }
        else
        {
            for (int i = 0; i < categoryLabels.Count; i++)
            {
                detail.Controls.Add(new Label
                {
                    Text = $"{categoryLabels[i]}: {categoryValues[i]} cây",
                    Top = top,
                    Left = 0.5f,
                    Width = 6f,
                    Height = 0.3f,
                    Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 11)
                });
                top += 0.3f;
            }
        }

        // Chân trang
        footer.Controls.Add(new Label
        {
            Text = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            Top = 0.2f,
            Left = 0.5f,
            Width = 6f,
            Height = 0.3f,
            Font = new GrapeCity.ActiveReports.Document.Drawing.Font("Arial", 10, GrapeCity.ActiveReports.Document.Drawing.FontStyle.Italic)
        });

        // Đảm bảo chiều cao đủ lớn nếu cần
        detail.Height = top + 1.0f;
    }
}
