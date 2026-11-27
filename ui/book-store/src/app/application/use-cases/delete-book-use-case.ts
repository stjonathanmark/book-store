import { inject, Injectable } from "@angular/core";
import { BOOK_SERVICE_TOKEN } from "../ports/book-service";

@Injectable({
    providedIn: 'root'
})
export class DeleteBookUseCase {
    bookService = inject(BOOK_SERVICE_TOKEN);
    successMessage: string = '';

    async execute(id: number) {
        const response = await this.bookService.delete(id);

        if (!response.successful) {
            throw new Error(response.message);
        }
        else
            this.successMessage = response.message;
    }
}