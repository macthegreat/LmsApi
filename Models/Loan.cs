using LmsApi.Enums;

namespace LmsApi.models;

public class Loan
{
    public int Id {get;set;}
    public int BookId{get;set;}
    public int MemberId {get;set;}
    public LoanStatus LoanStatu {get;set;}
    public DateTime IssuesAt {get;set;}
    public DateTime DueAt {get;set;}
    public DateTime? ReturnedAt {get;set;}
}