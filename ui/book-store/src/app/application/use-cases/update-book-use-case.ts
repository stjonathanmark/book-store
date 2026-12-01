import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";
import { Option } from "../../domain/entities/option";
import { ManagedBookData } from "../dto/managed-book-data";
import { AppErrorOptions } from "../../domain/entities/app-error-options";
import { OptionsService } from "../utilities/options-service";

@Injectable({
    providedIn: "root"
})
export class UpdateBookUseCase {
    private bookService = inject(BOOK_SERVICE_TOKEN);
    private optionsService = inject(OptionsService);

    successMessage: string = '';

    getGenreOptions(): Array<Option> {
        return this.optionsService.getGenreOptions();
    }

    async execute(id: number, updatedData: ManagedBookData) {
        const response = await this.bookService.update(id, updatedData.genre!, updatedData.price!, updatedData.stock ?? 0);
        
        if (!response.successful) {
            var errOpts = new AppErrorOptions();
            errOpts.data = response.data;
            throw new Error(response.message, errOpts);
        } 
        else 
            this.successMessage = response.message
    }
}