import { registerLocaleData } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import localeEnIn from '@angular/common/locales/en-IN';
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
import { ItemForm } from './items/item-form/item-form';
import { ItemList } from './items/item-list/item-list';
import { OrderForm } from './purchase-orders/order-form/order-form';
import { OrderList } from './purchase-orders/order-list/order-list';
import { OrderView } from './purchase-orders/order-view/order-view';
import { ApprovalChain } from './settings/approval-chain/approval-chain';
import { NotificationTemplates } from './settings/notification-templates/notification-templates';
import { OrderSeries } from './settings/order-series/order-series';
import { Settings } from './settings/settings';
import { SupplierForm } from './suppliers/supplier-form/supplier-form';
import { SupplierList } from './suppliers/supplier-list/supplier-list';
import { UserForm } from './users/user-form/user-form';
import { UserList } from './users/user-list/user-list';
import { Weather } from './weather/weather';

// Indian number format: 1,00,000.00
registerLocaleData(localeEnIn);

@NgModule({
  declarations: [
    App,
    ApprovalChain,
    CompanyForm,
    CompanyList,
    Header,
    ItemForm,
    ItemList,
    LanguageSelect,
    Login,
    NotificationTemplates,
    OrderForm,
    OrderList,
    OrderSeries,
    OrderView,
    Settings,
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
