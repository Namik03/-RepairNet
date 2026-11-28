import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({ selector: 'app-login', standalone: true, imports: [CommonModule, ReactiveFormsModule, RouterLink], templateUrl: './login.html', styleUrl: './login.scss' })
export class Login {
  showPassword = false; loading = false; error = '';
  private readonly fb = inject(FormBuilder);
  readonly form = this.fb.nonNullable.group({ email: ['', [Validators.required, Validators.email]], password: ['', Validators.required] });
  constructor(private auth: AuthService, private router: Router, private route: ActivatedRoute, private cdr: ChangeDetectorRef) {}
  onSubmit(): void { if (this.form.invalid || this.loading) { this.form.markAllAsTouched(); return; } this.loading = true; this.error = ''; this.auth.login(this.form.getRawValue()).pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: user => { const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl'); void this.router.navigateByUrl(returnUrl?.startsWith('/') ? returnUrl : this.auth.dashboardUrl(user.role)); }, error: error => this.error = error.error?.detail ?? 'Sign in failed. Check your email and password.' }); }
}
