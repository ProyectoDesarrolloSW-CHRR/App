import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { By } from '@angular/platform-browser';
import { UserBadge } from './user-badge';

describe('UserBadge', () => {
  let component: UserBadge;
  let fixture: ComponentFixture<UserBadge>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserBadge],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(UserBadge);
    component = fixture.componentInstance;
    component.userName = 'johndoe';
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should render the username and link both avatar and name to the profile route', () => {
    const links = fixture.debugElement.queryAll(By.css('a'));
    expect(links.length).toBe(2);

    const nameEl = fixture.nativeElement.querySelector('.user-badge-name');
    expect(nameEl.textContent.trim()).toBe('johndoe');

    for (const link of links) {
      expect(link.attributes['href']).toBe('/profiles/johndoe');
    }
  });

  it('should show (you) when isCurrentUser is true without altering the route', () => {
    component.isCurrentUser = true;
    fixture.detectChanges();

    const youEl = fixture.nativeElement.querySelector('.user-badge-you');
    expect(youEl).toBeTruthy();
    expect(youEl.textContent.trim()).toBe('(you)');

    const link = fixture.debugElement.query(By.css('.user-badge-name-link'));
    expect(link.attributes['href']).toBe('/profiles/johndoe');
  });

  it('should fall back to default avatar on image error', () => {
    component.photoUrl = 'https://example.com/broken.jpg';
    fixture.detectChanges();

    const img: HTMLImageElement = fixture.nativeElement.querySelector('.user-badge-avatar');
    img.dispatchEvent(new Event('error'));
    fixture.detectChanges();

    expect(component.resolvedPhotoUrl).toBe(component.defaultAvatar);
  });

  it('should emit userClick when avatar or username is clicked', () => {
    spyOn(component.userClick, 'emit');

    const nameLink: HTMLElement = fixture.nativeElement.querySelector('.user-badge-name-link');
    nameLink.click();

    expect(component.userClick.emit).toHaveBeenCalledTimes(1);
  });
});
