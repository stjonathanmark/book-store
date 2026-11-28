import { InjectionToken } from "@angular/core";
import { SearchCatalogResponse } from "../dto/catalog-responses";

export interface CatalogService {
    search(searchBy: string, searchTerm: string, pageNumber: number, pageSize: number) : Promise<SearchCatalogResponse>
}

export const CATALOG_SERVICE_TOKEN = new InjectionToken<CatalogService>('CatalogService');