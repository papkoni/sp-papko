import {Component, inject, OnInit} from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import * as jwt_decode from 'jwt-decode';
import {AuthService} from '../../auth/auth.service';
import {ConfirmDialogComponent} from '../confirm-dialog/confirm-dialog.component';
import {MatDialog} from '@angular/material/dialog';
import {ConfirmDialogData} from '../../data/interfaces/confirm-dialog-data';
@Component({
  selector: 'app-appbar',
  templateUrl: './appbar.component.html',
  styleUrls: ['./appbar.component.scss']
})
export class AppbarComponent implements OnInit {
  username: string | null = null;
  cookieService = inject(CookieService);
  authService = inject(AuthService);
  dialog = inject(MatDialog);

  ngOnInit(): void {
    const accessToken = this.cookieService.get('accessToken')

    if (accessToken) {
      try {
        const decodedToken: any = jwt_decode.jwtDecode(accessToken)
        this.username = decodedToken.FirstName + ' ' + decodedToken.LastName
        console.log(this.username)
      } catch (error) {
        console.error('Error when decoding the token:', error)
        this.username = 'Couldn\'t get a name'
      }
    } else {
      this.username = 'Guest'
    }
  }

  logout(): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Logout',
        content: 'Are you sure you want to logout?',
        confirmText: 'Logout',
        cancelText: 'Stay'
      } as ConfirmDialogData
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.authService.logout();
      }
    });
  }
}

