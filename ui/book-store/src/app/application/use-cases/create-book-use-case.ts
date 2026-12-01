import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";
import { Option } from "../../domain/entities/option";
import { OptionsService } from "../utilities/options-service";
import { OpenLibraryBook } from "../../domain/entities/open-library-book";
import { ManagedBookData } from "../dto/managed-book-data";
import { Book } from "../../domain/entities/book";
import { AppErrorOptions } from "../../domain/entities/app-error-options";

@Injectable({
    providedIn: 'root'
})
export class CreateBookUseCase {
    private bookService = inject(BOOK_SERVICE_TOKEN);
    private optionsService = inject(OptionsService);

    successMessage: string = '';

    getGenreOptions(): Array<Option> {
        return this.optionsService.getGenreOptions();
    }

    async execute(book: OpenLibraryBook, createBookData: ManagedBookData) {

        var bookToCreate = new Book();
        bookToCreate.author = book.authorName ? book.authorName.join(', ') : 'No Author(s) Found';
        let coverId = book.coverI;
        bookToCreate.coverUrl = `https://covers.openlibrary.org/b/id/${ coverId }-M.jpg`;
        bookToCreate.isbn = book.isbn.length ? book.isbn[0] : 'No ISBN Found';
        bookToCreate.title = book.title
        bookToCreate.openLibraryKey = book.key;
        bookToCreate.description = book.description;
        bookToCreate.publishedYear = book.firstPublishYear;

        bookToCreate.genre = createBookData.genre;
        bookToCreate.price = createBookData.price!;
        bookToCreate.stock = createBookData.stock;

        const response = await this.bookService.create(bookToCreate);

        if (!response.successful) {
            var appErrOpts = new AppErrorOptions();
            appErrOpts.data = response.data;

            throw new Error(response.message, appErrOpts);
        } else
            this.successMessage = response.message;
    }
    
}