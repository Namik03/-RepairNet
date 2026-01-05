import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Signup } from './components/signup/signup';
import { RequestsListComponent } from './components/requests/requests-list/requests-list';

export const routes: Routes = [
    {path:'login', component: Login},
    {path:'signup', component: Signup},
    {path:'request-list', component: RequestsListComponent},

];
