import {Component, inject} from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  FormsModule,
  ReactiveFormsModule, ValidationErrors, ValidatorFn,
  Validators
} from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import {UserService} from '../../data/services/user.service';
import {HttpClient} from '@angular/common/http';
import {NewUser} from '../../data/interfaces/new-user';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-create-user-page',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    FormsModule,
    RouterOutlet,
    CommonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatOptionModule
  ],
  templateUrl: './create-user-page.component.html',
  styleUrls: ['./create-user-page.component.scss']
})
export class CreateUserPageComponent{
  http = inject(HttpClient)
  userService = inject(UserService)
  availableRoles: string[] = ['Admin', 'User'];

  confirmPassword: ValidatorFn = (
    control: AbstractControl
  ): ValidationErrors | null => {
    return control.value.password === control.value.passwordRepeat
      ? null
      : { PasswordDoNotMatch: true };
  };

  userForm = new FormGroup({
      email: new FormControl<string | null>(null, [Validators.required, Validators.email]),
      lastName: new FormControl<string | null>(null, Validators.required),
      firstName: new FormControl<string | null>(null, Validators.required),
      roleNames: new FormControl<string[] | null>(null, Validators.required),
      status: new FormControl<boolean | null>(null, Validators.required),
      password: new FormControl<string | null>(null, [Validators.required, Validators.minLength(8)]),
      passwordRepeat: new FormControl<string | null>(null, [Validators.required, Validators.minLength(8)]),
    },
    this.confirmPassword)

  onSubmit(): void {
    if(this.userForm.valid) {
      const newUser: NewUser = this.convertToNewUser(this.userForm.value);

      //@ts-ignore
      this.userService.createUser(newUser).subscribe();
    }
  }

  private convertToNewUser(formValue: any): NewUser {
    return {
      firstName: formValue.firstName,
      lastName: formValue.lastName,
      email: formValue.email,
      status: formValue.status,
      roleNames: formValue.roleNames,
      password: formValue.password,
    };
  }
}
