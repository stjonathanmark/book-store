import { InjectionToken } from "@angular/core";
import { Book } from "../../domain/entities/book";
import { CreateBookResponse, DeleteBookResponse, GetBookResponse, GetBooksResponse, GetGenreOptionsResponse, UpdateBookResponse } from "../dto/book-responses";
import { OrderByDirection } from "../data/order-by-direction";
import { FilterValue } from "../data/filter-value";
import { Genre } from "../../domain/entities/genre";

export interface BookService {
    create(book: Book): Promise<CreateBookResponse>;
    getAll(filters: Map<string, FilterValue> | null, orderBys: Map<string, OrderByDirection> | null, pageNumber: number, pageSize: number, maxPageLinks: number): Promise<GetBooksResponse>;
    getById(id: number): Promise<GetBookResponse>;
    getGenreOptions(): Promise<GetGenreOptionsResponse>;
    update(id: number, genre: Genre, price: number, stock: number | null): Promise<UpdateBookResponse>;
    delete(id: number): Promise<DeleteBookResponse>;
}

export const BOOK_SERVICE_TOKEN = new InjectionToken<BookService>('BookService');