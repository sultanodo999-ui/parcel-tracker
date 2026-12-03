import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ParcelApi, describeError } from '../parcel-api';
import { PARCEL_STATUSES, ParcelRequest, ParcelStatus, STATUS_LABELS, TRACKING_NUMBER_PATTERN } from '../parcel.model';

@Component({
  selector: 'app-parcel-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './parcel-form.html',
  styleUrl: './parcel-form.scss',
})
export class ParcelForm implements OnInit {
  private readonly api = inject(ParcelApi);
  private readonly router = inject(Router);

  readonly id = input<string>();

  protected readonly statuses = PARCEL_STATUSES;
  protected readonly statusLabels = STATUS_LABELS;
  protected readonly isEdit = computed(() => this.id() !== undefined);
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    trackingNumber: ['', [Validators.required, Validators.pattern(TRACKING_NUMBER_PATTERN)]],
    senderName: ['', [Validators.required, Validators.maxLength(200)]],
    recipientName: ['', [Validators.required, Validators.maxLength(200)]],
    recipientAddress: ['', [Validators.required, Validators.maxLength(500)]],
    weightKg: [1, [Validators.required, Validators.min(0.001), Validators.max(1000)]],
    status: ['Accepted' as ParcelStatus, Validators.required],
  });

  constructor() {
    const tracking = this.form.controls.trackingNumber;
    tracking.valueChanges.pipe(takeUntilDestroyed()).subscribe((value) => {
      const normalized = value.trim().toUpperCase();
      if (normalized !== value) {
        tracking.setValue(normalized, { emitEvent: false });
      }
    });
  }

  ngOnInit(): void {
    const id = this.parcelId();
    if (id === null) {
      return;
    }

    this.loading.set(true);
    this.api.get(id).subscribe({
      next: (parcel) => {
        this.form.setValue({
          trackingNumber: parcel.trackingNumber,
          senderName: parcel.senderName,
          recipientName: parcel.recipientName,
          recipientAddress: parcel.recipientAddress,
          weightKg: parcel.weightKg,
          status: parcel.status,
        });
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(describeError(err, 'Посылка не найдена'));
        this.loading.set(false);
      },
    });
  }

  protected invalid(name: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[name];
    return control.invalid && (control.touched || control.dirty);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: ParcelRequest = this.form.getRawValue();
    const id = this.parcelId();
    const save$ = id === null ? this.api.create(request) : this.api.update(id, request);

    this.saving.set(true);
    this.error.set(null);
    save$.subscribe({
      next: () => this.router.navigate(['/parcels']),
      error: (err) => {
        this.error.set(describeError(err, 'Не удалось сохранить посылку'));
        this.saving.set(false);
      },
    });
  }

  private parcelId(): number | null {
    const id = Number(this.id());
    return Number.isInteger(id) && id > 0 ? id : null;
  }
}
