import { Component, computed, input } from '@angular/core';
// Password strength meter: <app-password-strength [password]="form.value.password" />
@Component({
  selector: 'app-password-strength',
  template: `
    @if (password()) {
      <div class="progress mt-1" style="height: 6px" role="progressbar" [attr.aria
valuenow]="score()" aria-valuemin="0" aria-valuemax="5">
        <div class="progress-bar" [class]="level().css" [style.width.%]="score() * 20"></div>
      </div>
      <small class="text-muted">Password strength: {{ level().label }}</small>
    }
  `,
})
export class PasswordStrength {
  password = input<string | null | undefined>('');
  // One point for each rule the password satisfies (0 - 5).
  score = computed(() => {
    const p = this.password() ?? '';
    let points = 0;
    if (p.length >= 8) points++;
    if (p.length >= 12) points++;
    if (/[a-z]/.test(p) && /[A-Z]/.test(p)) points++;
if (/\d/.test(p)) points++;
if (/[^A-Za-z0-9]/.test(p)) points++;
return points;
});
level = computed(() => {
const s = this.score();
if (s <= 2) return { label: 'Weak', css: 'bg-danger' };
if (s <= 3) return { label: 'Medium', css: 'bg-warning' };
return { label: 'Strong', css: 'bg-success' };
});
}