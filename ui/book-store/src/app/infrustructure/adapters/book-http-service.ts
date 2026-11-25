import { Book } from "../../domain/entities/book";
import { BookService } from "../../application/ports/book-service";
import { CreateBookResponse, DeleteBookResponse, GetBookResponse, GetBooksResponse, UpdateBookResponse } from "../../application/dto/book-responses";
import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { firstValueFrom } from "rxjs";
import { OrderByDirection } from "../../application/data/order-by-direction";

@Injectable({
    providedIn: "root"
})
export class BookHttpService implements BookService {
    http = inject(HttpClient);

    async create(entity: Book): Promise<CreateBookResponse> {
        return await firstValueFrom(this.http.post<CreateBookResponse>("/api/books", { book: entity }));
    }

    async getAll(filters: Map<string, any> | null, orderBys: Map<string, OrderByDirection> | null, pageNumber: number, pageSize: number, maxPageLinks: number): Promise<GetBooksResponse> {
        var queryString = `PageNumber=${pageNumber}&PageSize=${pageSize}&MaximumNumberOfPageLinks=${maxPageLinks}`;
        filters?.forEach((val, key) => queryString += `&${key}=${val}`);
        orderBys?.forEach((val, key) => queryString += `&OrderBys[${key}]=${val}`);

        return await firstValueFrom(this.http.get<GetBooksResponse>(`/api/books?${queryString}`));
    }
    
    async getById(id: number): Promise<GetBookResponse> {
        return await firstValueFrom(this.http.get<GetBookResponse>(`/api/books/${id}`));
    }

    async update(id: number, updatedData: any): Promise<UpdateBookResponse> {
        return await firstValueFrom(this.http.put<UpdateBookResponse>(`/api/books/${id}`, updatedData));
    }

    async delete(id: number): Promise<DeleteBookResponse> {
        return await firstValueFrom(this.http.delete<DeleteBookResponse>(`/api/books/${id}`));
    }

}