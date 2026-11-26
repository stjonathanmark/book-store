import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";
import { Option } from "../../domain/entities/option";

@Injectable({
    providedIn: "root"
})
export class GetGenreOptionsUseCase {
    bookService = inject(BOOK_SERVICE_TOKEN);

    async execute() {
        const response = await this.bookService.getGenreOptions();

        if (!response.successful)
            throw new Error(response.message);

        let options = new Array<Option>();

        if (response?.genreOptions?.length)
            response.genreOptions.map(value => { 
                options.push({
                    label: `${value.genreName} (${value.numberOfBooksInGenre})`,
                    value: value.genre
                });
            });

         return [{label: 'All Genres', value: '-1' }, ...options]; 
    }
}