import { Component, OnInit, AfterViewInit } from '@angular/core';
import { Sort } from '@angular/material/sort';
import { ActivatedRoute } from '@angular/router';
import { Project } from 'src/app/models/project';
import { Tag } from 'src/app/models/tag';
import { User } from 'src/app/models/user';
import { ProjectService } from 'src/app/services/project.service';
import { TagService } from 'src/app/services/tag.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrls: ['./user-profile.component.scss']
})
export class UserProfileComponent implements OnInit {

  user?: User;
  tags: Tag[] = [];
  projects: Project[] = [];
  isFollowed: boolean = false;
  myAccount: User | null = null;
  myOwnProjects: Project[] = [];
  sortedProjects: Project[] = [];
  constructor(private route: ActivatedRoute,
    private userService: UserService,
    private tagService: TagService,
    private projectService: ProjectService,
    private tokenService: TokenStorageService) { }

  ngOnInit(): void {
    this.myAccount = this.tokenService.getUser()
    this.getUser();
  }
  

  inviteUser(projectId: string): void {
    if (this.user == null) return;
    this.projectService.inviteToJoin(projectId, this.user.username);
  }

  joinProject(projectId: string): void {
    this.projectService.requestToJoin(projectId);
  }

  promoteToAdmin(): void {
    if (this.user == null) return;
    this.userService.promoteToAdministrator(this.user.username);
  }

  deleteAccountAdmin(): void {
    if (this.user == null) return;
    this.userService.deleteUserAdmin(this.user.username);
  }

  getUser(): void {
    const username = this.route.snapshot.paramMap.get('username');
    if (username == null) return;
    this.userService.getUser(username).subscribe(user => this.user = user);
    this.getTags(username);
    this.getProjects(username);
    this.checkFollow(username);
  }

  getTags(username: string): void {
    this.tagService.getUserTags(username).subscribe(tags => this.tags = tags);
  }

  getProjects(username: string): void {
    this.projectService.getUserProjects(username).subscribe(data => this.projects = data);
    this.projectService.getUserProjects(this.myAccount!.username).subscribe(data => this.myOwnProjects = data.filter((project) => project.role == 'leader'));
  }

  checkFollow(username: string): void {
    this.userService.getUserFollowing().subscribe(users => {
      let usernames = users.map(user => user.username);
      this.isFollowed = usernames.includes(username);
    }
      
    )
  }
  followButtonClicked(): void {
    //ako ga pratim, unfollow, ako ne, follow
    if (this.isFollowed) {
      this.userService.unfollow(this.user!.username);
      this.checkFollow(this.user!.username);
    }
    else {
      this.userService.follow(this.user!.username);
      this.checkFollow(this.user!.username);
    }
    console.log("Follow button clicked!")
  }

  sortData(sort: Sort) {
    const data = this.projects;
    if (!sort.active || sort.direction === '') {
      this.sortedProjects = data;
      return;
    }
    console.log(this.projects);

    this.sortedProjects = data.sort((a, b) => {
      const isAsc = sort.direction === 'asc';
      switch (sort.active) {
        case 'title':
          return compare(a.projectName, b.projectName, isAsc);
        case 'date':
          return compare(a.dateCreated!, b.dateCreated!, isAsc);
        case 'memberLimit':
          return compare(a.memberLimit, b.memberLimit, isAsc);
        
        default:
          return 0;
      }
    });
  }
}

function compare(a: number | string |Date, b: number | string | Date, isAsc: boolean) {
  return (a < b ? -1 : 1) * (isAsc ? 1 : -1);
}