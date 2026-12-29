import { Routes } from '@angular/router';
import { Home } from './buyer/pages/home/home';
import { NotFound } from './shared/not-found/not-found';

export const routes: Routes = [
  { path: '', component: Home },
  // כאן נוסיף מסך בכל שלב
  { path: '**', component: NotFound },
];
