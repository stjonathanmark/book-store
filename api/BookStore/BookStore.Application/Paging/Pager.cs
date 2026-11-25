namespace BookStore.Application.Paging;

public class Pager : IPagingInfo
{
    private long? itemCount;
    private int? pageSize;
    private int pageCount;

    public Pager()
    {

    }

    public Pager(long itemCount, int pageNumber, int pageSize, int maxPages)
    {
        PageEntities(itemCount, pageNumber, pageSize, maxPages);
    }

    public long? ItemCount
    {
        get { return itemCount; }
        set
        {
            itemCount = value;
            GetPageCount();
        }
    }

    public int? PageNumber { get; set; }

    public int? PageSize
    {
        get { return pageSize; }
        set
        {
            pageSize = value;
            GetPageCount();
        }
    }

    public int PageCount
    {
        get
        {
            GetPageCount();
            return pageCount;
        }
    }

    public int StartPage { get; private set; }

    public int EndPage { get; private set; }

    public int MaxPageLinks{ get; set; }

    public int? PrevPage
    {
        get
        {
            int? prevPageNum = null;

            if (ShowPrev && PageNumber.HasValue)
            {
                prevPageNum = PageNumber.Value - 1;
            }

            return prevPageNum;
        }
    }

    public int? NextPage
    {
        get
        {
            int? nextPageNum = null;

            if (ShowNext && PageNumber.HasValue)
            {
                nextPageNum = PageNumber.Value + 1;
            }

            return nextPageNum;
        }
    }

    public bool ShowFirst { get; private set; }

    public bool ShowPrev { get; private set; }

    public bool ShowNext { get; private set; }

    public bool ShowLast { get; private set; }

    public void PageEntities()
    {
        GetPageCount();

        if (pageCount > 1)
        {
            if (pageCount <= MaxPageLinks)
            {
                StartPage = 1;
                EndPage = pageCount;
            }
            else
            {
                if (PageNumber < 1) PageNumber = 1;
                else if (PageNumber > PageCount) PageNumber = pageCount;

                int maxPagesBeforeCurrentPage = (int)Math.Floor(MaxPageLinks/ 2m);
                int maxPagesAfterCurrentPage = (int)(MaxPageLinks% 2 == 0 ? Math.Ceiling(MaxPageLinks/ 2m) : Math.Floor(MaxPageLinks/ 2m));

                if (PageNumber <= maxPagesBeforeCurrentPage)
                {
                    StartPage = 1;
                    EndPage = MaxPageLinks;
                }
                else if (PageNumber + maxPagesAfterCurrentPage > pageCount)
                {
                    StartPage = pageCount - (MaxPageLinks- 1);
                    EndPage = PageCount;
                }
                else
                {
                    EndPage = PageNumber!.Value + maxPagesAfterCurrentPage;
                    StartPage = PageNumber.Value - maxPagesBeforeCurrentPage;
                }
            }
        }
        else
        {
            StartPage = EndPage = 1;
        }

        ShowFirst = (StartPage > 1);
        ShowPrev = (PageNumber!.Value > 1);
        ShowNext = (PageNumber.Value < pageCount);
        ShowLast = (EndPage < pageCount);
    }

    public void PageEntities(long itemCount, int pageNumber, int pageSize, int maxPages)
    {
        this.itemCount = itemCount;
        this.pageSize = pageSize;
        PageNumber = pageNumber;
        MaxPageLinks= maxPages;
        PageEntities();
    }

    public void Reset()
    {
        itemCount = null;
        PageNumber = null;
        pageSize = null;
        pageCount = 0;
        StartPage = 0;
        EndPage = 0;
        MaxPageLinks= 0;
        ShowFirst = false;
        ShowPrev = false;
        ShowNext = false;
        ShowLast = false;
    }

    private void GetPageCount()
    {
        pageCount = (int)Math.Ceiling((decimal)itemCount! / (decimal)PageSize!);
    }

    public static implicit operator PagingInfo?(Pager? pager)
    {
        if (pager is null) return null;

        return new()
        {
            EndPage = pager.EndPage,
            ItemCount = pager.ItemCount,
            MaxPageLinks = pager.MaxPageLinks,
            NextPage = pager.NextPage,
            PageCount = pager.pageCount,
            PageNumber = pager.PageNumber,
            PageSize = pager.pageSize,
            PrevPage = pager.PrevPage,
            ShowFirst = pager.ShowFirst,
            ShowLast = pager.ShowLast,
            ShowPrev = pager.ShowPrev,
            ShowNext = pager.ShowNext,
            StartPage = pager.StartPage
        };
    }
}
