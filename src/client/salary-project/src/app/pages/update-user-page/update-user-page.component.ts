import { Component, OnInit, inject } from '@angular/core';
import { ReactiveFormsModule, FormGroup, FormControl, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

// Angular Material imports
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';
import { CommonModule } from '@angular/common';
import {UserService} from '../../data/services/user.service';
import {UpdateUser} from '../../data/interfaces/update-user';

@Component({
  selector: 'app-update-user-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    CommonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatOptionModule
  ],
  templateUrl: './update-user-page.component.html',
  styleUrls: ['./update-user-page.component.scss']
})
export class UpdateUserPageComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private userService = inject(UserService);

  // Доступные роли
  availableRoles: string[] = ['Admin', 'User'];

  userId!: string;
  userForm = new FormGroup({
    email: new FormControl<string>('', [Validators.required, Validators.email]),
    lastName: new FormControl<string>('', Validators.required),
    firstName: new FormControl<string>('', Validators.required),
    roleNames: new FormControl<string[]>([], Validators.required),
    status: new FormControl<boolean>(false, Validators.required)
  });

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id') || '';

    if (this.userId) {
      this.loadUserData();
    }
  }

  private loadUserData(): void {
    this.userService.getUserById(this.userId).subscribe({
      next: (user) => {
        const userRoles = Array.isArray(user.roleNames) ?
          user.roleNames : [user.roleNames].filter(Boolean);
        console.log('Loaded user :', user);
        this.userForm.patchValue({
          firstName: user.firstName,
          lastName: user.lastName,
          email: user.email,
          status: user.status,
          roleNames: userRoles
        });

        console.log('Loaded user roles:', userRoles);
        console.log('Form roles value:', this.userForm.controls.roleNames.value);
      },
      error: (error) => {
        console.error('Error loading user data:', error);
      }
    });
  }

  onSubmit(): void {
    if (this.userForm.valid) {
      const updateUser: UpdateUser = this.convertToUpdateUser(this.userForm.value);

      this.userService.updateUser(this.userId, updateUser).subscribe({
        next: () => {
          this.router.navigate(['search']);
        },
        error: (error) => {
          console.error('Error updating user:', error);
        }
      });
    } else {
      this.markAllFieldsAsTouched();
    }
  }

  onCancel(): void {
    this.router.navigate(['search']);
  }

  private convertToUpdateUser(formValue: any): UpdateUser {
    return {
      firstName: formValue.firstName || '',
      lastName: formValue.lastName || '',
      email: formValue.email || '',
      status: formValue.status || false,
      roleNames: formValue.roleNames || []
    };
  }

  private markAllFieldsAsTouched(): void {
    Object.keys(this.userForm.controls).forEach(key => {
      const control = this.userForm.get(key);
      control?.markAsTouched();
    });
  }
}
