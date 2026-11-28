import { Injectable } from "@angular/core";
import { Genre } from "../../domain/entities/genre";
import { Option } from "../../domain/entities/option";

@Injectable({
    providedIn: 'root'
})
export class OptionsService {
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
}