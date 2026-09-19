import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    title: 'Sign in',
    loadComponent: () => import('./features/auth/login/login').then((m) => m.Login),
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    title: 'Create account',
    loadComponent: () => import('./features/auth/register/register').then((m) => m.Register),
  },
  {
    path: 'books',
    canActivate: [authGuard],
    title: 'My library',
    loadComponent: () => import('./features/books/book-list/book-list').then((m) => m.BookList),
  },
  {
    path: 'books/new',
    canActivate: [authGuard],
    title: 'Add book',
    loadComponent: () => import('./features/books/book-form/book-form').then((m) => m.BookForm),
  },
  {
    path: 'books/:id/edit',
    canActivate: [authGuard],
    title: 'Edit book',
    loadComponent: () => import('./features/books/book-form/book-form').then((m) => m.BookForm),
  },
  { path: '', pathMatch: 'full', redirectTo: 'books' },
  { path: '**', redirectTo: 'books' },
];
