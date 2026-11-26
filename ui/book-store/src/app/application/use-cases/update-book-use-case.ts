import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";
import { Genre } from "../../domain/entities/genre";
import { Option } from "../../domain/entities/option";
import { UpdateBookData } from "../dto/update-book-data";
import { AppErrorOptions } from "../../domain/entities/app-error-options";

@Injectable({
    providedIn: "root"
})
export class UpdateBookUseCase {
    private bookService = inject(BOOK_SERVICE_TOKEN);
    successMessage: string = '';

    getGenreOptions(): Array<Option> {
        return [
            { label: Genre[Genre.Biography], value: Genre.Biography },
            { label: Genre[Genre.Children], value: Genre.Children },
            { label: Genre[Genre.Fantasy], value: Genre.Fantasy },
            { label: Genre[Genre.Fiction], value: Genre.Fiction },
            { label: Genre[Genre.History], value: Genre.History },
            { label: Genre[Genre.Mystery], value: Genre.Mystery },
            { label: Genre[Genre.NonFiction], value: Genre.NonFiction },
            { label: Genre[Genre.SciFi], value: Genre.SciFi }
        ]
    }

    async execute(id: number, updatedData: UpdateBookData) {
        const response = await this.bookService.update(id, updatedData.genre!, updatedData.price, updatedData.stock ?? 0);
        
        if (!response.successful) {
            var errOpts = new AppErrorOptions();
            errOpts.data = response.data;
            throw new Error(response.message, errOpts);
        } 
        else 
            this.successMessage = response.message
    }
}