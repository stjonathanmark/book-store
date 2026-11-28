import { inject, Injectable } from "@angular/core";
import { CATALOG_SERVICE_TOKEN } from "../ports/catalog-service";
import { AppErrorOptions } from "../../domain/entities/app-error-options";
import { BasePagingUseCase } from "./base-paging-use-case";

@Injectable({
    providedIn: 'root'
})
export class SearchCatalogUseCase extends BasePagingUseCase {
    private catalogService = inject(CATALOG_SERVICE_TOKEN);

    searchBy: string = '';
    searchTerm: string = '';

    getSearcyByOptions() {
        return [
            { label: 'Title', value: 'title' },
            { label: 'Author', value: 'author' },
            { label: 'ISBN', value: 'isbn' }
        ];
    }

    async execute() {
        const response = await this.catalogService.search(this.searchBy, this.searchTerm, this.pageNumber, this.pageSize);

        if (!response.successful) {
            let options = new AppErrorOptions();
            options.data = response.data;

            throw new Error(response.message, options)
        }

        if (response.pagingInfo)
            this.itemCount = response.pagingInfo.itemCount ?? 0;

        return response.entities;
    }
} 