import { BaseBook } from "./base-book";
import { Genre } from "./genre";

export class Book extends BaseBook {
    id: number = 0;
    openLibraryKey: string = "";
    isbn: string = "";
    author: string = "";
    publishedYear: number | null = null
    coverUrl: string = "";

    genre: Genre | null = null
    price: number = 0;
    stock: number | null = null

    get genreName(): string {
        return "Genre Name";
    }
}