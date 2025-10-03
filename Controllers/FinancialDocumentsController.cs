using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialDocumentForm.Data;
using FinancialDocumentForm.Models;

namespace FinancialDocumentForm.Controllers
{
    public class FinancialDocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FinancialDocumentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /FinancialDocuments
        public async Task<IActionResult> Index(string? search, string? sortBy)
        {
            ViewData["Search"] = search ?? string.Empty;
            ViewData["SortBy"] = sortBy ?? "date_desc";

            var query = _context.FinancialDocuments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d =>
                    d.Subject.Contains(search) ||
                    d.FinancialApprovalNumber.Contains(search) ||
                    d.PersonName.Contains(search) ||
                    d.Amount.Contains(search) ||
                    d.Name.Contains(search) ||
                    d.FinalName.Contains(search));
            }

            query = (sortBy) switch
            {
                "date_asc" => query.OrderBy(d => d.CreatedDate),
                "approval_desc" => query.OrderByDescending(d => d.FinancialApprovalNumber),
                "approval_asc" => query.OrderBy(d => d.FinancialApprovalNumber),
                "amount_desc" => query.OrderByDescending(d => d.Amount),
                "amount_asc" => query.OrderBy(d => d.Amount),
                "subject" => query.OrderBy(d => d.Subject),
                _ => query.OrderByDescending(d => d.CreatedDate)
            };

            var list = await query.ToListAsync();
            return View(list);
        }

        // GET: /FinancialDocuments/Create
        public IActionResult Create()
        {
            return View(new FinancialDocument());
        }

        // POST: /FinancialDocuments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinancialDocument model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.CreatedDate = DateTime.Now;
            _context.FinancialDocuments.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "تم إنشاء المستند بنجاح";
            return RedirectToAction(nameof(Index));
        }

        // GET: /FinancialDocuments/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var doc = await _context.FinancialDocuments.FindAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        // POST: /FinancialDocuments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FinancialDocument model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var doc = await _context.FinancialDocuments.FindAsync(id);
            if (doc == null) return NotFound();

            // Map updated fields explicitly to avoid binding/tracking issues
            doc.RecipientTitle = model.RecipientTitle;
            doc.FinancialApprovalNumber = model.FinancialApprovalNumber;
            doc.Subject = model.Subject;
            doc.PersonName = model.PersonName;
            doc.Amount = model.Amount;
            doc.SecondAmount = model.SecondAmount;
            doc.Name = model.Name;
            doc.BankNumber = model.BankNumber;
            doc.PhoneNumber = model.PhoneNumber;
            doc.FinalName = model.FinalName;
            doc.Account = model.Account;
            doc.FiscalYear = model.FiscalYear;
            doc.UpdatedDate = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم تحديث المستند بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(model);
            }
        }

        // POST: /FinancialDocuments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var doc = await _context.FinancialDocuments.FindAsync(id);
            if (doc != null)
            {
                _context.Remove(doc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "تم حذف المستند بنجاح";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /FinancialDocuments/Print/5
        public async Task<IActionResult> Print(int id)
        {
            var doc = await _context.FinancialDocuments.FindAsync(id);
            if (doc == null) return NotFound();
            return View(doc);
        }

        // GET: /FinancialDocuments/Export
        public async Task<IActionResult> Export(string? search, string? sortBy)
        {
            var query = _context.FinancialDocuments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d =>
                    d.Subject.Contains(search) ||
                    d.FinancialApprovalNumber.Contains(search) ||
                    d.PersonName.Contains(search) ||
                    d.Amount.Contains(search) ||
                    d.Name.Contains(search) ||
                    d.FinalName.Contains(search));
            }

            query = (sortBy) switch
            {
                "date_asc" => query.OrderBy(d => d.CreatedDate),
                "approval_desc" => query.OrderByDescending(d => d.FinancialApprovalNumber),
                "approval_asc" => query.OrderBy(d => d.FinancialApprovalNumber),
                "amount_desc" => query.OrderByDescending(d => d.Amount),
                "amount_asc" => query.OrderBy(d => d.Amount),
                "subject" => query.OrderBy(d => d.Subject),
                _ => query.OrderByDescending(d => d.CreatedDate)
            };

            var documents = await query.ToListAsync();
            
            // Create Excel-compatible HTML content
            var excelContent = GenerateExcelContent(documents);
            
            var bytes = System.Text.Encoding.UTF8.GetBytes(excelContent);
            return File(bytes, "application/vnd.ms-excel", $"المستندات_المالية_{DateTime.Now:yyyy-MM-dd}.xls");
        }

        private string GenerateExcelContent(List<FinancialDocument> documents)
        {
            var html = $@"
<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:x='urn:schemas-microsoft-com:office:excel' xmlns='http://www.w3.org/TR/REC-html40'>
<head>
    <meta charset='utf-8'>
    <meta name='ExcelCreated' content='true'>
    <style>
        table {{ border-collapse: collapse; width: 100%; font-family: 'Arial', sans-serif; }}
        th {{ background-color: #2563eb; color: white; font-weight: bold; padding: 12px 8px; text-align: center; border: 1px solid #1d4ed8; }}
        td {{ padding: 10px 8px; border: 1px solid #d1d5db; text-align: center; }}
        tr:nth-child(even) {{ background-color: #f9fafb; }}
        .number {{ text-align: right; font-weight: bold; }}
        .date {{ text-align: center; color: #6b7280; }}
        .amount {{ text-align: right; font-weight: bold; color: #059669; }}
        .subject {{ text-align: right; max-width: 200px; word-wrap: break-word; }}
        .approval-number {{ text-align: center; font-weight: bold; color: #dc2626; }}
        .header {{ text-align: center; color: #1f2937; margin-bottom: 20px; }}
        .footer {{ margin-top: 30px; text-align: center; color: #6b7280; font-size: 12px; }}
    </style>
</head>
<body>
    <h2 class='header'>المستندات المالية المحفوظة</h2>
    <p class='header'>تاريخ التصدير: {DateTime.Now.ToString("yyyy/MM/dd")}</p>
    <table>
        <thead>
            <tr>
                <th>رقم التصديق</th>
                <th>الموضوع</th>
                <th>المبلغ (جنيه)</th>
                <th>تاريخ الإنشاء</th>
                <th>آخر تحديث</th>
                <th>اسم الشخص</th>
                <th>رقم البنك</th>
                <th>الهاتف</th>
                <th>الاسم النهائي</th>
                <th>الحساب</th>
                <th>السنة المالية</th>
            </tr>
        </thead>
        <tbody>";

            foreach (var doc in documents)
            {
                html += $@"
            <tr>
                <td class='approval-number'>{doc.FinancialApprovalNumber}</td>
                <td class='subject'>{doc.Subject}</td>
                <td class='amount'>{doc.Amount}</td>
                <td class='date'>{doc.CreatedDate:yyyy/MM/dd}</td>
                <td class='date'>{(doc.UpdatedDate?.ToString("yyyy/MM/dd") ?? "-")}</td>
                <td>{doc.PersonName}</td>
                <td>{doc.BankNumber}</td>
                <td>{doc.PhoneNumber}</td>
                <td>{doc.FinalName}</td>
                <td>{doc.Account}</td>
                <td>{doc.FiscalYear}</td>
            </tr>";
            }

            html += $@"
        </tbody>
    </table>
    <div class='footer'>
        <p>تم إنشاء هذا التقرير بواسطة نظام المستندات المالية</p>
        <p>إجمالي المستندات: {documents.Count}</p>
    </div>
</body>
</html>";

            return html;
        }
    }
}


