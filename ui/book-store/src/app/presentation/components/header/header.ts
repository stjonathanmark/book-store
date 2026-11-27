import { Component, inject, OnInit, signal } from '@angular/core';
import { SelectChangeEvent, SelectModule } from 'primeng/select';
import { GetGenreOptionsUseCase } from '../../../application/use-cases/get-genre-options-use-case';
import { Option } from '../../../domain/entities/option';
import { fromEvent } from 'rxjs';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-header',
  imports: [SelectModule, FormsModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header implements OnInit {
  getGenreOptions = inject(GetGenreOptionsUseCase);
  genreOptions = signal(new Array<Option>);

  selectedValue: any;

  async ngOnInit() {
    this.addOnStateChangedEventHandler();
    await this.getOptions();
  }

  addOnStateChangedEventHandler() {
    fromEvent(window, 'onStateChanged').subscribe(async (evt) => {
      await this.getOptions();
    });
  }

  async getOptions() {
    this.selectedValue = -1;
    this.genreOptions.set(await this.getGenreOptions.execute());
  }

  onGenreChange(evt: SelectChangeEvent) {
    var event = new CustomEvent<string>("onGenreChange", { detail: evt.value });
    dispatchEvent(event);
  }
}
