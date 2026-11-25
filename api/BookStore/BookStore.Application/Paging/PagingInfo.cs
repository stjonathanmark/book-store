namespace BookStore.Application.Paging;

public class PagingInfo : IPagingInfo
{
    public virtual int EndPage { get; set; }

    public virtual long? ItemCount { get; set; }

    public virtual int MaxPageLinks{ get; set;  }

    public virtual int? NextPage { get; set; }

    public virtual int PageCount { get; set; }

    public virtual int? PageNumber { get; set; }

    public virtual int? PageSize { get; set; }

    public virtual int? PrevPage { get; set; }

    public virtual bool ShowFirst { get; set; }

    public virtual bool ShowLast { get; set; }

    public virtual bool ShowNext { get; set; }

    public virtual bool ShowPrev { get; set; }

    public virtual int StartPage { get; set; }
}
