import { Book } from "../../domain/entities/book";
import { BookService } from "../../application/ports/book-service";
import { CreateBookResponse, DeleteBookResponse, GetBookResponse, GetBooksResponse, GetGenreOptionsResponse, UpdateBookResponse } from "../../application/dto/book-responses";
import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { firstValueFrom } from "rxjs";
import { OrderByDirection } from "../../application/data/order-by-direction";
import { FilterValue } from "../../application/data/filter-value";
import { Genre } from "../../domain/entities/genre";

@Injectable({
    providedIn: "root"
})
export class BookHttpService implements BookService {
    http = inject(HttpClient);

    async create(entity: Book): Promise<CreateBookResponse> {
        return await firstValueFrom(this.http.post<CreateBookResponse>("/api/books", { book: entity }));
    }

    async getAll(filters: Map<string, FilterValue> | null, orderBys: Map<string, OrderByDirection> | null, pageNumber: number, pageSize: number, maxPageLinks: number): Promise<GetBooksResponse> {
        var queryString = `PageNumber=${pageNumber}&PageSize=${pageSize}&MaximumNumberOfPageLinks=${maxPageLinks}`;
        filters?.forEach((val, key) => queryString += `&${key}=${val.value}&FilterOperators[${key}]=${val.operator}`);
        orderBys?.forEach((val, key) => queryString += `&OrderBys[${key}]=${val}`);

        return await firstValueFrom(this.http.get<GetBooksResponse>(`/api/books?${queryString}`));
    }
    
    async getById(id: number): Promise<GetBookResponse> {
        return await firstValueFrom(this.http.get<GetBookResponse>(`/api/books/${id}`));
    }

    async getGenreOptions(): Promise<GetGenreOptionsResponse> {
        return await firstValueFrom(this.http.get<GetGenreOptionsResponse>(`/api/books/options/genres`));
    }

    async update(id: number, genre: Genre, price: number, stock: number | null): Promise<UpdateBookResponse> {
        return await firstValueFrom(this.http.put<UpdateBookResponse>(`/api/books/${id}`, { genre, price, stock }));
    }

    async delete(id: number): Promise<DeleteBookResponse> {
        return await firstValueFrom(this.http.delete<DeleteBookResponse>(`/api/books/${id}`));
    }
}