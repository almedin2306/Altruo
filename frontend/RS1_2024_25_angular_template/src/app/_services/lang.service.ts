import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { tap, catchError } from 'rxjs/operators';
import { NotificationService } from './notification.service';

export interface Language {
  code: string;
  label: string;
  flag: string;
}

@Injectable({ providedIn: 'root' })
export class LangService {
  private readonly STORAGE_KEY = 'volunteer_lang';
  private readonly BASE_PATH   = '/i18n/volunteer';

  readonly languages: Language[] = [
    { code: 'bs', label: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', label: 'English',  flag: '🇬🇧' },
    { code: 'de', label: 'Deutsch',  flag: '🇩🇪' },
  ];

  // Cache učitanih prijevoda  { 'bs': { nav: { home: 'Početna' }, ... } }
  private cache: Record<string, Record<string, any>> = {};

  private _current = new BehaviorSubject<string>(
    localStorage.getItem(this.STORAGE_KEY) ?? 'bs'
  );

  // Emituje cijeli objekt prijevoda za aktuelni jezik
  private _translations = new BehaviorSubject<Record<string, any>>({});

  current$      = this._current.asObservable();
  translations$ = this._translations.asObservable();

  get current(): string { return this._current.value; }

  constructor(
    private http: HttpClient,
    private notify: NotificationService,
  ) {
    this.load(this.current).subscribe();
  }

  use(code: string): void {
    if (this._current.value === code) return;
    localStorage.setItem(this.STORAGE_KEY, code);
    this._current.next(code);
    this.load(code).subscribe();
  }

  /** Vraća prevedeni string po dot-notation ključu, npr. 'nav.home' */
  instant(key: string): string {
    return this.resolve(key, this._translations.value) ?? key;
  }

  /** Učitava JSON za dati jezik (sa keširanjem) */
  private load(code: string): Observable<Record<string, any>> {
    if (this.cache[code]) {
      this._translations.next(this.cache[code]);
      return of(this.cache[code]);
    }

    return this.http.get<Record<string, any>>(`${this.BASE_PATH}/${code}.json`).pipe(
      tap(data => {
        this.cache[code] = data;
        this._translations.next(data);
      }),
      catchError(() => {
        this.notify.devWarn(`[LangService] Nije moguće učitati prijevod za: ${code}`);
        return of({});
      })
    );
  }

  /** Razrješava dot-notation ključ unutar objekta */
  private resolve(key: string, obj: Record<string, any>): string | undefined {
    return key.split('.').reduce((acc, part) =>
        acc && typeof acc === 'object' ? acc[part] : undefined,
      obj as any
    );
  }
}
