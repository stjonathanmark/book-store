import { Component, inject, OnInit, signal } from '@angular/core';
import { OpenLibraryBook } from '../../../domain/entities/open-library-book';
import { DataViewLazyLoadEvent, DataViewModule } from 'primeng/dataview';
import { SelectModule } from 'primeng/select';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { Option } from '../../../domain/entities/option';
import { IftaLabelModule } from 'primeng/iftalabel';
import { SearchCatalogUseCase } from '../../../application/use-cases/search-catalog-use-case';
import { SearchCatalogData } from '../../../application/dto/search-catalog-data';
import { form, FormField, min, required } from '@angular/forms/signals';
import { MessageService } from 'primeng/api';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MessageModule } from 'primeng/message';
import { DialogModule } from 'primeng/dialog';
import { ManagedBookData } from '../../../application/dto/managed-book-data';
import { CreateBookUseCase } from '../../../application/use-cases/create-book-use-case';
import { InputNumberModule } from 'primeng/inputnumber';
import { GetBooksUseCase } from '../../../application/use-cases/get-books-use-case';
import { EventEmitterService } from '../../../application/utilities/event-emitter-service';

@Component({
  selector: 'app-catalog',
  imports: [CommonModule, DataViewModule, SelectModule, InputTextModule, InputNumberModule, ButtonModule, IftaLabelModule, FormField, MessageModule, FormsModule, DialogModule],
  templateUrl: './catalog.html',
  styleUrl: './catalog.css',
})
export class Catalog implements OnInit  {
  private searchCatalog = inject(SearchCatalogUseCase);
  private createBook = inject(CreateBookUseCase);
  private getBooks = inject(GetBooksUseCase);
  private messageService = inject(MessageService);
  private eventEmitterService = inject(EventEmitterService);

  openLibraryBooks = signal(new Array<OpenLibraryBook>());
  searchByOptions = signal(new Array<Option>());

  loading = signal(false);
  loadingMessage = signal('');
  first = signal<number | undefined>(0);
  totalRecords = signal(0);
  
  searchModel = signal<SearchCatalogData>({ searchBy: '', searchTerm: '' });
  searchForm = form(this.searchModel, (s) => {
    required(s.searchBy, { message: 'Search by is required.'}),
    required(s.searchTerm, { message: 'Search term is required.'})
  });

  bookToAdd = signal<OpenLibraryBook | null>(null);
  createBookGenreOptions = signal<Array<Option>>([]);
  createModel = signal<ManagedBookData>({ genre: null, price: null, stock: null });
  createDialogVisible = signal(false);
  createForm = form(this.createModel, (s) => {
    required(s.genre, { message: 'Genre is required.'});
    required(s.price, { message: 'Price is required.' });
    min(s.price, 0.01, { message: 'Price must be $0.01 or higher.'});
  });

  ngOnInit() {
    this.searchByOptions.set(this.searchCatalog.getSearcyByOptions());
    this.createBookGenreOptions.set(this.createBook.getGenreOptions());
  }

  async submit(evt: SubmitEvent) {
    evt.preventDefault();

    this.loadingMessage.set('Searching Catalog Books. Please wait.');
    this.loading.set(true);

    try
    {
      this.searchCatalog.searchBy = this.searchBy.value();
      this.searchCatalog.searchTerm = this.searchTerm.value();
      this.searchCatalog.pageNumber = 1;
      this.first.set(0);
      this.openLibraryBooks.set(await this.searchCatalog.execute());
      this.totalRecords.set(this.searchCatalog.itemCount);
    } catch(err: any) {
      this.messageService.add({ severity: 'error', summary: 'Search Catalog Error', detail: err.error.message, life: 30000 });
    } finally {
      this.loading.set(false);
      this.loadingMessage.set('');
    }
  }

  async lazyLoad(evt: DataViewLazyLoadEvent) {
    window.scrollTo({ top: 0, left: 0, behavior: "instant" });
    this.loadingMessage.set('Paging Catalog Books. Please wait.');
    this.loading.set(true);

    try {
      this.searchCatalog.setupPaging(evt.first, evt.rows);
      this.openLibraryBooks.set(await this.searchCatalog.execute());
      this.first.set(this.searchCatalog.first);
      this.totalRecords.set(this.searchCatalog.itemCount);
    } catch(err: any) {
      this.messageService.add({ severity: 'error', summary: 'Paging Catalog Error', detail: err.error.message, life: 30000 });
    } finally {
      this.loading.set(false);
      this.loadingMessage.set('');
    }
  }

  startBookCreation(book: OpenLibraryBook) {
    this.bookToAdd.set(book)
    this.createForm().reset();
    this.createDialogVisible.set(true);
  }
  
  endBookCreation() {
    this.bookToAdd.set(null);
    this.createModel.set({ genre: null, price: null, stock: null });
    this.createDialogVisible.set(false);
    this.createForm().reset();
  }

  async submitCreateForm(evt: SubmitEvent) {
    evt.preventDefault();

    this.loadingMessage.set('Adding new book to store. Please wait.');
    this.loading.set(true);

    try{
      await this.createBook.execute(this.bookToAdd()!, this.createForm().value());
      this.endBookCreation();
      this.openLibraryBooks.set(await this.searchCatalog.execute());
      this.messageService.add({ severity: 'success', summary: 'Added Book To Store', detail: this.createBook.successMessage, life: 30000 });
      this.getBooks.clearFilters();
      this.eventEmitterService.emitStateChangedEvent();
    } catch (err: any) {
      this.messageService.add({ severity: 'error', summary: 'Adding Book Error', detail: err.error.message, life: 30000 });
      this.createDialogVisible.set(false);
    } finally {
      this.loading.set(false);
      this.loadingMessage.set('');
    }
  }

  get searchBy() {
    return this.searchForm.searchBy();
  }

  get searchTerm() {
    return this.searchForm.searchTerm();
  }

  get isbn() {
    if (this.bookToAdd() && this.bookToAdd()!.isbn && this.bookToAdd()!.isbn.length)
      return this.bookToAdd()?.isbn[0]

    return 'No ISBN Found';
  }

  get genre() {
    return this.createForm.genre();
  }

  get price() {
    return this.createForm.price();
  }

  get stock() {
    return this.createForm.stock();
  }
}
