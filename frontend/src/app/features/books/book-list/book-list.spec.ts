import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Book } from '../../../core/models/book.model';
import { BookService } from '../../../core/services/book.service';
import { BookList } from './book-list';

describe('BookList', () => {
  const books: Book[] = [
    { id: 1, title: 'Dune', author: 'Frank Herbert', genre: 'ScienceFiction', status: 'Reading' },
    { id: 2, title: 'It', author: 'Stephen King', genre: 'Horror', status: 'Read' },
    { id: 3, title: 'Mistborn', author: 'Brandon Sanderson', genre: 'Fantasy', status: 'Read' },
    { id: 4, title: 'Dracula', author: 'Bram Stoker', genre: 'Horror', status: 'WantToRead' },
  ];

  const getAll = jasmine.createSpy('getAll');
  const remove = jasmine.createSpy('delete');

  let fixture: ComponentFixture<BookList>;
  let component: BookList;

  function titles(): string[] {
    return component['visibleBooks']().map((book) => book.title);
  }

  function create(): void {
    fixture = TestBed.createComponent(BookList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  }

  beforeEach(async () => {
    getAll.calls.reset();
    remove.calls.reset();
    getAll.and.returnValue(of(books));
    remove.and.returnValue(of(undefined));

    await TestBed.configureTestingModule({
      imports: [BookList],
      providers: [
        provideRouter([]),
        { provide: BookService, useValue: { getAll, delete: remove } },
      ],
    }).compileComponents();
  });

  it('loads the books as soon as it is created', () => {
    create();

    expect(getAll).toHaveBeenCalled();
    expect(component['books']()).toEqual(books);
    expect(component['loading']()).toBeFalse();
    expect(fixture.nativeElement.querySelectorAll('.book-card').length).toBe(4);
  });

  it('summarises the shelf', () => {
    create();

    expect(component['summary']()).toEqual({ total: 4, reading: 1, read: 2 });
  });

  it('shows an empty shelf message when there is no book', () => {
    getAll.and.returnValue(of([]));

    create();

    expect(fixture.nativeElement.querySelector('.library__placeholder-title').textContent).toContain(
      'Your shelf is empty',
    );
  });

  it('shows the api message when the books cannot be loaded', () => {
    getAll.and.returnValue(
      throwError(() => new HttpErrorResponse({ status: 0 })),
    );

    create();

    expect(component['errorMessage']()).toBe('Could not reach the server. Is the API running?');
    expect(component['loading']()).toBeFalse();
    expect(fixture.nativeElement.querySelector('.alert--error')).not.toBeNull();
  });

  it('filters by reading status', () => {
    create();

    component['statusFilter'].set('Read');

    expect(titles()).toEqual(['It', 'Mistborn']);

    component['statusFilter'].set('All');

    expect(titles().length).toBe(4);
  });

  it('searches by title and by author, ignoring case and surrounding spaces', () => {
    create();

    component['searchTerm'].set('  dune ');

    expect(titles()).toEqual(['Dune']);

    component['searchTerm'].set('STEPHEN');

    expect(titles()).toEqual(['It']);
  });

  it('combines the search with the status filter', () => {
    create();

    component['statusFilter'].set('Read');
    component['searchTerm'].set('sanderson');

    expect(titles()).toEqual(['Mistborn']);
  });

  it('tells the user when no book matches the filters', () => {
    create();

    component['searchTerm'].set('nothing matches this');
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.library__placeholder').textContent).toContain(
      'No book matches these filters.',
    );
  });

  it('removes a book once the user confirms', () => {
    spyOn(window, 'confirm').and.returnValue(true);

    create();

    component['remove'](books[0]);

    expect(remove).toHaveBeenCalledWith(1);
    expect(component['books']().map((book) => book.id)).toEqual([2, 3, 4]);
    expect(component['deletingId']()).toBeNull();
  });

  it('keeps the book when the user cancels the removal', () => {
    spyOn(window, 'confirm').and.returnValue(false);

    create();

    component['remove'](books[0]);

    expect(remove).not.toHaveBeenCalled();
    expect(component['books']().length).toBe(4);
  });

  it('keeps the book on the shelf when the removal fails', () => {
    spyOn(window, 'confirm').and.returnValue(true);
    remove.and.returnValue(
      throwError(() => new HttpErrorResponse({ status: 500, error: null })),
    );

    create();

    component['remove'](books[0]);

    expect(component['books']().length).toBe(4);
    expect(component['errorMessage']()).toBe('Could not remove this book.');
    expect(component['deletingId']()).toBeNull();
  });

  it('maps a reading status to its badge class', () => {
    create();

    expect(component['badgeClass']('Reading')).toBe('badge badge--reading');
    expect(component['badgeClass']('Read')).toBe('badge badge--read');
    expect(component['badgeClass']('WantToRead')).toBe('badge');
  });

  it('offers every reading status plus All as a filter', () => {
    create();

    expect(component['statusFilters']).toEqual(['All', 'WantToRead', 'Reading', 'Read']);
  });
});
