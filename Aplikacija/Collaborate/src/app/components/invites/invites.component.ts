import { Component, Input, OnInit } from '@angular/core';
import { Invite } from 'src/app/models/invite';
import { ProjectService } from 'src/app/services/project.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';

@Component({
  selector: 'app-invites',
  templateUrl: './invites.component.html',
  styleUrls: ['./invites.component.scss']
})
export class InvitesComponent implements OnInit {

  @Input()
  username: string = "";
  invites: Invite[] = [];
  constructor(private projectService: ProjectService) { }

  ngOnInit(): void {
    this.getInvites();
  }

  getInvites(): void {
    if(this.username == null || this.username.length == 0) return;
    this.projectService.getInvites(this.username).subscribe(invites => this.invites = invites);
  }

  reply(response: boolean, projectId: string) {
    this.projectService.replyToInvite(projectId, response);
  }

}
