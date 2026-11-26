import { Component, inject, OnInit, signal } from '@angular/core';
import { GetBooksUseCase } from '../../../application/use-cases/get-books-use-case';
import { Book } from '../../../domain/entities/book';
import { CommonModule } from '@angular/common';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { fromEvent } from 'rxjs';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-book-data-table',
  imports: [CommonModule, TableModule],
  templateUrl: './book-data-table.html',
  styleUrl: './book-data-table.css',
})
export class BookDataTable implements OnInit {
  private getBooks = inject(GetBooksUseCase);
  private messageService = inject(MessageService)

  books = signal(new Array<Book>());
  loading = signal(false);
  message = signal("Before Selection");
  totalRecords = signal(0);


  async ngOnInit() {
    this.addOnGenreChangeEventHandler();
  }

  addOnGenreChangeEventHandler() {
    fromEvent(window, 'onGenreChange').subscribe(async (evt) => {
      try {
        this.loading.set(true);
        this.getBooks.applyGenreFilter((<any>evt).detail);
        this.books.set(await this.getBooks.execute());
        this.totalRecords.set(this.getBooks.itemCount);
      } catch(err: any) {
        this.messageService.add({ severity: 'danger', summary: 'Data Table Error', detail: err.message, life: 30000, key: 'top-right' });
      } finally {
        this.loading.set(false);
      }
    });
  }

  async lazyLoadData(evt: TableLazyLoadEvent) {
    try {
      this.loading.set(true)

      this.getBooks.setupPaging(evt.first, evt.rows);
      
      this.getBooks.clearOrderBys();
      this.getBooks.applyOrderBy(evt.sortField, evt.sortOrder)

      this.books.set(await this.getBooks.execute());

      this.totalRecords.set(this.getBooks.itemCount);
    } catch(err: any) {
        this.messageService.add({ severity: 'danger', summary: 'Data Table Error', detail: err.message, life: 30000, key: 'top-right' });
    } finally {
      this.loading.set(false);
    }
  }
}
