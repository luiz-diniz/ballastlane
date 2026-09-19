import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import {
  GENRES,
  GENRE_LABELS,
  Genre,
  READING_STATUSES,
  READING_STATUS_LABELS,
  ReadingStatus,
} from '../../../core/models/book.model';
import { apiErrorMessage } from '../../../core/services/api-error';
import { BookService } from '../../../core/services/book.service';

const TITLE_MAX_LENGTH = 200;
const AUTHOR_MAX_LENGTH = 150;

@Component({
  selector: 'app-book-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './book-form.html',
  styleUrl: './book-form.scss',
})
export class BookForm implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly bookService = inject(BookService);
  private readonly router = inject(Router);

  readonly id = input<string | undefined>();

  protected readonly genres = GENRES;
  protected readonly genreLabels = GENRE_LABELS;
  protected readonly statuses = READING_STATUSES;
  protected readonly statusLabels = READING_STATUS_LABELS;

  protected readonly bookId = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly submitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(TITLE_MAX_LENGTH)]],
    author: ['', [Validators.required, Validators.maxLength(AUTHOR_MAX_LENGTH)]],
    genre: ['Unknown' as Genre, [Validators.required]],
    status: ['WantToRead' as ReadingStatus, [Validators.required]],
  });

  ngOnInit(): void {
    const routeId = Number(this.id());

    if (Number.isInteger(routeId) && routeId > 0) {
      this.bookId.set(routeId);
      this.loadBook(routeId);
    }
  }

  protected get isEditing(): boolean {
    return this.bookId() !== null;
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);

    const values = this.form.getRawValue();
    const id = this.bookId();

    const request$: Observable<unknown> =
      id === null ? this.bookService.create(values) : this.bookService.update({ id, ...values });

    request$.subscribe({
      next: () => void this.router.navigate(['/books']),
      error: (error: unknown) => {
        this.errorMessage.set(apiErrorMessage(error, 'Could not save this book.'));
        this.submitting.set(false);
      },
    });
  }

  protected invalid(control: 'title' | 'author'): boolean {
    const field = this.form.controls[control];

    return field.invalid && (field.dirty || field.touched);
  }

  private loadBook(id: number): void {
    this.loading.set(true);

    this.bookService.getById(id).subscribe({
      next: (book) => {
        this.form.setValue({
          title: book.title,
          author: book.author,
          genre: book.genre,
          status: book.status,
        });
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(apiErrorMessage(error, 'This book is not in your library.'));
        this.loading.set(false);
      },
    });
  }
}
