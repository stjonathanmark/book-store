import { Component, inject, OnInit, signal } from '@angular/core';
import { Book } from '../../../domain/entities/book';
import { BOOK_SERVICE_TOKEN } from '../../../application/ports/book-service';
import { fromEvent } from 'rxjs';
import { Genre } from '../../../domain/entities/genre';
import { BookDataTable } from '../book-data-table/book-data-table';

@Component({
  selector: 'app-content',
  imports: [BookDataTable],
  templateUrl: './content.html',
  styleUrl: './content.css',
})
export class Content {

}
