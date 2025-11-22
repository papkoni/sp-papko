import {Component, inject, OnInit} from '@angular/core';
import {Router, RouterLink, RouterLinkActive, RouterOutlet} from '@angular/router';
import {User} from '../../data/interfaces/user';
import {FormsModule} from '@angular/forms';
import {UserService} from '../../data/services/user.service';
import {ConfirmDialogComponent} from '../../common-ui/confirm-dialog/confirm-dialog.component';
import {MatDialog} from '@angular/material/dialog';
import {ConfirmDialogData} from '../../data/interfaces/confirm-dialog-data';

@Component({
  selector: 'app-search-page',
  imports: [
    RouterOutlet,
    FormsModule,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './search-page.component.html',
  styleUrl: './search-page.component.scss'
})
export class SearchPageComponent implements OnInit {
  userService = inject(UserService);
  users: User[] = [];
  searchQuery: string = '';
  router = inject(Router);
  dialog = inject(MatDialog);

  get filteredUsers(): User[] {
    if (!this.searchQuery) return this.users;
    return this.users.filter(user =>
      user.firstName.toLowerCase().includes(this.searchQuery.toLowerCase()) ||
      user.lastName.toLowerCase().includes(this.searchQuery.toLowerCase()) ||
      user.email.toLowerCase().includes(this.searchQuery.toLowerCase())
    );
  }

  ngOnInit() {
    this.loadUsers();
  }

  onDeleteUser(id: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete User',
        content: 'Are you sure you want to delete this user?',
        confirmText: 'Delete',
        cancelText: 'Cancel'
      } as ConfirmDialogData
    });

    dialogRef.afterClosed().subscribe((result: boolean) => {
      if (result) {
        this.userService.deleteUser(id).subscribe({
          next: () => {
            this.users = this.users.filter(user => user.id !== id);
            this.loadUsers();
          },
          error: (error) => {
            console.error('Error deleting user:', error);
          }
        });
      }
    });
  }

  private loadUsers(): void {
    this.userService.getUsers().subscribe(users => {
      this.users = users;
    });
  }
}
