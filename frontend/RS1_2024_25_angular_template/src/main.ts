import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';
import { AppModule } from './app/app.module';

platformBrowserDynamic().bootstrapModule(AppModule, {
  ngZoneEventCoalescing: true
}).catch(err => {
  // Critical bootstrap failure — nothing else is available at this point
  document.body.innerHTML = '<h1 style="text-align:center;margin-top:20vh;font-family:sans-serif;">Aplikacija se nije mogla pokrenuti. Molimo osvježite stranicu.</h1>';
});

