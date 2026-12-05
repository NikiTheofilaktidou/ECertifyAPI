import { Routes } from '@angular/router';
import { AboutComponent } from './components/about/about.component';
import { ContactUsComponent } from './components/contact-us/contact-us.component';
import { Home } from './components/home/home';
import { DataBindings } from './components/data-bindings/data-bindings';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'about', loadComponent: () => import('./components/about/about.component').then((m) => m.AboutComponent) },
  { path: 'contact-us', loadComponent: () => import('./components/contact-us/contact-us.component').then((m) => m.ContactUsComponent) },
  { path: 'data-binding', loadComponent: () => import('./components/data-bindings/data-bindings').then((m) => m.DataBindings) }, //lazy loading for data-bindings component
  { path: '**', redirectTo: 'home' }
];
