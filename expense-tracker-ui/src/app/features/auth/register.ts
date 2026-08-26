import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { ApiError } from '../../shared/models/auth.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private fb = inject(FormBuilder);

  loading = signal(false);
  errorMessage = signal<string | null>(null);
  fieldErrors = signal<Record<string, string[]>>({});

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);
    this.fieldErrors.set({});

    const { firstName, lastName, email, password } = this.form.value;

    this.authService
      .register({ firstName: firstName!, lastName: lastName!, email: email! }, password!)
      .subscribe({
        next: () => {
          this.authService.login({ email: email!, password: password! }).subscribe({
            next: () => this.router.navigate(['/dashboard']),
            error: () => this.router.navigate(['/login'])
          });
        },
        error: (err: HttpErrorResponse) => {
          this.loading.set(false);
          const body = err.error as ApiError;

          if (body?.errors && Object.keys(body.errors).length > 0) {
            this.fieldErrors.set(body.errors);
            this.errorMessage.set(body.errorMessage ?? 'Registration failed. Please check the errors below.');
          } else if (body?.errorMessage) {
            this.errorMessage.set(body.errorMessage);
          } else {
            this.errorMessage.set('Registration failed. Please try again.');
          }
        }
      });
  }

  getFieldError(field: string): string | null {
    const errors = this.fieldErrors()[field];
    return errors?.length ? errors[0] : null;
  }
}
