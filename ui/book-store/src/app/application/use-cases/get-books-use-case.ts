import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";import { OrderByDirection } from "../data/order-by-direction";
import { FilterValue } from "../data/filterValue";
import { FilterMetadata } from "primeng/api";
import { Genre } from "../../domain/entities/genre";

@Injectable({
    providedIn: "root"
})
export class GetBooksUseCase {
    bookService = inject(BOOK_SERVICE_TOKEN);

    private filters = new Map<string, FilterValue>();
    private orderBys = new Map<string, OrderByDirection>();

    pageNumber: number = 1;
    pageSize: number = 1;
    maxPageLinks: number = 9;

    showPageLinks: boolean = false;
    firstPageLink: number | undefined = undefined;
    numberOfPageLinksToDisplay: number = 0;
    itemCount: number = 0;

    applyGenreFilter(genre: Genre) {
        this.clearFilters();
        this.pageNumber = 1;

        if (genre > -1) {
            const filters = { 
            genre: {  value: genre, matchMode: 'equals' } 
            };
            this.applyFilters(<FilterMetadata>filters);
        }
    }

    applyFilters(filters?: FilterMetadata) {
        if (!filters) return;

        Object
            .entries(filters)
            .forEach(
                ([column, filter]) => this.filters.set(
                    column[0].toUpperCase() + column.slice(1), 
                    { value: (<any>filter).value, operator: (<any>filter).matchMode}
                )
            );
    }

    applyOrderBy(column?: string | Array<string> | null | undefined, order?: number | null | undefined) {
        if (Array.isArray(column))
            column = column[0];
        this.orderBys.set(column ?? "title", (order == null || order == undefined || order === 1) ? OrderByDirection.Ascending : OrderByDirection.Descending);
    }

    clearFilters() {
        this.filters.clear();
    }

    clearOrderBys() {
        this.orderBys.clear();
    }

    getNewPageNumber(skippedRows: number) {
        this.pageNumber = skippedRows === 0 ? 1 : skippedRows / this.pageSize + 1;
    }

    setupPaging(first: number | null | undefined, rows: number | null | undefined) {
         if (this.pageSize != rows) {
        this.pageNumber = 1
        this.pageSize = rows ?? 1;
      } else 
        this.getNewPageNumber(first ?? 1);
    }
    
    async execute() {
        const response = await this.bookService.getAll(this.filters, this.orderBys, this.pageNumber, this.pageSize, this.maxPageLinks);
        if (!response.successful)
            throw new Error(response.message);

        var pagingInfo = response.pagingInfo;

        if (pagingInfo) {
            this.showPageLinks = true;
            this.firstPageLink = pagingInfo.startPage - 1;
            this.numberOfPageLinksToDisplay = (pagingInfo.endPage - pagingInfo.startPage) + 1;
            this.itemCount = pagingInfo.itemCount ?? 0;
        }
        else
            this.showPageLinks = false

        return response.entities;
    }
}