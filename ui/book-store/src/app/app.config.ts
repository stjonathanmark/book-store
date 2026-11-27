import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { BOOK_SERVICE_TOKEN } from './application/ports/book-service';
import { BookHttpService } from './infrustructure/adapters/book-http-service';
import { providePrimeNG } from 'primeng/config';
import Aura from '@primeuix/themes/aura';
import { ConfirmationService, MessageService } from 'primeng/api';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    providePrimeNG ({
      theme: {
        preset: Aura
      }
    }),
    ConfirmationService,
    MessageService,
    { provide: BOOK_SERVICE_TOKEN, useClass: BookHttpService }
  ]
};

