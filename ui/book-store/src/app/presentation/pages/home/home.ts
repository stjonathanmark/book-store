import { Component, inject, OnInit, signal } from '@angular/core';
import { Book } from '../../../domain/entities/book';
import { BOOK_SERVICE_TOKEN } from '../../../application/ports/book-service';
import { OrderByDirection } from '../../../application/data/order-by-direction';

@Component({
  selector: 'app-home',
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  bookService = inject(BOOK_SERVICE_TOKEN);

  books = signal(new Array<Book>);


  async ngOnInit() {
    const response = await this.bookService.getAll(null, null, 1, 2, 9);
    this.books.set(response.entities);
  }
}
