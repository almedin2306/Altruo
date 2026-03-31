import { Injectable, isDevMode } from '@angular/core';
import { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';

/**
 * NotificationService
 * ────────────────────────────────────────────────────────────────────
 * Centralized service for all user-facing notifications (success, error,
 * warning, info) AND optional developer-mode console logging.
 *
 * WHY:
 *   1. Every API error should give the user visible feedback (not just
 *      log to the console which users never see).
 *   2. A single place controls styling, duration, position, and logging
 *      behavior — no scattered MatSnackBar.open() calls with inconsistent
 *      configs across 15+ components.
 *   3. In production, console output is suppressed. In development, it
 *      is preserved for debugging — toggled via Angular's `isDevMode()`.
 *
 * USAGE:
 *   constructor(private notify: NotificationService) {}
 *
 *   this.notify.success('Profile saved!');
 *   this.notify.error('Failed to load data.');
 *   this.notify.warn('Session expires soon.');
 *   this.notify.info('3 new events available.');
 *
 *   // Dev-only console logging (no UI):
 *   this.notify.devLog('Debug payload:', someObj);
 *   this.notify.devWarn('Unexpected state');
 *   this.notify.devError('API returned 500', err);
 */
@Injectable({ providedIn: 'root' })
export class NotificationService {

  private readonly defaultDuration = 4000;
  private readonly position: MatSnackBarConfig['horizontalPosition'] = 'end';
  private readonly verticalPos: MatSnackBarConfig['verticalPosition'] = 'bottom';

  /** Cache the result once at service creation — isDevMode() is stable after bootstrap */
  private readonly isDev = isDevMode();

  constructor(private snackBar: MatSnackBar) {}

  // ── User-facing notifications ──────────────────────────────────

  /** Green success toast */
  success(message: string, action: string = '✕'): void {
    this.show(message, action, ['snackbar-success']);
  }

  /** Red error toast */
  error(message: string, action: string = '✕'): void {
    this.show(message, action, ['snackbar-error']);
  }

  /** Orange/amber warning toast */
  warn(message: string, action: string = '✕'): void {
    this.show(message, action, ['snackbar-warn']);
  }

  /** Blue info toast */
  info(message: string, action: string = '✕'): void {
    this.show(message, action, ['snackbar-info']);
  }

  // ── Developer-only console logging ─────────────────────────────
  // These methods do nothing in production builds, keeping the
  // console clean while preserving debug output during development.

  devLog(...args: any[]): void {
    if (this.isDev) {
      console.log('[DEV]', ...args);
    }
  }

  devWarn(...args: any[]): void {
    if (this.isDev) {
      console.warn('[DEV]', ...args);
    }
  }

  devError(...args: any[]): void {
    if (this.isDev) {
      console.error('[DEV]', ...args);
    }
  }

  // ── Private ────────────────────────────────────────────────────

  private show(message: string, action: string, panelClass: string[]): void {
    this.snackBar.open(message, action, {
      duration: this.defaultDuration,
      horizontalPosition: this.position,
      verticalPosition: this.verticalPos,
      panelClass,
    });
  }
}
