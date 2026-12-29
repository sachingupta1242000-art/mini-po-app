import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { App } from './app';
import { AppModule } from './app-module';
import { Auth } from './auth/auth';
import { Translator } from './i18n/translator';

describe('App', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [AppModule],
      providers: [provideHttpClientTesting()]
    });
  });

  it('should hide the menu until the user logs in', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('nav')).toBeNull();
  });

  it('should show the menu in the selected language', async () => {
    TestBed.inject(Auth).user.set({ id: 1, username: 'test', fullName: 'Test User', role: 'Admin', companyName: 'Test Ltd', logoUrl: null, supplierAccess: 'All', canUseItems: true, purchaseOrderAccess: 'All', isApprover: false, pendingApprovals: 0, receivesNotifications: true, canManageApprovals: true, canManageSeries: true, canManageNotifications: true, theme: null });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('nav').textContent).toContain('Suppliers');

    TestBed.inject(Translator).use('hi');
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('nav').textContent).toContain('सप्लायर');
  });
});
