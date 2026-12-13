
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Products } from './pages/products/products';
import { ProductDetails } from './pages/product-details/product-details';
import { Cart } from './pages/cart/cart';
import { Checkout } from './pages/checkout/checkout';
import { Orders } from './pages/orders/orders';
import { Login } from './pages/login/login';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';
import { roleGuard } from './guards/role.guard';
import { AdminProducts } from './pages/admin-products/admin-products';
import { authGuard } from './guards/auth.guard';
import { AdminCategories } from './pages/admin-categories/admin-categories';
import { AdminOrders } from './pages/admin-orders/admin-orders';
import { AdminInventory } from './pages/admin-inventory/admin-inventory';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'products', component: Products },
  { path: 'products/:id', component: ProductDetails },
  { path: 'cart', component: Cart },

  {
    path: 'checkout',
    component: Checkout,
    canActivate: [authGuard]
  },

  {
    path: 'orders',
    component: Orders,
    canActivate: [authGuard]
  },

  { path: 'login', component: Login },
  {
  path: 'admin/categories',
  component: AdminCategories,
  canActivate: [roleGuard],
  data: { role: 'Admin' }
},

{
  path: 'admin/products',
  component: AdminProducts,
  canActivate: [roleGuard],
  data: { role: 'Admin' }
},
{
  path: 'admin',
  component: AdminDashboard,
  canActivate: [roleGuard],
  data: { role: 'Admin' },
  pathMatch: 'full'
},
{
  path: 'admin/orders',
  component: AdminOrders,
  canActivate: [roleGuard],
  data: { role: 'Admin' }
},
{
  path: 'admin/inventory',
  component: AdminInventory,
  canActivate: [roleGuard],
  data: { role: 'Admin' }
},
  { path: '**', redirectTo: '' }
];
