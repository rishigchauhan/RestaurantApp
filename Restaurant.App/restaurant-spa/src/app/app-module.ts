import { NgModule, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { BrowserModule, provideClientHydration, withEventReplay } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http'; // ⬅️ add
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { authInterceptor } from './core/http/auth-interceptor';
import { errorInterceptor } from './core/http/error-interceptor';

// ⬇️ functional interceptors (files नीचे दिए हैं)
// import { authInterceptor } from './core/http/auth.interceptor';
// import { errorInterceptor } from './core/http/error.interceptor';

@NgModule({
  declarations: [App],
  imports: [BrowserModule, AppRoutingModule],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZonelessChangeDetection(),                      // zoneless CD (official API) :contentReference[oaicite:1]{index=1}
    provideClientHydration(withEventReplay()),             // SSR hydration + event replay :contentReference[oaicite:2]{index=2}
    provideHttpClient(                                     // HttpClient via providers API (recommended) :contentReference[oaicite:3]{index=3}
      withInterceptors([authInterceptor, errorInterceptor])
    ),
  ],
  bootstrap: [App]
})
export class AppModule {}
