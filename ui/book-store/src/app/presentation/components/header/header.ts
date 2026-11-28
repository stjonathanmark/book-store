import { Component, inject, OnInit, signal } from '@angular/core';
import { SelectChangeEvent, SelectModule } from 'primeng/select';
import { GetGenreOptionsUseCase } from '../../../application/use-cases/get-genre-options-use-case';
import { Option } from '../../../domain/entities/option';
import { fromEvent } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { EventEmitterService } from '../../../application/utilities/event-emitter-service';

@Component({
  selector: 'app-header',
  imports: [SelectModule, FormsModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header implements OnInit {
  private getGenreOptions = inject(GetGenreOptionsUseCase);
  private eventEmitterService = inject(EventEmitterService);
  genreOptions = signal(new Array<Option>);

  selectedValue: any;

  async ngOnInit() {
    this.addOnStateChangedEventHandler();
    await this.getOptions();
  }

  addOnStateChangedEventHandler() {
    fromEvent(window, 'onStateChanged').subscribe(async (evt) => {
      await this.getOptions();
      if (this.selectedValue != -1)
        this.onGenreChange({ value: -1});
    });
  }

  async getOptions() {
    this.selectedValue = -1;
    this.genreOptions.set(await this.getGenreOptions.execute());
  }

  onGenreChange(evt: SelectChangeEvent) {
    this.eventEmitterService.emitEvent<any>("onGenreChange", evt.value);
  }
}
