import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { Subject, catchError, map, merge, of, switchMap, tap } from 'rxjs';
import { ParcelApi, describeError } from '../parcel-api';
import { PARCEL_STATUSES, PagedResult, Parcel, ParcelQuery, ParcelStatus, STATUS_LABELS } from '../parcel.model';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-parcel-list',
  imports: [RouterLink, DatePipe, DecimalPipe],
  templateUrl: './parcel-list.html',
  styleUrl: './parcel-list.scss',
})
export class ParcelList {
  private readonly api = inject(ParcelApi);
  private readonly reload$ = new Subject<void>();

  protected readonly statuses = PARCEL_STATUSES;
  protected readonly statusLabels = STATUS_LABELS;

  protected readonly search = signal('');
  protected readonly status = signal<ParcelStatus | ''>('');
  protected readonly page = signal(1);

  protected readonly result = signal<PagedResult<Parcel> | null>(null);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly totalPages = computed(() => {
    const result = this.result();
    return result ? Math.max(1, Math.ceil(result.totalCount / result.pageSize)) : 1;
  });

  private readonly query = computed<ParcelQuery>(() => ({
    search: this.search(),
    status: this.status(),
    page: this.page(),
    pageSize: PAGE_SIZE,
  }));

  constructor() {
    merge(toObservable(this.query), this.reload$.pipe(map(() => this.query())))
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.error.set(null);
        }),
        switchMap((query) =>
          this.api.list(query).pipe(
            catchError((err) => {
              this.error.set(describeError(err, 'Не удалось загрузить посылки'));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((result) => {
        this.loading.set(false);
        if (result) {
          this.result.set(result);
        }
      });
  }

  protected applySearch(event: SubmitEvent, value: string): void {
    event.preventDefault();
    this.search.set(value);
    this.page.set(1);
  }

  protected applyStatus(value: string): void {
    this.status.set(value as ParcelStatus | '');
    this.page.set(1);
  }

  protected goToPage(page: number): void {
    this.page.set(Math.min(Math.max(page, 1), this.totalPages()));
  }

  protected remove(parcel: Parcel): void {
    if (!confirm(`Удалить посылку ${parcel.trackingNumber}?`)) {
      return;
    }

    this.api.delete(parcel.id).subscribe({
      next: () => {
        const isLastOnPage = this.result()?.items.length === 1 && this.page() > 1;
        if (isLastOnPage) {
          this.page.update((page) => page - 1);
        } else {
          this.reload$.next();
        }
      },
      error: (err) => this.error.set(describeError(err, 'Не удалось удалить посылку')),
    });
  }
}
