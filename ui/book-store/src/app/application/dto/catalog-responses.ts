import { OpenLibraryBook } from "../../domain/entities/open-library-book";
import { MultiEntityResponse } from "./multi-entity-response";

export class SearchCatalogResponse extends MultiEntityResponse<OpenLibraryBook> { }