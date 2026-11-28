import { Genre } from "../../domain/entities/genre"

export interface ManagedBookData {
    price: number;
    genre: Genre | null;
    stock: number | null; 
}