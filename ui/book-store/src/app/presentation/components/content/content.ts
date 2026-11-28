import { Component } from '@angular/core';
import { BookDataTable } from '../book-data-table/book-data-table';
import { Catalog } from '../catalog/catalog';
import { TabsModule } from 'primeng/tabs';


@Component({
  selector: 'app-content',
  imports: [BookDataTable, TabsModule, Catalog],
  templateUrl: './content.html',
  styleUrl: './content.css',
})
export class Content {

}
