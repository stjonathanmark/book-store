import { BaseBook } from "./base-book";

export class OpenLibraryBook extends BaseBook
{
    id: number = 0;
    authorName: Array<string> = [];
    isbn: Array<string> = [];
    firstPublishYear: number = 0;
    key: string = "";
    coverI: number = 0;
}