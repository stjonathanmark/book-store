import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";import { OrderByDirection } from "../data/order-by-direction";
import { FilterValue } from "../data/filter-value";
import { FilterMetadata } from "primeng/api";
import { Genre } from "../../domain/entities/genre";
import { BasePagingUseCase } from "./base-paging-use-case";

@Injectable({
    providedIn: "root"
})
export class GetBooksUseCase extends BasePagingUseCase {
    bookService = inject(BOOK_SERVICE_TOKEN);

    private filters = new Map<string, FilterValue>();
    private orderBys = new Map<string, OrderByDirection>();

    maxPageLinks: number = 9;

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
    
    async execute() {
        const response = await this.bookService.getAll(this.filters, this.orderBys, this.pageNumber, this.pageSize, this.maxPageLinks);
        if (!response.successful)
            throw new Error(response.message);

        if (response.pagingInfo)
            this.itemCount = response.pagingInfo.itemCount ?? 0;

        return response.entities;
    }
}