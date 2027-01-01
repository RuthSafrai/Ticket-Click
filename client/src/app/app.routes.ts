import { Routes } from '@angular/router';
import { Home } from './buyer/pages/home/home';
import { NotFound } from './shared/not-found/not-found';
import { EventsList } from './buyer/pages/events-list/events-list';
import { SeatMap } from './buyer/pages/seat-map/seat-map';
import { OrderForm } from './buyer/pages/order-form/order-form';
import { OrderConfirmation } from './buyer/pages/order-confirmation/order-confirmation';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'events', component: EventsList },
  { path: 'events', component: EventsList },
  { path: 'events/:id', component: SeatMap },
  { path: 'events/:id/order', component: OrderForm },
  { path: 'orders/:orderNumber/confirmation', component: OrderConfirmation },
  { path: '**', component: NotFound },

];
