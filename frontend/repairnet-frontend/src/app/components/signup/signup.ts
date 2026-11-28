import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { RegistrationBuilding } from '../../models/auth.model';
import { AuthService } from '../../services/auth.service';

@Component({ selector: 'app-signup', standalone: true, imports: [CommonModule, ReactiveFormsModule, RouterLink], templateUrl: './signup.html', styleUrl: './signup.scss' })
export class Signup implements OnInit {
  buildings: RegistrationBuilding[] = []; loading = false; loadingOptions = true; error = ''; showPassword = false;
  private readonly fb = inject(FormBuilder);
  readonly form = this.fb.nonNullable.group({ firstName: ['', [Validators.required, Validators.minLength(2)]], lastName: ['', [Validators.required, Validators.minLength(2)]], email: ['', [Validators.required, Validators.email]], phoneNumber: [''], defaultBuildingId: [0, Validators.min(1)], unitId: [0, Validators.min(1)], password: ['', [Validators.required, Validators.minLength(8)]] });
  constructor(private auth: AuthService, private router: Router, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void { this.auth.registrationOptions().pipe(finalize(() => { this.loadingOptions = false; this.cdr.markForCheck(); })).subscribe({ next: data => this.buildings = data, error: () => this.error = 'Registration options could not be loaded.' }); }
  get units(): { id: number; name: string }[] { return this.buildings.find(b => b.id === this.form.controls.defaultBuildingId.value)?.units ?? []; }
  buildingChanged(): void { this.form.controls.unitId.setValue(0); }
  onSignup(): void { if (this.form.invalid || this.loading) { this.form.markAllAsTouched(); return; } this.loading = true; this.error = ''; this.auth.register(this.form.getRawValue()).pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: user => void this.router.navigateByUrl(this.auth.dashboardUrl(user.role)), error: error => this.error = error.error?.detail ?? error.error?.title ?? 'Registration failed. Review the form and try again.' }); }
}
