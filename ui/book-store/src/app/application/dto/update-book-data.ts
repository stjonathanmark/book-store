import { Genre } from "../../domain/entities/genre"

export interface UpdateBookData {
    price: number;
    genre: Genre | null;
    stock: number | null; 
}