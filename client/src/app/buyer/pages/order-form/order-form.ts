import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { OrderDraftService } from '../../../core/services/order-draft-service';
import { OrderService } from '../../../core/services/order-service';

@Component({
  selector: 'app-order-form',
  imports: [CommonModule, RouterLink, ReactiveFormsModule],
  templateUrl: './order-form.html',
  styleUrl: './order-form.css',
})
export class OrderForm implements OnInit {
  eventId = 0;
  sending = signal(false);
  serverError = signal('');

  form = new FormGroup({
    fullName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(50)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email, Validators.maxLength(100)],
    }),
    phone: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/^0\d{8,9}$/)],
    }),
    needsAccessibility: new FormControl(false, { nonNullable: true }),
    termsAccepted: new FormControl(false, {
      nonNullable: true,
      validators: [Validators.requiredTrue],
    }),
  });

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    public draft: OrderDraftService,
    private orderService: OrderService,
  ) { }

  ngOnInit() {
    this.eventId = Number(this.route.snapshot.paramMap.get('id'));

    // אין מושבים (למשל אחרי רענון): חוזרים למפה
    if (this.draft.eventId !== this.eventId || this.draft.seats.length === 0) {
      this.router.navigate(['/events', this.eventId]);
      return;
    }

    // הסימון מהמפה עובר לטופס
    this.form.controls.needsAccessibility.setValue(this.draft.needsAccessibility);

    // נבחר מושב נגישות: התיבה הופכת לחובה
    if (this.draft.seats.some(s => s.isAccessible)) {
      this.form.controls.needsAccessibility.addValidators(Validators.requiredTrue);
      this.form.controls.needsAccessibility.updateValueAndValidity();
    }
  }

  // האם להציג הודעת שגיאה מסוימת ליד שדה
  showError(field: string, error: string): boolean {
    const control = this.form.get(field);
    return !!control && control.touched && control.hasError(error);
  }
  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.sending.set(true);
    this.serverError.set('');

    this.orderService.create({
      eventId: this.eventId,
      ...this.form.getRawValue(),
      seatIds: this.draft.seats.map(s => s.seatId),
    }).subscribe({
      next: order => {
        this.draft.start(0);   // מרוקנים את הסל
        this.router.navigate(['/orders', order.orderNumber, 'confirmation']);
      },
      error: err => {
        this.sending.set(false);

        if (err.status === 409) {
          this.draft.message = 'אחד המושבים שבחרת נתפס בינתיים. אפשר לבחור מושב אחר.';
          this.router.navigate(['/events', this.eventId]);
          return;
        }
        this.serverError.set(err.error?.message ?? 'ההזמנה לא נשלחה. נסי שוב מאוחר יותר.');
      },
    });
  }
}