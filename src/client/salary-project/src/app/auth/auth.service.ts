import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {catchError, Observable, tap, throwError} from 'rxjs';
import {TokenResponse} from './auth.interface';
import {CookieService} from 'ngx-cookie-service';
import {Router} from '@angular/router';
import * as jwt_decode from 'jwt-decode';
import {jwtDecode} from 'jwt-decode';
import {LoginRequest} from '../data/interfaces/login-request';
import {VerifyCodeRequest} from '../data/interfaces/verify-code-request';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  http = inject(HttpClient)
  baseUrl = 'http://localhost:5178/';
  cookieService = inject(CookieService);
  router = inject(Router);
  token: string|null = null;

  get isAuth(){
    if(!this.token){
      this.token = this.cookieService.get('accessToken')
    }
    return !!this.token;
   }

  login(loginRequest: LoginRequest): Observable<TokenResponse> {
    return this.http
      .post<TokenResponse>(
      `${this.baseUrl}api/auth/login`,
        loginRequest,
        { withCredentials: true })

      .pipe(
        tap(val => this.saveTokens(val))
    )
  }

  refreshToken(){
    return this.http
      .post<TokenResponse>(
      `${this.baseUrl}api/auth/refresh`, null, { withCredentials: true })
      .pipe(
        tap(val => this.saveTokens(val)),
        catchError(err => {
          if (err.status === 401) {
            this.logout();
          }
          return throwError(() => err);
        })
      )
  }

  verifyCode(verifyCodeRequest: VerifyCodeRequest): Observable<TokenResponse> {
    return this.http
      .post<TokenResponse>(
        `${this.baseUrl}api/auth/verify-email`,
        verifyCodeRequest,
        { withCredentials: true }
      )
      .pipe(
        tap(val => this.saveTokens(val))
      );
  }

  forgotPassword(email: string): Observable<void> {
    const body = { email: email };
    return this.http.post<void>(`${this.baseUrl}api/auth/forgot-password`, body);
  }

  logout(){
    this.cookieService.delete('accessToken');
    this.token = null;
    this.router.navigate(['/login']);
    console.log("Logged out");
  }

  saveTokens(res: TokenResponse){
    this.token = res.accessToken

    this.cookieService.set('accessToken', res.accessToken)
  }

  getAccessToken(): string | null {
    return this.cookieService.get('accessToken');
  }

  getUserIdFromToken(): string | null {
    const token = this.getAccessToken();
    if (!token) return null;

    try {
      const decoded: any = jwtDecode(token);
      return decoded.userId || decoded.sub || decoded.id;
    } catch (error) {
      console.error('Error decoding token:', error);
      return null;
    }
  }

  hasRole(requiredRole: string[]): boolean {
    const userRole= this.getRole();
    if(userRole === null) return false;

    return userRole.some(role => requiredRole.includes(role));
  }

  getRole(): string[] | null {
    const accessToken = this.cookieService.get('accessToken');
    if (!accessToken) {
      return null;
    }

    try {
      const decodedToken: any = jwt_decode.jwtDecode(accessToken);

      if (decodedToken.role !== undefined) {
        if (Array.isArray(decodedToken.role)) {
          return decodedToken.role;
        } else if (typeof decodedToken.role === 'string') {
          return [decodedToken.role];
        } else if (typeof decodedToken.role === 'object' && decodedToken.role !== null) {
          return Object.values(decodedToken.role).filter(role => typeof role === 'string') as string[];
        }
      }
      return null;
    } catch (error) {
      console.error('Error decoding token:', error);
      return null;
    }
  }
}
