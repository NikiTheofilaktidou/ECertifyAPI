import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { Courses } from './components/courses/courses';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'about', loadComponent: () => import('./components/about/about.component').then((m) => m.AboutComponent) },
  { path: 'contact-us', loadComponent: () => import('./components/contact-us/contact-us.component').then((m) => m.ContactUsComponent) },
  { path: 'data-binding', loadComponent: () => import('./components/data-bindings/data-bindings').then((m) => m.DataBindings) }, //lazy loading for data-bindings component
  { path: 'courses', component: Courses },
  { path: '**', redirectTo: 'home' }
];
