import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Signup } from './components/signup/signup';
import { RequestsListComponent } from './components/requests/requests-list/requests-list';
import { HomeComponent } from './components/home/home';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  { path: 'request-list', component: RequestsListComponent },

  { path: '**', redirectTo: '' }
];
