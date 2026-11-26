import { Component, inject, OnInit, signal } from '@angular/core';
import { SelectChangeEvent, SelectModule } from 'primeng/select';
import { GetGenreOptionsUseCase } from '../../../application/use-cases/get-genre-options-use-case';
import { Option } from '../../../domain/entities/option';

@Component({
  selector: 'app-header',
  imports: [SelectModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header implements OnInit {
  getGenreOptions = inject(GetGenreOptionsUseCase);
  genreOptions = signal(new Array<Option>);

  async ngOnInit() {
    const options = await this.getGenreOptions.execute();
    this.genreOptions.set(options)
  }

  onGenreChange(evt: SelectChangeEvent) {
    var event = new CustomEvent<string>("onGenreChange", { detail: evt.value });
    dispatchEvent(event);
  }
}
