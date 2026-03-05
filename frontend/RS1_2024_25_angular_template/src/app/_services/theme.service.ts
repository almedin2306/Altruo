import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly STORAGE_KEY = 'volunteer_theme';

  private _isDark = new BehaviorSubject<boolean>(
    localStorage.getItem(this.STORAGE_KEY) === 'dark'
  );

  isDark$ = this._isDark.asObservable();

  get isDark(): boolean {
    return this._isDark.value;
  }

  toggle(): void {
    this.setDark(!this._isDark.value);
  }

  setDark(dark: boolean): void {
    this._isDark.next(dark);
    localStorage.setItem(this.STORAGE_KEY, dark ? 'dark' : 'light');
  }
}
