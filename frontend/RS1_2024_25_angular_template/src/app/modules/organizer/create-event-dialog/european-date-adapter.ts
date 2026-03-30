import { Injectable } from '@angular/core';
import { NativeDateAdapter, MatDateFormats } from '@angular/material/core';

/**
 * Custom DateAdapter for European date format (dd.MM.yyyy).
 *
 * Why this exists:
 *   The default NativeDateAdapter calls `new Date(value)` in its parse() method.
 *   JavaScript's Date constructor interprets "1.4.2026" as January 4th (US format)
 *   or returns Invalid Date — it NEVER interprets it as April 1st (European format).
 *   This caused all date parsing bugs: wrong validation, "in the past" errors, etc.
 *
 * What it overrides:
 *   - parse()  → splits on "." and reads as day.month.year
 *   - format() → outputs "dd.MM.yyyy" for input fields
 *   - getFirstDayOfWeek() → returns Monday (1) instead of Sunday (0)
 */
@Injectable()
export class EuropeanDateAdapter extends NativeDateAdapter {

  /**
   * Parse user input string into a Date object.
   * Accepts: "1.4.2026", "01.04.2026", "1.4.2026." (trailing dot)
   * Falls back to default parsing for other formats (e.g. ISO strings from patchValue).
   */
  override parse(value: any): Date | null {
    if (!value) return null;

    // If it's already a Date object, return it
    if (value instanceof Date) return value;

    if (typeof value === 'string') {
      const cleaned = value.trim().replace(/\.+$/, ''); // remove trailing dots
      const parts = cleaned.split('.');

      if (parts.length === 3) {
        const day = parseInt(parts[0], 10);
        const month = parseInt(parts[1], 10) - 1; // JS months are 0-indexed
        const year = parseInt(parts[2], 10);

        if (!isNaN(day) && !isNaN(month) && !isNaN(year) && year > 0) {
          const date = new Date(year, month, day);
          // Verify the date didn't roll over (e.g., Feb 30 → Mar 2)
          if (
            date.getFullYear() === year &&
            date.getMonth() === month &&
            date.getDate() === day
          ) {
            return date;
          }
        }
      }
    }

    // Fallback: let the default adapter try (handles ISO strings, Date objects, etc.)
    return super.parse(value);
  }

  /**
   * Format a Date object for display.
   * Uses dd.MM.yyyy for input fields, short month format for headers.
   */
  override format(date: Date, displayFormat: Object): string {
    if (displayFormat === 'input') {
      const day = date.getDate();
      const month = date.getMonth() + 1;
      const year = date.getFullYear();
      return `${this.pad(day)}.${this.pad(month)}.${year}`;
    }

    // For calendar header labels (month/year)
    if (displayFormat === 'monthYear') {
      return date.toLocaleDateString('bs-BA', { year: 'numeric', month: 'long' });
    }

    // Default: full date for accessibility
    return date.toLocaleDateString('bs-BA', {
      day: 'numeric',
      month: 'long',
      year: 'numeric',
    });
  }

  /** Monday = first day of the week in Europe */
  override getFirstDayOfWeek(): number {
    return 1;
  }

  /** Bosnian month names for the calendar header */
  override getMonthNames(style: 'long' | 'short' | 'narrow'): string[] {
    const months: Record<string, string[]> = {
      long: [
        'Januar', 'Februar', 'Mart', 'April', 'Maj', 'Juni',
        'Juli', 'August', 'Septembar', 'Oktobar', 'Novembar', 'Decembar',
      ],
      short: [
        'Jan', 'Feb', 'Mar', 'Apr', 'Maj', 'Jun',
        'Jul', 'Aug', 'Sep', 'Okt', 'Nov', 'Dec',
      ],
      narrow: ['J', 'F', 'M', 'A', 'M', 'J', 'J', 'A', 'S', 'O', 'N', 'D'],
    };
    return months[style];
  }

  /** Bosnian day-of-week names for the calendar grid */
  override getDayOfWeekNames(style: 'long' | 'short' | 'narrow'): string[] {
    const days: Record<string, string[]> = {
      long: ['Nedjelja', 'Ponedjeljak', 'Utorak', 'Srijeda', 'Četvrtak', 'Petak', 'Subota'],
      short: ['Ned', 'Pon', 'Uto', 'Sri', 'Čet', 'Pet', 'Sub'],
      narrow: ['N', 'P', 'U', 'S', 'Č', 'P', 'S'],
    };
    return days[style];
  }

  private pad(n: number): string {
    return n < 10 ? '0' + n : String(n);
  }
}

/**
 * Custom date format configuration for Angular Material datepicker.
 *
 * The 'input' string is used as the displayFormat parameter in format().
 * The other values are used for calendar headers and accessibility labels.
 */
export const EUROPEAN_DATE_FORMATS: MatDateFormats = {
  parse: {
    dateInput: 'input',
  },
  display: {
    dateInput: 'input',
    monthYearLabel: 'monthYear',
    dateA11yLabel: { year: 'numeric', month: 'long', day: 'numeric' },
    monthYearA11yLabel: { year: 'numeric', month: 'long' },
  },
};
