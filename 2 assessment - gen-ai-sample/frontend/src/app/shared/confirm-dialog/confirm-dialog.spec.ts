import { TestBed } from '@angular/core/testing';
import { ConfirmDialogComponent } from './confirm-dialog';

describe('ConfirmDialogComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [ConfirmDialogComponent] }).compileComponents();
  });

  it('renders the title, message and custom labels', async () => {
    const fixture = TestBed.createComponent(ConfirmDialogComponent);
    fixture.componentRef.setInput('title', 'Delete this task?');
    fixture.componentRef.setInput('message', '“Write docs” will be removed.');
    fixture.componentRef.setInput('confirmLabel', 'Delete');
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('h2')?.textContent).toContain('Delete this task?');
    expect(element.querySelector('p')?.textContent).toContain('Write docs');
    expect(element.querySelector<HTMLButtonElement>('[data-testid="confirm-accept"]')?.textContent).toContain(
      'Delete',
    );
  });

  it('emits confirmed when the confirm button is clicked', async () => {
    const fixture = TestBed.createComponent(ConfirmDialogComponent);
    await fixture.whenStable();

    let confirmed = 0;
    fixture.componentInstance.confirmed.subscribe(() => confirmed++);

    fixture.nativeElement.querySelector('[data-testid="confirm-accept"]').click();

    expect(confirmed).toBe(1);
  });

  it('emits cancelled when the cancel button is clicked', async () => {
    const fixture = TestBed.createComponent(ConfirmDialogComponent);
    await fixture.whenStable();

    let cancelled = 0;
    fixture.componentInstance.cancelled.subscribe(() => cancelled++);

    fixture.nativeElement.querySelector('[data-testid="confirm-cancel"]').click();

    expect(cancelled).toBe(1);
  });
});
