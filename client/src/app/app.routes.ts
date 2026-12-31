import { Routes } from '@angular/router';
import { Home } from './buyer/pages/home/home';
import { NotFound } from './shared/not-found/not-found';
import { EventsList } from './buyer/pages/events-list/events-list';
import { SeatMap } from './buyer/pages/seat-map/seat-map';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'events', component: EventsList },
  { path: 'events', component: EventsList },
  { path: 'events/:id', component: SeatMap },
  { path: '**', component: NotFound },

];
