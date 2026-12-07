import { Component, OnInit } from '@angular/core';
import { Project } from 'src/app/models/project';
import { User } from 'src/app/models/user';
import { ProjectService } from 'src/app/services/project.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { QuestService } from 'src/app/services/quest.service';
import { Quest } from 'src/app/models/quest';
import { UserService } from 'src/app/services/user.service';


@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {

  toggleSearch: boolean = false;
  

  user: User | null;
  userProjects: Project[] = [];
  userFollowing: User[] = [];



  constructor(
    private tokenService: TokenStorageService,
    private projectService: ProjectService,
    private questService: QuestService,
    private userService: UserService) {
      this.user = this.tokenService.getUser(); 
     }

  ngOnInit(): void {
    this.getUserProjects();
    this.loadFollowing();
  }


  getUserProjects(): void {
    if(this.user != null) {
      this.projectService.getUserProjects(this.user.username).subscribe( proj => {
        this.userProjects = proj;
        if(this.userProjects != []) {
          this.showProject(0);
        } else {
          this.showProject();
        }
      });
    }
  }

  showProject(index?: number): void {
    if(this.toggleSearch) {
      this.toggleSearch = !this.toggleSearch;
    }
    if(index != undefined) {
      this.projectService.sendUpdate(this.userProjects[index].id);
    } else {
      this.projectService.sendUpdate('');
    }
    
  }

  showSearch() {
    if(!this.toggleSearch) {
      this.toggleSearch = !this.toggleSearch;
    }
  }

  loadFollowing() : void {
    this.userService.getUserFollowing().subscribe(data => this.userFollowing = data);
  }
}
