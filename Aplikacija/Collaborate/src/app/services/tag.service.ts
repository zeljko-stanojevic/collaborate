import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, map, tap } from 'rxjs';
import { TokenStorageService } from './token-storage.service';

import { Tag } from '../models/tag';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TagService {

  private baseUrl = environment.API_URL + 'Tag'
  constructor(private http: HttpClient, private tokenService: TokenStorageService) { }

  addTag(tag:Tag): void {
    this.http.post(this.baseUrl + '/AddTag', tag, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  deleteTag(tagName:string): void {
    const url = `${this.baseUrl}/DeleteTag/${tagName}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }
  
  editTag(oldTagName: string, updatedTag: Tag) {
    const url = `${this.baseUrl}/EditTag/${oldTagName}`;
    this.http.put(url, updatedTag, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  getAllTags(): Observable<Tag[]> {
    const url = `${this.baseUrl}/GetAllTags`;
    return this.http.get<Tag[]>(url, {
      headers: new HttpHeaders ({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
    // console.log(x);
    // return x;
  }

  addTagsToProject(projectId: string, tags: string[]): void {
    const url = `${this.baseUrl}/AddTagsToProject/${projectId}`;
    this.http.post(url, tags, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  removeTagsFromProject(projectId: string, tags: string[]): void {
    const url = `${this.baseUrl}/RemoveTagsFromProject/${projectId}`;
    this.http.post(url, tags, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  getUserTags(username: string): Observable<Tag[]> {
    const url = `${this.baseUrl}/GetUserTags/${username}`;
    return this.http.get<Tag[]>(url, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  getProjectTags(projectId: string): Observable<Tag[]> {
    const url = `${this.baseUrl}/GetProjectTags/${projectId}`;
    return this.http.get<Tag[]>(url, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    })
  }

  updateUserTags(tags: string[]): void {
    const url = `${this.baseUrl}/UpdateUserTags`;
    this.http.post(url, tags, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  updateProjectTags(projectId: string, tags: string[]): void {
    const url = `${this.baseUrl}/UpdateProjectTags/${projectId}`;
    this.http.post(url, tags, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  removeTagsFromUser(tags: string[]): void {
    const url = `${this.baseUrl}/RemoveTagsFromUser`;
    this.http.post(url, tags, {
      headers: new HttpHeaders ({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }
}
