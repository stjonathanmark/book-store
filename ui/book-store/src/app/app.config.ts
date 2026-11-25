import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { BOOK_SERVICE_TOKEN } from './application/ports/book-service';
import { BookHttpService } from './infrustructure/adapters/book-http-service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    { provide: BOOK_SERVICE_TOKEN, useClass: BookHttpService }
  ]
};

