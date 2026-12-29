import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { allow, can, guestGuard } from './auth/auth';
import { Login } from './auth/login/login';
import { CompanyForm } from './companies/company-form/company-form';
import { CompanyList } from './companies/company-list/company-list';
import { ItemForm } from './items/item-form/item-form';
import { ItemList } from './items/item-list/item-list';
import { OrderForm } from './purchase-orders/order-form/order-form';
import { OrderList } from './purchase-orders/order-list/order-list';
import { OrderView } from './purchase-orders/order-view/order-view';
import { Settings } from './settings/settings';
import { SupplierForm } from './suppliers/supplier-form/supplier-form';
import { SupplierList } from './suppliers/supplier-list/supplier-list';
import { UserForm } from './users/user-form/user-form';
import { UserList } from './users/user-list/user-list';
import { Weather } from './weather/weather';

const routes: Routes = [
  { path: '', redirectTo: 'suppliers', pathMatch: 'full' },
  { path: 'login', component: Login, canActivate: [guestGuard] },
  { path: 'companies', component: CompanyList, canActivate: [allow(can.companies)] },
  { path: 'companies/new', component: CompanyForm, canActivate: [allow(can.companies)] },
  { path: 'companies/:id/edit', component: CompanyForm, canActivate: [allow(can.companies)] },
  { path: 'suppliers', component: SupplierList, canActivate: [allow(can.suppliers)] },
  { path: 'suppliers/new', component: SupplierForm, canActivate: [allow(can.suppliers)] },
  { path: 'suppliers/:id/edit', component: SupplierForm, canActivate: [allow(can.suppliers)] },
  { path: 'items', component: ItemList, canActivate: [allow(can.items)] },
  { path: 'items/new', component: ItemForm, canActivate: [allow(can.items)] },
  { path: 'items/:id/edit', component: ItemForm, canActivate: [allow(can.items)] },
  { path: 'purchase-orders', component: OrderList, canActivate: [allow(can.orders)] },
  { path: 'purchase-orders/new', component: OrderForm, canActivate: [allow(can.createOrders)] },
  { path: 'purchase-orders/:id', component: OrderView, canActivate: [allow(can.orders)] },
  { path: 'purchase-orders/:id/edit', component: OrderForm, canActivate: [allow(can.createOrders)] },
  { path: 'users', component: UserList, canActivate: [allow(can.users)] },
  { path: 'users/new', component: UserForm, canActivate: [allow(can.users)] },
  { path: 'users/:id/edit', component: UserForm, canActivate: [allow(can.users)] },
  { path: 'settings', component: Settings, canActivate: [allow(can.everyone)] },
  { path: 'weather', component: Weather, canActivate: [allow(can.everyone)] },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
