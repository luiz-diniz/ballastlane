import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  Book,
  GENRE_LABELS,
  READING_STATUSES,
  READING_STATUS_LABELS,
  ReadingStatus,
} from '../../../core/models/book.model';
import { apiErrorMessage } from '../../../core/services/api-error';
import { BookService } from '../../../core/services/book.service';

type StatusFilter = ReadingStatus | 'All';

@Component({
  selector: 'app-book-list',
  imports: [RouterLink, FormsModule],
  templateUrl: './book-list.html',
  styleUrl: './book-list.scss',
})
export class BookList {
  private readonly bookService = inject(BookService);

  protected readonly genreLabels = GENRE_LABELS;
  protected readonly statusLabels = READING_STATUS_LABELS;
  protected readonly statusFilters: readonly StatusFilter[] = ['All', ...READING_STATUSES];

  protected readonly books = signal<Book[]>([]);
  protected readonly loading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly deletingId = signal<number | null>(null);

  protected readonly statusFilter = signal<StatusFilter>('All');
  protected readonly searchTerm = signal('');

  protected readonly visibleBooks = computed(() => {
    const status = this.statusFilter();
    const term = this.searchTerm().trim().toLowerCase();

    return this.books().filter((book) => {
      const matchesStatus = status === 'All' || book.status === status;
      const matchesTerm =
        term.length === 0 ||
        book.title.toLowerCase().includes(term) ||
        book.author.toLowerCase().includes(term);

      return matchesStatus && matchesTerm;
    });
  });

  protected readonly summary = computed(() => {
    const books = this.books();

    return {
      total: books.length,
      reading: books.filter((book) => book.status === 'Reading').length,
      read: books.filter((book) => book.status === 'Read').length,
    };
  });

  constructor() {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.bookService.getAll().subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(apiErrorMessage(error, 'Could not load your books.'));
        this.loading.set(false);
      },
    });
  }

  protected remove(book: Book): void {
    if (!confirm(`Remove "${book.title}" from your library?`)) {
      return;
    }

    this.deletingId.set(book.id);

    this.bookService.delete(book.id).subscribe({
      next: () => {
        this.books.update((books) => books.filter((candidate) => candidate.id !== book.id));
        this.deletingId.set(null);
      },
      error: (error: unknown) => {
        this.errorMessage.set(apiErrorMessage(error, 'Could not remove this book.'));
        this.deletingId.set(null);
      },
    });
  }

  protected badgeClass(status: ReadingStatus): string {
    if (status === 'Reading') {
      return 'badge badge--reading';
    }

    return status === 'Read' ? 'badge badge--read' : 'badge';
  }
}
