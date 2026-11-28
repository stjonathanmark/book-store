import { BaseBook } from "./base-book";
import { Genre } from "./genre";

export class Book extends BaseBook {
    id: number = 0;
    author: string = "";
    openLibraryKey: string = "";
    isbn: string = "";
    publishedYear: number | null = null;
    coverUrl: string = "";

    genre: Genre | null = null;
    price: number = 0;
    stock: number | null = null;

    genreName: string = "";
}