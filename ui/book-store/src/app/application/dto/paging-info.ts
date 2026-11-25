export class PagingInfo {
    itemCount: number | null = null;
    pageNumber: number | null = null;
    pageSize: number | null = null;
    maxPageLinks: number = 9

    pageCount: number = 0;

    startPage: number = 0;
    endPage: number = 0;
    prevPage: number | null = null;
    nextPage: number | null = null;

    showFirst: boolean = false;
    showLast: boolean = false;
    showNext: boolean = false;
    showPrev: boolean = false;
}