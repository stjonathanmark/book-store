import { BaseResponse } from "./base-response";
import { Book } from "../../domain/entities/book";
import { MultiEntityResponse } from "./multi-entity-response";
import { SingleEntityResponse } from "./single-entity-response";

export class CreateBookResponse extends BaseResponse { }

export class DeleteBookResponse extends BaseResponse { }

export class GetBookResponse extends SingleEntityResponse<Book> { }

export class GetBooksResponse extends MultiEntityResponse<Book> { }

export class UpdateBookResponse extends BaseResponse { }