import 'zone.js'; 
import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { BrowserAnimationsModule, provideAnimations } from '@angular/platform-browser/animations';
import { provideToastr, ToastrModule } from 'ngx-toastr';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AppComponent } from './app/app';
import { ROUTES } from './app/app.routes';
import { tokenInterceptor } from './app/jwt.interceptor';

bootstrapApplication(AppComponent, {
  providers: [provideHttpClient(withInterceptors([tokenInterceptor]),withFetch()) ,provideRouter(ROUTES) , provideAnimations(), provideToastr()],
 
});