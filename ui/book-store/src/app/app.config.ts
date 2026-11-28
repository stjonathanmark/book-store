import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { BOOK_SERVICE_TOKEN } from './application/ports/book-service';
import { BookHttpService } from './infrastructure/adapters/book-http-service';
import { providePrimeNG } from 'primeng/config';
import { ConfirmationService, MessageService } from 'primeng/api';
import { CATALOG_SERVICE_TOKEN } from './application/ports/catalog-service';
import { CatalogHttpService } from './infrastructure/adapters/catalog-http-service';
import Aura from '@primeuix/themes/aura';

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
    { provide: BOOK_SERVICE_TOKEN, useClass: BookHttpService },
    { provide: CATALOG_SERVICE_TOKEN, useClass: CatalogHttpService }
  ]
};

