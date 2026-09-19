import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Book } from '../../../core/models/book.model';
import { BookService } from '../../../core/services/book.service';
import { BookForm } from './book-form';

describe('BookForm', () => {
  const dune: Book = {
    id: 5,
    title: 'Dune',
    author: 'Frank Herbert',
    genre: 'ScienceFiction',
    status: 'Reading',
  };

  const getById = jasmine.createSpy('getById');
  const create = jasmine.createSpy('create');
  const update = jasmine.createSpy('update');

  let fixture: ComponentFixture<BookForm>;
  let component: BookForm;
  let navigate: jasmine.Spy;

  function mount(id?: string): void {
    fixture = TestBed.createComponent(BookForm);
    component = fixture.componentInstance;
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);

    if (id !== undefined) {
      fixture.componentRef.setInput('id', id);
    }

    fixture.detectChanges();
  }

  beforeEach(async () => {
    getById.calls.reset();
    create.calls.reset();
    update.calls.reset();
    getById.and.returnValue(of(dune));
    create.and.returnValue(of(dune));
    update.and.returnValue(of(undefined));

    await TestBed.configureTestingModule({
      imports: [BookForm],
      providers: [
        provideRouter([]),
        { provide: BookService, useValue: { getById, create, update } },
      ],
    }).compileComponents();
  });

  describe('creating a book', () => {
    it('starts empty, with the neutral genre and status', () => {
      mount();

      expect(getById).not.toHaveBeenCalled();
      expect(component['isEditing']).toBeFalse();
      expect(component['form'].getRawValue()).toEqual({
        title: '',
        author: '',
        genre: 'Unknown',
        status: 'WantToRead',
      });
      expect(fixture.nativeElement.querySelector('.book-form__title').textContent).toContain(
        'Add book',
      );
    });

    it('does not call the api while the form is invalid', () => {
      mount();

      component['submit']();

      expect(create).not.toHaveBeenCalled();
      expect(component['form'].controls.title.touched).toBeTrue();
      expect(component['form'].controls.author.touched).toBeTrue();
    });

    it('rejects a title longer than 200 characters and an author longer than 150', () => {
      mount();

      component['form'].patchValue({ title: 'a'.repeat(201), author: 'b'.repeat(151) });

      expect(component['form'].controls.title.invalid).toBeTrue();
      expect(component['form'].controls.author.invalid).toBeTrue();
    });

    it('creates the book and goes back to the library', () => {
      mount();

      component['form'].setValue({
        title: 'Dune',
        author: 'Frank Herbert',
        genre: 'ScienceFiction',
        status: 'Reading',
      });

      component['submit']();

      expect(create).toHaveBeenCalledWith({
        title: 'Dune',
        author: 'Frank Herbert',
        genre: 'ScienceFiction',
        status: 'Reading',
      });
      expect(update).not.toHaveBeenCalled();
      expect(navigate).toHaveBeenCalledWith(['/books']);
    });

    it('shows the api message when saving fails', () => {
      create.and.returnValue(
        throwError(
          () => new HttpErrorResponse({ status: 400, error: { errors: { Title: ['Required.'] } } }),
        ),
      );

      mount();

      component['form'].patchValue({ title: 'Dune', author: 'Frank Herbert' });

      component['submit']();
      fixture.detectChanges();

      expect(component['errorMessage']()).toBe('Required.');
      expect(component['submitting']()).toBeFalse();
      expect(navigate).not.toHaveBeenCalled();
      expect(fixture.nativeElement.querySelector('.alert--error')).not.toBeNull();
    });

    it('ignores a second submit while one is in flight', () => {
      mount();

      component['form'].patchValue({ title: 'Dune', author: 'Frank Herbert' });
      component['submitting'].set(true);

      component['submit']();

      expect(create).not.toHaveBeenCalled();
    });
  });

  describe('editing a book', () => {
    it('loads the book of the route and fills the form', () => {
      mount('5');

      expect(getById).toHaveBeenCalledWith(5);
      expect(component['isEditing']).toBeTrue();
      expect(component['form'].getRawValue()).toEqual({
        title: 'Dune',
        author: 'Frank Herbert',
        genre: 'ScienceFiction',
        status: 'Reading',
      });
      expect(component['loading']()).toBeFalse();
      expect(fixture.nativeElement.querySelector('.book-form__title').textContent).toContain(
        'Edit book',
      );
    });

    it('sends the id along with the updated values', () => {
      mount('5');

      component['form'].patchValue({ status: 'Read' });

      component['submit']();

      expect(update).toHaveBeenCalledWith({
        id: 5,
        title: 'Dune',
        author: 'Frank Herbert',
        genre: 'ScienceFiction',
        status: 'Read',
      });
      expect(create).not.toHaveBeenCalled();
      expect(navigate).toHaveBeenCalledWith(['/books']);
    });

    it('shows a message when the book is not in the library', () => {
      getById.and.returnValue(
        throwError(() => new HttpErrorResponse({ status: 404, error: null })),
      );

      mount('5');

      expect(component['errorMessage']()).toBe('This book is not in your library.');
      expect(component['loading']()).toBeFalse();
    });

    for (const id of ['0', '-1', 'abc', '']) {
      it(`treats the route id "${id}" as a creation`, () => {
        mount(id);

        expect(getById).not.toHaveBeenCalled();
        expect(component['isEditing']).toBeFalse();
      });
    }
  });
});
