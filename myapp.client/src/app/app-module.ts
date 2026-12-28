import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { authInterceptor } from './auth/auth';
import { Login } from './auth/login/login';
import { CompanyForm } from './companies/company-form/company-form';
import { CompanyList } from './companies/company-list/company-list';
import { Header } from './header/header';
import { LanguageSelect } from './i18n/language-select';
import { TranslatePipe } from './i18n/translator';
import { SupplierForm } from './suppliers/supplier-form/supplier-form';
import { SupplierList } from './suppliers/supplier-list/supplier-list';
import { UserForm } from './users/user-form/user-form';
import { UserList } from './users/user-list/user-list';
import { Weather } from './weather/weather';

@NgModule({
  declarations: [
    App,
    CompanyForm,
    CompanyList,
    Header,
    LanguageSelect,
    Login,
    SupplierForm,
    SupplierList,
    TranslatePipe,
    UserForm,
    UserList,
    Weather
  ],
  imports: [
    BrowserModule, ReactiveFormsModule,
    AppRoutingModule
  ],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withInterceptors([authInterceptor])),
  ],
  bootstrap: [App]
})
export class AppModule { }
