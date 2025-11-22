import { Routes } from '@angular/router';
import {SearchPageComponent} from './pages/search-page/search-page.component';
import {CreateUserPageComponent} from './pages/create-user-page/create-user-page.component';
import { LoginPageComponent} from './pages/login-page/login-page.component';
import {LayoutComponent} from './common-ui/layout/layout.component';
import {canActivateAuth} from './auth/access.guard';
import {CalculationSalaryPageComponent} from './pages/calculation-salary-page/calculation-salary-page.component';
import {RoleGuard} from './auth/role.guard';
import {UpdateUserPageComponent} from './pages/update-user-page/update-user-page.component';
import {ReportPageComponent} from './pages/report-page/report-page.component';

export const routes: Routes = [
  {
    path: '', component: LayoutComponent, children:[
      {
        path: 'search',
        component: SearchPageComponent,
        canActivate: [RoleGuard],
        data: { roles: ['Admin']}
      },
      {
        path: 'add-user',
        component: CreateUserPageComponent,
        canActivate: [RoleGuard],
        data: { roles: ['Admin']}
      },
      {
        path: 'salary',
        component: CalculationSalaryPageComponent,
        canActivate: [RoleGuard],
        data: { roles: ['Admin', 'User']}
      },
      {
        path: 'update-user/:id',
        component: UpdateUserPageComponent,
        canActivate: [RoleGuard],
        data: { roles: ['Admin']}
      },
      {
        path: 'report',
        component: ReportPageComponent,
        canActivate: [RoleGuard],
        data: { roles: ['Admin', 'User']}
      }
    ],
    canActivate: [canActivateAuth]
  },
  {path: 'login', component: LoginPageComponent},
  { path: '**', redirectTo: '' }
];
