import { Component, inject, OnInit, signal } from '@angular/core';
import { Book } from '../../../domain/entities/book';
import { BOOK_SERVICE_TOKEN } from '../../../application/ports/book-service';
import { fromEvent } from 'rxjs';
import { TableModule } from 'primeng/table';
import { OrderByDirection } from '../../../application/data/order-by-direction';
import { CommonModule } from '@angular/common';
import { Genre } from '../../../domain/entities/genre';
import { SortEvent } from 'primeng/api';

@Component({
  selector: 'app-content',
  imports: [CommonModule, TableModule],
  templateUrl: './content.html',
  styleUrl: './content.css',
})
export class Content implements OnInit {
  bookService = inject(BOOK_SERVICE_TOKEN);

  books = signal(new Array<Book>);
  message = signal("Before Selection");

  async ngOnInit() {
    const response = await this.bookService.getAll(null, null, 1, 2, 9);
    this.books.set(response.entities);
    for (let book of this.books()) {
      let strValue: string = Genre[book.genre ?? 0]
      console.log(strValue);
    }

    fromEvent(window, 'onGenreChange').subscribe((event) => {
      this.message.set(<string>(<any>event).detail);
    });
  }

  onSort(evt: SortEvent) {
    console.log(evt)
  }
}
