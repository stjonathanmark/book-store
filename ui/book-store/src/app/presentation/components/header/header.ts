import { Component, OnInit, signal } from '@angular/core';
import { SelectChangeEvent, SelectModule } from 'primeng/select';

@Component({
  selector: 'app-header',
  imports: [SelectModule],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header implements OnInit {
  values = signal(new Array<{ name: string, code: string }>);

  ngOnInit() {
    this.values.set([
      { name: 'Value 1', code: 'Value One' },
      { name: 'Value 2', code: "Value Two" }
    ]);
  }

  onGenreChange(evt: SelectChangeEvent) {
    var event = new CustomEvent<string>("onGenreChange", { detail: evt.value });
    dispatchEvent(event);
  }
}
