import { Genre } from "../../domain/entities/genre"

export interface ManagedBookData {
    price: number | null;
    genre: Genre | null;
    stock: number | null; 
}