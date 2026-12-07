import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, map, tap } from 'rxjs';
import { LoginComponent } from '../components/login/login.component';
import { RegisterComponent } from '../components/register/register.component';
import { User } from '../models/user';
import { Issue } from '../models/issue';
import { TokenStorageService } from './token-storage.service';
import { environment } from 'src/environments/environment';



@Injectable({
  providedIn: 'root'
})
export class UserService {
  private baseUrl = environment.API_URL + 'User';

  constructor(private http: HttpClient,
    private tokenService: TokenStorageService) { }

  register(user: User): Observable<any> {
    return this.http.post<any>(this.baseUrl + '/Register', user, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
       
      })
    })
  }

  login(username: string, email: string, password: string): Observable<any> {
    const url = `${this.baseUrl}/Login`;
    return this.http.post<any>(url, {
      username: username,
      email: email,
      password: password
    }, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json'
      })
    })
    
  }

  deleteAccount(username: string) {
    const url = `${this.baseUrl}/DeleteAccount/${username}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  editUser(user: User): Observable<User> {
    const url = this.baseUrl + '/EditUser';
    return this.http.put<User>(url, user, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  changePassword(oldPassword: string, newPassword: string, username: string) {
    const url = `${this.baseUrl}/ChangePassword/${username}`;
    console.log(url)
    this.http.put(url, {oldPassword: oldPassword, newPassword: newPassword}, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).pipe(
      tap(_ => console.log("password changed")),
      catchError(this.handleError<User>(`password for username ${username}`))
    ).subscribe();
  }

  getIssues(): Observable<Issue[]> {
    const url = `${this.baseUrl}/GetIssues`;
    return this.http.get<Issue[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  follow(followed: string ) {
    const url = `${this.baseUrl}/Follow/${followed}`;
    this.http.post(url, null, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe()

  }

  unfollow(followed: string) {
    const url = `${this.baseUrl}/Unfollow/${followed}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe()

  }
     
  getUser(username: string): Observable<User> {
    const url = `${this.baseUrl}/GetUser/${username}`;
    return this.http.get<User>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });

  }
  

  getUserFollowers(): Observable<User[]> {
    const url = `${this.baseUrl}/GetUserFollowers`;
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })

  }

  getUserFollowing():  Observable<User[]> {
    const url = `${this.baseUrl}/GetUserFollowing`;
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })

  }

  doesUsernameAlreadyExist(username: string ):  Observable<User[]> {
    const url = `${this.baseUrl}/DoesUsernameAlreadyExist`;
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })

  }
  doesEmailAlreadyExist(email: string):  Observable<User[]> {
    const url = `${this.baseUrl}/DoesEmailAlreadyExist`;
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })

  }


  deleteUserAdmin(username: string) {
    const url = `${this.baseUrl}/DeleteUserAdmin/${username}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  editUserAdmin(username: string) {
    const url = this.baseUrl + '/EditUserAdmin';
    this.http.put(url, username, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }
  
  promoteToAdministrator(username: string) {
    const url = `${this.baseUrl}/PromoteToAdministrator/${username}`;
    this.http.post(url, null, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  reportIssue(issue: Issue): Observable<boolean> {
    const url = `${this.baseUrl}/ReportIssue`;
    return this.http.post<boolean>(url, issue, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  searchUsers(keywords: string, tags: string[]): Observable<User[]> {
    const url = `${this.baseUrl}/Search/${keywords}`;
    return this.http.post<User[]>(url, tags, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any):Observable<T> => {
      console.error(error);

      console.log(`${operation} failed: ${error.message}`);

      return of(result as T);
    }
  }
}