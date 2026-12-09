import { Routes } from '@angular/router';

import { Home } from './features/home/home';
import { CategoryForm } from './features/categories/category-form';
import { CategoryList } from './features/categories/category-list';
import { ProductDetails } from './features/products/product-details';
import { ProductForm } from './features/products/product-form';
import { ProductList } from './features/products/product-list';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    pathMatch: 'full',
  },
  { path: 'admin/categories/add', component: CategoryForm },
  { path: 'admin/categories/edit/:id', component: CategoryForm },
  { path: 'admin/categories', component: CategoryList, pathMatch: 'full' },
  { path: 'admin/products/add', component: ProductForm },
  { path: 'admin/products/edit/:id', component: ProductForm },
  { path: 'admin/products/:id', component: ProductDetails },
  { path: 'admin/products', component: ProductList, pathMatch: 'full' },
  {
    path: '**',
    redirectTo: '',
  },
];
