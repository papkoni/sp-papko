import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {User} from '../interfaces/user';
import {NewUser} from '../interfaces/new-user';
import {UpdateUser} from '../interfaces/update-user';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  http = inject(HttpClient)

  baseUrl: string = 'http://localhost:5178/api/';

  getUsers(){
    return this.http.get<User[]>(
      `${this.baseUrl}users/with-roles`)
  }

  createUser(payload: NewUser){
    return this.http.post(
      `${this.baseUrl}users`,
      payload, { observe: 'response' })
  }

  deleteUser(id: string) {
    return this.http.delete(`${this.baseUrl}users/${id}`);
  }

  updateUser(id: string, payload: UpdateUser){
    return this.http.put(`${this.baseUrl}users/${id}`, payload);
  }

  getUserById(id: string){
    return this.http.get<User>(`${this.baseUrl}users/${id}/with-roles`);
  }
}
