import { InjectionToken } from "@angular/core";
import { Book } from "../../domain/entities/book";
import { CreateBookResponse, DeleteBookResponse, GetBookResponse, GetBooksResponse, UpdateBookResponse } from "../dto/book-responses";
import { OrderByDirection } from "../data/order-by-direction";

export interface BookService {
    create(book: Book): Promise<CreateBookResponse>;
    getAll(filters: Map<string, any> | null, orderBys: Map<string, OrderByDirection> | null, pageNumber: number, pageSize: number, maxPageLinks: number): Promise<GetBooksResponse>;
    getById(id: number): Promise<GetBookResponse>;
    update(id: number, request: any): Promise<UpdateBookResponse>;
    delete(id: number): Promise<DeleteBookResponse>;
}

export const BOOK_SERVICE_TOKEN = new InjectionToken<BookService>('BookService');