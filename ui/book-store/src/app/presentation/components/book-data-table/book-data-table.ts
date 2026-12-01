import { Component, inject, OnInit, signal } from '@angular/core';
import { GetBooksUseCase } from '../../../application/use-cases/get-books-use-case';
import { Book } from '../../../domain/entities/book';
import { CommonModule } from '@angular/common';
import { TableLazyLoadEvent, TableModule } from 'primeng/table';
import { fromEvent } from 'rxjs';
import { ConfirmationService, MessageService } from 'primeng/api';
import { DialogModule } from 'primeng/dialog';
import { form, FormField, min, required } from '@angular/forms/signals';
import { ManagedBookData } from '../../../application/dto/managed-book-data';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { Option } from '../../../domain/entities/option';
import { ButtonModule } from 'primeng/button';
import { UpdateBookUseCase } from '../../../application/use-cases/update-book-use-case';
import { DeleteBookUseCase } from '../../../application/use-cases/delete-book-use-case';
import { MessageModule } from 'primeng/message';
import { SkeletonModule } from 'primeng/skeleton';
import { EventEmitterService } from '../../../application/utilities/event-emitter-service';

@Component({
  selector: 'app-book-data-table',
  imports: [CommonModule, TableModule, DialogModule, FormField, SelectModule, InputNumberModule, ButtonModule, MessageModule, SkeletonModule],
  providers: [],
  templateUrl: './book-data-table.html',
  styleUrl: './book-data-table.css',
})
export class BookDataTable implements OnInit {
  sleep = (ms: number) => new Promise(resolve => setTimeout(resolve, ms));

  private getBooks = inject(GetBooksUseCase);
  private updateBook = inject(UpdateBookUseCase);
  private deleteBook = inject(DeleteBookUseCase);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);
  private eventEmitterService = inject(EventEmitterService);

  bookToUpdate = signal<Book | null>(null);
  updateBookGenreOptions = signal<Array<Option>>([]);
  updateDialogVisible = signal(false);
  updateModel = signal<ManagedBookData>({ genre: null, price: 0, stock: null });
  updateForm = form(this.updateModel, s => {
    required(s.genre, { message: 'Genre is required.'});
    min(s.price, 0.01, {message: 'Price must be $0.01 or higher.'});
  });

  books = signal(new Array<Book>());
  loading = signal(false);
  loadingMessage = signal('first');
  first = signal<number | undefined>(0);
  totalRecords = signal(0);

  showUpdateDialog() {
    this.updateDialogVisible.set(true);
  }

  hideUpdateDialog() {
    this.updateDialogVisible.set(false);
  }

  async ngOnInit() {
    this.addOnGenreChangeEventHandler();
    this.updateBookGenreOptions.set(this.updateBook.getGenreOptions());
  }

  addOnGenreChangeEventHandler() {
    fromEvent(window, 'onGenreChange').subscribe(async (evt) => {
      try {
        this.loadingMessage.set('Filtering books by Genre. Please wait.')
        this.loading.set(true);
        this.getBooks.applyGenreFilter((<any>evt).detail);

        this.getBooks.pageNumber - 1;
        this.books.set(await this.getBooks.execute());
        this.first.set(0);
        this.totalRecords.set(this.getBooks.itemCount);
      } catch(err: any) {
        this.messageService.add({ severity: 'danger', summary: 'Data Table Error', detail: err.error.message, life: 30000 });
      } finally {
        await this.sleep(3000); // Being used to extend the time loading messages are shown.
        this.loading.set(false);
        this.loadingMessage.set('');
      }
    });
  }

  async lazyLoadData(evt: TableLazyLoadEvent) {
    try {
      let msg = this.loadingMessage() == "first" ? "Initializing and loading books. Please wait." : "Paging and/or sorting books. Please wait.";
      this.loadingMessage.set(msg)
      this.loading.set(true)

      this.getBooks.setupPaging(evt.first, evt.rows);
      this.getBooks.clearOrderBys();
      this.getBooks.applyOrderBy(evt.sortField, evt.sortOrder);

      this.books.set(await this.getBooks.execute());

      this.first.set(this.getBooks.first);
      this.totalRecords.set(this.getBooks.itemCount);
    } catch(err: any) {
        this.messageService.add({ severity: 'danger', summary: 'Data Table Error', detail: err.error.message, life: 30000 });
    } finally {
      this.loading.set(false);
      this.loadingMessage.set('');
    }
  }

  confirmDeleteBook(evt: PointerEvent, book: Book) {
    this.confirmationService.confirm({
      target: evt.target as EventTarget,
      header: 'Deleting Book',
      message: `Are you sure you want to delete \'${book.title}\'?`,
      rejectLabel: 'Cancel',
      rejectButtonProps: {
        label: 'Cancel',
        severity: 'secondary',
        outlined: true
      },
      acceptLabel: 'Delete',
      acceptButtonProps: {
        label: 'Delete',
        serverity: 'danger'
      },
      accept: async () => {
        try {
          this.loadingMessage.set('Deleting book. Please wait.');
          this.loading.set(true);
          await this.deleteBook.execute(book.id);
          this.getBooks.clearFilters();
          this.eventEmitterService.emitStateChangedEvent();
          this.getBooks.pageNumber = 1;
          this.books.set(await this.getBooks.execute());
          this.totalRecords.set(this.getBooks.itemCount);
          this.messageService.add({ severity: 'success', summary: 'Book Deleted', detail: this.deleteBook.successMessage, life: 30000 });
        } catch(err: any) {
          this.messageService.add({ severity: 'danger', summary: 'Book Deletion Error', detail: err.error.message, life: 30000 });
        } finally {
          this.loading.set(false);
          this.loadingMessage.set('');
        }
      },
      reject: () => {
        this.messageService.add({ severity: 'info', summary: 'Book Deleteion Cancelled', detail: `The deletion of book \'${book.title}\' was cancelled.`, life: 30000 });
      }
    })
  }

  startBookUpdate(book: Book) {
    this.bookToUpdate.set(book)
    this.updateModel.set({ genre: book.genre, price: book.price, stock: book.stock });
    this.updateDialogVisible.set(true);
  }

  endBookUpdate() {
    this.bookToUpdate.set(null);
    this.updateModel.set({ genre: null, price: null, stock: null });
    this.updateDialogVisible.set(false);
      this.updateForm().reset();
  }

  async submit(evt: SubmitEvent) {
    evt.preventDefault();
    try
    {
      this.loadingMessage.set('Updating book. Please wait.');
      this.loading.set(true);
      await this.updateBook.execute(this.bookToUpdate()?.id!, this.updateForm().value());
      this.updateDialogVisible.set(false);
      this.getBooks.clearFilters();
      this.eventEmitterService.emitStateChangedEvent();
      this.books.set(await this.getBooks.execute());
      this.totalRecords.set(this.getBooks.itemCount);
      this.messageService.add({ severity: 'success', summary: 'Book Updated', detail: this.updateBook.successMessage, life: 30000 });
    } catch (err: any) {
      this.messageService.add({ severity: 'danger', summary: 'Book Update Error', detail: err.error.message, life: 30000 });
    } finally {
      this.loading.set(false);
      this.loadingMessage.set('');
    }
  }

  get price() {
    return this.updateForm.price();
  }

  get genre() {
    return this.updateForm.genre();
  }
}
