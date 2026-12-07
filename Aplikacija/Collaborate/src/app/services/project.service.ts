import { Injectable } from '@angular/core';
import { Observable, of, Subject } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, map, tap } from 'rxjs';


import { Project } from '../models/project';
import { TokenStorageService } from './token-storage.service';
import { User } from '../models/user';
import { environment } from 'src/environments/environment';
import { Invite } from '../models/invite';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  private baseUrl = environment.API_URL + 'Project';

  private projectID = new Subject<string>();

  constructor(private http: HttpClient,
    private tokenService: TokenStorageService) { }

  getPublicProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(this.baseUrl + "/GetPublicProjects");
  }

  addProject(project: Project): Observable<any> {
    return this.http.post<any>(this.baseUrl + '/CreateProject', project, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  deleteProject(projectId: string) {
    const url = `${this.baseUrl}/DeleteProject/${projectId}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  editProject(project: Project) {
    const url = this.baseUrl + '/EditProject';
    this.http.put(url, project, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  getProject(projectId: string): Observable<Project> {
    const url = `${this.baseUrl}/GetProject/${projectId}`;
    return this.http.get<Project>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  getUserProjects(username: string): Observable<Project[]> {
    const url = `${this.baseUrl}/GetUserProjects/${username}`;
    return this.http.get<Project[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  getProjectMembers(projectId :string): Observable<User[]> {
    const url = `${this.baseUrl}/GetProjectMembers/${projectId}`;
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  changeProjectLeader(projectId: string, newLeaderUsername: string) {
    const url = `${this.baseUrl}/ChangeProjectLeader/${projectId}/${newLeaderUsername}`;
    this.http.post(url, null, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  leaveProject(projectId: string) {
    const url = `${this.baseUrl}/LeaveProject/${projectId}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  kickUserFromProject(projectId: string, username: string) {
    const url = `${this.baseUrl}/KickUserFromProject/${username}/${projectId}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  requestToJoin(projectId: string) {
    const url = `${this.baseUrl}/RequestToJoinProject/${projectId}`;
    this.http.post(url, null, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  inviteToJoin(projectId: string, username: string) {
    const url = `${this.baseUrl}/InviteToJoinProject/${username}/${projectId}`;
    this.http.post(url, null, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  searchProjects(keywords: string, tags: string[]): Observable<Project[]> {
    console.log("Pozivam search")
    const url: string = `${this.baseUrl}/Search/${keywords}`;
    return this.http.post<Project[]>(url, tags, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  sendUpdate(msg: string): void {
    this.projectID.next(msg);
  }

  getUpdate(): Observable<string> {
    return this.projectID.asObservable();
  }

  getInvites(username: string): Observable<Invite[]> {
    const url: string = `${this.baseUrl}/GetInvites/${username}`;
    return this.http.get<Invite[]>(url, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  replyToInvite(projectId: string, reply: boolean) {
    const url: string = `${this.baseUrl}/ReplyToInvite/${projectId}`;
    this.http.post(url, reply, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  getRequests(projectId: string): Observable<Invite[]> {
    const url: string = `${this.baseUrl}/GetRequests/${projectId}`;
    return this.http.get<Invite[]>(url, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  //ovde treba malo objasnjenja, saljes username korisnika koji je poslao request, ne svoje
  replyToRequest(username: string ,projectId: string, reply: boolean) {
    const url: string = `${this.baseUrl}/ReplyToRequest/${username}/${projectId}`;
    this.http.post(url, reply, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  getRoleOnProject(projectId: string, username: string): Observable<any> {
    const url = `${this.baseUrl}/RoleOnProject/${projectId}/${username}`;
    return this.http.get<any>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  getProjectRecommendations(projectId: string) {
    const url = `${this.baseUrl}/GetRecommendationsForProject/${projectId}`
    return this.http.get<User[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }
}
