import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { Book } from '../models/book.model';
import { BookService } from './book.service';

describe('BookService', () => {
  const baseUrl = `${environment.apiUrl}/books`;

  let service: BookService;
  let httpMock: HttpTestingController;

  const dune: Book = {
    id: 1,
    title: 'Dune',
    author: 'Frank Herbert',
    genre: 'ScienceFiction',
    status: 'Reading',
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(BookService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('gets every book of the signed in user', () => {
    let received: Book[] | undefined;

    service.getAll().subscribe((books) => (received = books));

    const request = httpMock.expectOne(baseUrl);

    expect(request.request.method).toBe('GET');

    request.flush([dune]);

    expect(received).toEqual([dune]);
  });

  it('gets a single book by id', () => {
    let received: Book | undefined;

    service.getById(1).subscribe((book) => (received = book));

    const request = httpMock.expectOne(`${baseUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush(dune);

    expect(received).toEqual(dune);
  });

  it('creates a book', () => {
    let received: Book | undefined;

    service
      .create({
        title: 'Dune',
        author: 'Frank Herbert',
        genre: 'ScienceFiction',
        status: 'Reading',
      })
      .subscribe((book) => (received = book));

    const request = httpMock.expectOne(baseUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      title: 'Dune',
      author: 'Frank Herbert',
      genre: 'ScienceFiction',
      status: 'Reading',
    });

    request.flush(dune);

    expect(received).toEqual(dune);
  });

  it('updates a book on the url of its id', () => {
    service.update({ ...dune, status: 'Read' }).subscribe();

    const request = httpMock.expectOne(`${baseUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ ...dune, status: 'Read' });

    request.flush(null);
  });

  it('deletes a book by id', () => {
    service.delete(1).subscribe();

    const request = httpMock.expectOne(`${baseUrl}/1`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);
  });

  it('surfaces the http failure to the caller', () => {
    let status: number | undefined;

    service.getAll().subscribe({ error: (error: { status: number }) => (status = error.status) });

    httpMock.expectOne(baseUrl).flush(null, { status: 500, statusText: 'Server Error' });

    expect(status).toBe(500);
  });
});
