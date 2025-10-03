using System.ComponentModel.DataAnnotations;

namespace FinancialDocumentForm.Models
{
    public class FinancialDocument
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الرجاء اختيار السيد/السيدة")]
        [Display(Name = "السيد/السيدة")]
        public string RecipientTitle { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال رقم التصديق المالي")]
        [Display(Name = "رقم التصديق المالي")]
        public string FinancialApprovalNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال الموضوع")]
        [Display(Name = "الموضوع")]
        public string Subject { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال اسم السيد")]
        [Display(Name = "اسم السيد")]
        public string PersonName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال المبلغ")]
        [Display(Name = "المبلغ")]
        public string Amount { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال المبلغ الثاني")]
        [Display(Name = "المبلغ الثاني")]
        public string SecondAmount { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال الاسم")]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال رقم البنك")]
        [Display(Name = "رقم البنك")]
        public string BankNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال رقم الهاتف")]
        [Display(Name = "رقم الهاتف")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال الاسم")]
        [Display(Name = "الاسم")]
        public string FinalName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال الحساب")]
        [Display(Name = "الحساب")]
        public string Account { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الرجاء إدخال السنة المالية")]
        [Display(Name = "السنة المالية")]
        public string FiscalYear { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}
