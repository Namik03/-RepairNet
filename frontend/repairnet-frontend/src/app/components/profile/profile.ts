import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { finalize } from 'rxjs';
import { UserProfile } from '../../models/auth.model';
import { AuthService } from '../../services/auth.service';

@Component({ selector: 'app-profile', standalone: true, imports: [CommonModule], templateUrl: './profile.html', styles: ['.facts{display:grid;grid-template-columns:repeat(2,1fr);gap:16px}.facts div{background:#f8fafc;padding:14px;border-radius:10px}.facts dt{font-size:.75rem;text-transform:uppercase;color:#64748b}.facts dd{margin:5px 0 0;font-weight:700}@media(max-width:650px){.facts{grid-template-columns:1fr}}'] })
export class ProfileComponent implements OnInit {
  profile?: UserProfile; loading = true; error = '';
  constructor(private auth: AuthService, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void { this.auth.profile().pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: profile => this.profile = profile, error: () => this.error = 'Profile information could not be loaded.' }); }
}
