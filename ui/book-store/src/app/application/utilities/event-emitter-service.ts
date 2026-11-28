import { Injectable } from "@angular/core";

@Injectable({
    providedIn: 'root'
})
export class EventEmitterService {
    emitEvent<TEventDetail>(eventName: string, eventDetail: TEventDetail) {
    var event = new CustomEvent<TEventDetail>(eventName, { detail: eventDetail } );
    dispatchEvent(event);
  }

  emitStateChangedEvent() {
    this.emitEvent<null>("onStateChanged", null);
  }
}