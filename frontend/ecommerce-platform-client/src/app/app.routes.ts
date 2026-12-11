import { Routes } from '@angular/router';

import { Home } from './features/home/home';
import { AuthPage } from './features/auth/auth-page';
import { CartPage } from './features/cart/cart-page';
import { AdminDashboard } from './features/admin/admin-dashboard';
import { AdminOrderList } from './features/admin/admin-order-list';
import { CategoryForm } from './features/categories/category-form';
import { CategoryList } from './features/categories/category-list';
import { Catalog } from './features/storefront/catalog';
import { StorefrontProductPage } from './features/storefront/product-page';
import { OrderDetails } from './features/orders/order-details';
import { OrderList } from './features/orders/order-list';
import { ProductDetails } from './features/products/product-details';
import { ProductForm } from './features/products/product-form';
import { ProductList } from './features/products/product-list';
import { roleGuard } from './core/services/auth-guards';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    pathMatch: 'full',
  },
  { path: 'login', component: AuthPage, data: { mode: 'login' } },
  { path: 'register', component: AuthPage, data: { mode: 'register' } },
  { path: 'products', component: Catalog, pathMatch: 'full' },
  { path: 'products/:id', component: StorefrontProductPage },
  { path: 'cart', component: CartPage, canActivate: [roleGuard], data: { roles: ['Customer'] } },
  { path: 'orders', component: OrderList, canActivate: [roleGuard], data: { roles: ['Customer'] } },
  { path: 'orders/:id', component: OrderDetails, canActivate: [roleGuard], data: { roles: ['Customer'] } },
  { path: 'admin', component: AdminDashboard, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/orders', component: AdminOrderList, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/orders/:id', component: OrderDetails, canActivate: [roleGuard], data: { roles: ['Admin'], admin: true } },
  { path: 'admin/categories/add', component: CategoryForm, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/categories/edit/:id', component: CategoryForm, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/categories', component: CategoryList, canActivate: [roleGuard], pathMatch: 'full', data: { roles: ['Admin'] } },
  { path: 'admin/products/add', component: ProductForm, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/products/edit/:id', component: ProductForm, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/products/:id', component: ProductDetails, canActivate: [roleGuard], data: { roles: ['Admin'] } },
  { path: 'admin/products', component: ProductList, canActivate: [roleGuard], pathMatch: 'full', data: { roles: ['Admin'] } },
  {
    path: '**',
    redirectTo: '',
  },
];
