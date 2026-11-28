import { inject, Injectable } from "@angular/core";
import { CatalogService } from "../../application/ports/catalog-service";
import { SearchCatalogResponse } from "../../application/dto/catalog-responses";
import { HttpClient } from "@angular/common/http";
import { firstValueFrom } from "rxjs";

@Injectable({
    providedIn: 'root'
})
export class CatalogHttpService implements CatalogService {
    private http = inject(HttpClient);

    async search(searchBy: string, searchTerm: string, pageNumber: number, pageSize: number): Promise<SearchCatalogResponse> {
        const queryString = `searchBy=${searchBy}&searchTerm=${searchTerm}&pageNumber=${pageNumber}&pageSize=${pageSize}`;
        return await firstValueFrom(this.http.get<SearchCatalogResponse>(`/api/catalog/search?${queryString}`));
    }
}