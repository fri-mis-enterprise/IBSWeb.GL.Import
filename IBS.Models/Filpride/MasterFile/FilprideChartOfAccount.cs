using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IBS.Models.Filpride.MasterFile
{
    public class FilprideChartOfAccount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AccountId { get; set; }

        public bool IsMain { get; set; }

        [Display(Name = "Account Number")]
        [StringLength(20)]
        public string AccountNumber { get; set; } = null!;

        [Display(Name = "Account Name")]
        [StringLength(200)]
        public string AccountName { get; set; } = null!;

        [StringLength(50)]
        public string? Priority { get; set; }

        [StringLength(25)]
        [Display(Name = "Account Type")]
        public string? AccountType { get; set; }

        [StringLength(20)]
        [Display(Name = "Normal Balance")]
        public string? NormalBalance { get; set; }

        public int Level { get; set; }

        // Change Parent to an int? (nullable) for FK reference
        public int? ParentAccountId { get; set; }

        [NotMapped]
        public List<SelectListItem>? Main { get; set; }

        [Display(Name = "Created By")]
        [StringLength(50)]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        [Column(TypeName = "timestamp without time zone")]
        public DateTime CreatedDate { get; set; } = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));

        [Display(Name = "Edited By")]
        [StringLength(50)]
        public string? EditedBy { get; set; }

        [Display(Name = "Edited Date")]
        [Column(TypeName = "timestamp without time zone")]
        public DateTime EditedDate { get; set; }

        public bool HasChildren { get; set; }

        public bool IsHidden { get; set; }

        [StringLength(20)]
        public string FinancialStatementType { get; set; } = null!;

        // Select List

        #region Select List

        [NotMapped]
        public List<SelectListItem>? Accounts { get; set; }

        #endregion

        #region Navigation Properties

        [ForeignKey(nameof(ParentAccountId))]
        public virtual FilprideChartOfAccount? ParentAccount { get; set; }

        public virtual ICollection<FilprideChartOfAccount> Children { get; set; } = new List<FilprideChartOfAccount>();

        public ICollection<FilprideGLPeriodBalance> Balances { get; set; } =  new List<FilprideGLPeriodBalance>();

        public ICollection<FilprideGLSubAccountBalance> SubAccountBalances { get; set; } = new List<FilprideGLSubAccountBalance>();

        #endregion

        /// <summary>
        /// Orders accounts depth-first: each parent is followed by its children.
        /// Accounts whose parent is not in the input are treated as roots.
        /// </summary>
        public static List<FilprideChartOfAccount> OrderByHierarchy(IEnumerable<FilprideChartOfAccount> accounts)
        {
            var accountList = accounts.ToList();
            var accountIds = accountList.Select(a => a.AccountId).ToHashSet();
            var childrenByParent = accountList.ToLookup(a =>
                a.ParentAccountId is { } parentId && accountIds.Contains(parentId) ? parentId : (int?)null);
            var ordered = new List<FilprideChartOfAccount>(accountList.Count);

            void AddChildren(int? parentId)
            {
                foreach (var account in childrenByParent[parentId]
                             .OrderBy(a => string.IsNullOrEmpty(a.Priority))
                             .ThenBy(a => a.Priority ?? string.Empty)
                             .ThenBy(a => a.AccountNumber)
                             .ThenBy(a => a.AccountId))
                {
                    ordered.Add(account);
                    AddChildren(account.AccountId);
                }
            }

            AddChildren(null);
            return ordered;
        }
    }
}
