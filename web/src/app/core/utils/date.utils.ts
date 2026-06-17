/** Helpers for working with ISO `yyyy-MM-dd` dates without timezone drift. */

export function toIsoDate(d: Date): string {
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}-${m}-${day}`;
}

export function todayIso(): string {
  return toIsoDate(new Date());
}

export function parseIso(s: string): Date {
  const [y, m, d] = s.split('-').map(Number);
  return new Date(y, m - 1, d);
}

export function addDays(s: string, days: number): string {
  const d = parseIso(s);
  d.setDate(d.getDate() + days);
  return toIsoDate(d);
}

export function daysBetween(a: string, b: string): number {
  const ms = parseIso(b).getTime() - parseIso(a).getTime();
  return Math.round(ms / 86_400_000);
}
