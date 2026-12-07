import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Selector } from './selector';

describe('Selector', () => {
  let component: Selector;
  let fixture: ComponentFixture<Selector>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Selector]
    }).compileComponents();

    fixture = TestBed.createComponent(Selector);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  it('should select matching option even when its value is undefined (e.g. All)', () => {
    component.options = [
      { label: 'All', value: undefined },
      { label: 'Positive', value: 0 },
      { label: 'Negative', value: 1 }
    ];
    component.writeValue(undefined);
    fixture.detectChanges();

    expect(component.selectedLabel).toBe('All');
    expect(component.hasSelection).toBeTrue();
  });

  it('should fall back to placeholder when no option matches', () => {
    component.placeholder = 'Select option';
    component.options = [
      { label: 'Positive', value: 0 },
      { label: 'Negative', value: 1 }
    ];
    component.writeValue(undefined);
    fixture.detectChanges();

    expect(component.selectedLabel).toBe('Select option');
    expect(component.hasSelection).toBeFalse();
  });
});
