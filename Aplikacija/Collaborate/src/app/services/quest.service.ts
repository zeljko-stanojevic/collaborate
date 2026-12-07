import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, map, tap } from 'rxjs';

import { TokenStorageService } from './token-storage.service';
import { Quest } from '../models/quest';
import { environment } from 'src/environments/environment';


@Injectable({
  providedIn: 'root'
})
export class QuestService {

  private baseUrl = environment.API_URL + 'Quest';
  constructor(private http: HttpClient,
    private tokenService: TokenStorageService) { }

  getSubquests(projectId: string, parentId: string): Observable<Quest[]> {
    const url = `${this.baseUrl}/GetSubquests/${projectId}/${parentId}`;
    return this.http.get<Quest[]>(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  createQuest(quest: Quest, projectId: string, parentId: string): Observable<Quest> {
    const url = `${this.baseUrl}/CreateQuest/${projectId}/${parentId}`;
    return this.http.post<Quest>(url, quest, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    });
  }

  editQuest(quest: Quest, projectId: string) {
    const url = `${this.baseUrl}/EditQuest/${projectId}`;
    this.http.put(url, quest, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  deleteQuest(projectId: string, questId: string) {
    const url = `${this.baseUrl}/DeleteQuest/${projectId}/${questId}`;
    this.http.delete(url, {
      headers: new HttpHeaders({
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  changeQuestStatus(projectId: string, questId: string, status: boolean) {
    const url = `${this.baseUrl}/ChageQuestStatus/${projectId}/${questId}`;
    this.http.post(url, status, {
      headers: new HttpHeaders({
        'Content-Type': 'application/json',
        Authorization: `Bearer ${this.tokenService.getToken()}`
      })
    }).subscribe();
  }

  
}
