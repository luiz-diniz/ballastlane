export type Genre = 'Unknown' | 'Romance' | 'Fantasy' | 'ScienceFiction' | 'Horror';

export type ReadingStatus = 'WantToRead' | 'Reading' | 'Read';

export interface Book {
  id: number;
  title: string;
  author: string;
  genre: Genre;
  status: ReadingStatus;
}

export interface CreateBookRequest {
  title: string;
  author: string;
  genre: Genre;
  status: ReadingStatus;
}

export interface UpdateBookRequest extends CreateBookRequest {
  id: number;
}

export const GENRES: readonly Genre[] = ['Unknown', 'Romance', 'Fantasy', 'ScienceFiction', 'Horror'];

export const READING_STATUSES: readonly ReadingStatus[] = ['WantToRead', 'Reading', 'Read'];

export const GENRE_LABELS: Record<Genre, string> = {
  Unknown: 'Uncategorised',
  Romance: 'Romance',
  Fantasy: 'Fantasy',
  ScienceFiction: 'Science Fiction',
  Horror: 'Horror',
};

export const READING_STATUS_LABELS: Record<ReadingStatus, string> = {
  WantToRead: 'Want to read',
  Reading: 'Reading',
  Read: 'Read',
};
