import {Component, inject} from '@angular/core';
import {Router, RouterOutlet} from '@angular/router';
import {AuthService} from '../../auth/auth.service';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import {ReportSalaryRequest} from '../../data/interfaces/report-salary-request';
import {LoginRequest} from '../../data/interfaces/login-request';
import {VerifyCodeRequest} from '../../data/interfaces/verify-code-request';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [
    RouterOutlet,
    ReactiveFormsModule
  ],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss'
})
export class LoginPageComponent {
  authService = inject(AuthService);
  router = inject(Router);

  formState: 'login' | 'forgotPassword' | 'enterCode' = 'login';

  form = new FormGroup({
    email: new FormControl<string>('', [Validators.required, Validators.email]),
    password: new FormControl<string>('', [Validators.required, Validators.minLength(8)]),
    // Добавляем новый контрол для кода верификации
    code: new FormControl<number | null>(null),
  });

  onSubmit() {
    if (!this.form.valid) {
      return;
    }

    switch (this.formState) {
      case 'login':
        this.handleLogin();
        break;
      case 'forgotPassword':
        this.handleForgotPassword();
        break;
      case 'enterCode':
        this.handleEnterCode();
        break;
    }
  }

  changeState(newState: 'login' | 'forgotPassword' | 'enterCode') {
    this.formState = newState;
    const email = this.form.get('email');
    const password = this.form.get('password');
    const code = this.form.get('code');
    console.log(email)

    password?.clearValidators();
    code?.clearValidators();

    if (newState === 'login') {
      password?.setValidators([Validators.required, Validators.minLength(8)]);
    } else if (newState === 'forgotPassword') {
    } else if (newState === 'enterCode') {
      email?.disable();
      console.log(email)

      code?.setValidators([Validators.required, Validators.minLength(6)]); // Предполагаем 6-значный код
    }

    if(newState !== 'enterCode') {
      email?.enable();
    }

    password?.updateValueAndValidity();
    code?.updateValueAndValidity();
  }

  private handleLogin() {
    const email = this.form.value.email;
    const password = this.form.value.password;

    if (email && password) { // Проверка на null/undefined
      const loginRequest: LoginRequest = {
        email: email,
        password: password
      };

      this.authService.login(loginRequest).subscribe(() => {
        this.router.navigate(['salary']);
        console.log('Успешный вход:', this.form.value);
      });
    } else {
      console.error('Email или пароль не заполнены');
    }
  }

  private handleForgotPassword() {

    const email = this.form.value.email;

    if (email) {
      console.log("OK in handleForgotPassword")
      console.log(email)

      this.authService.forgotPassword(email).subscribe(() => {
        this.changeState('enterCode');
      });
      this.changeState('enterCode');
    } else {
      console.error('Email или пароль не заполнены');
    }
  }

  private handleEnterCode() {
    const formValue = this.form.getRawValue();

    const email = formValue.email!;
    console.log(email)
    const code = this.form.value.code;

    if (email && code) {
      const verifyCodeRequest: VerifyCodeRequest = {
        email: email,
        code: code
      };

      this.authService.verifyCode(verifyCodeRequest).subscribe(() => {
        this.router.navigate(['salary']);
        console.log('Успешный вход:', this.form.value);
      });
    } else {
      console.error('Email или пароль не заполнены');
    }
  }
}
