import { BaseResponse } from "./base-response";
import { Book } from "../../domain/entities/book";
import { MultiEntityResponse } from "./multi-entity-response";
import { SingleEntityResponse } from "./single-entity-response";
import { GenreOption } from "../../domain/entities/genre-option";

export class CreateBookResponse extends BaseResponse { }

export class DeleteBookResponse extends BaseResponse { }

export class GetBookResponse extends SingleEntityResponse<Book> { }

export class GetBooksResponse extends MultiEntityResponse<Book> { }

export class UpdateBookResponse extends BaseResponse { }

export class GetGenreOptionsResponse extends BaseResponse { 
    genreOptions: Array<GenreOption> = [];
}