import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { LoginComponent } from './app/login';
import { AppComponent } from './app/app';
//const bootstrap = () => bootstrapApplication(App, config);

export default  function() {return bootstrapApplication(AppComponent, appConfig)};
