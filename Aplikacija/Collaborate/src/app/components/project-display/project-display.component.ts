import { Component, OnInit, Input, AfterViewInit } from '@angular/core';
import { Project } from 'src/app/models/project';
import { ProjectService } from 'src/app/services/project.service';
import { Quest } from 'src/app/models/quest';
import { QuestService } from 'src/app/services/quest.service';
import { MatTreeNestedDataSource } from '@angular/material/tree';
import { NestedTreeControl } from '@angular/cdk/tree';
import { concatMap, map, Subscription } from 'rxjs';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { User } from 'src/app/models/user';
import { Invite } from 'src/app/models/invite';
import { TagService } from 'src/app/services/tag.service';
import { Tag } from 'src/app/models/tag';
import { Sort } from '@angular/material/sort';
import { compileDeclareClassMetadata } from '@angular/compiler';

import { Router } from '@angular/router';

@Component({
  selector: 'app-project-display',
  templateUrl: './project-display.component.html',
  styleUrls: ['./project-display.component.scss']
})
export class ProjectDisplayComponent implements OnInit, AfterViewInit {

  //možda nije potrebno??
  private projSub: Subscription;

  selectedProject: Project | undefined;
  quests: Quest[] = [];
  questsExpanded: boolean[] = [];
  
  requests: Invite[] = [];
  allTags: Tag[] = [];
  menuTags: Tag[] = [];
  projectTags: Tag[] = [];
  recommendations: User[] = [];
  members: User[] = [];
  sortedMembers: User[] = [];

  user: User | null;
  role: string = "";

  constructor(private projectService: ProjectService,
    private questService: QuestService,
    private tokenService: TokenStorageService,
    private tagService: TagService,
    private router: Router) {
      this.user = this.tokenService.getUser()
      this.projSub = this.projectService.getUpdate().subscribe(
        msg => {
          this.loadSelectedProjectAndQuests(msg);
          this.getRoleOnProject(msg);
          this.getRequests(msg);
          this.loadTags();
          this.getTags(msg);
          this.getMembers(msg);
        }
      );
  }
  ngOnInit(): void {}
  ngAfterViewInit(): void {}

  loadSelectedProjectAndQuests(projId: string): void {
    this.projectService.getProject(projId).pipe(
      map(p => this.selectedProject = p),
      concatMap( proj => this.questService.getSubquests(proj.id, proj.id))
    ).subscribe(xd => {
      this.quests = xd;
      this.questsExpanded = Array(this.quests.length).fill(false);
    });
  }

  hasNestedChild = (index: number, node: Quest) => node.hasSubtasks;
  isTopLevelNode = (index: number, node: Quest) => this.quests.includes(node);
  hasNestedChild2(node: Quest) { return node.hasSubtasks && node.children != []; }


  descendantsAllSelected(node: Quest): boolean {
    if(node.children != []) {
      if(node.children.every(c => c.isCompleted === true)) {
        node.isCompleted = true;
        return true;
      }
    }
    return false;
  }

  descendantsPartiallySelected(node: Quest): boolean {
    if(!node.hasSubtasks) {
      return false;
    }
    return node.children.filter( c => c.isCompleted).length > 0 && !node.isCompleted;
  }

  questSelectionToggle(node: Quest, completed: boolean) {
    node.isCompleted = completed;
    if(node.hasSubtasks) {
      node.children.forEach(c => c.isCompleted = completed);
    }
  }
  questExpansionToggle(index: number) {
    this.questsExpanded[index] = !this.questsExpanded[index];
  }

  isExpanded(index: number): boolean {
    return this.questsExpanded[index];
  }

  questAllSubtasksCompleted(node: Quest) {
    node.isCompleted = node.hasSubtasks != false && node.children.every(sub => sub.isCompleted);
  }

  saveChanges() {
    if(this.quests.length > 0)
    {
      this.quests.forEach( quest => {
        this.questService.editQuest(quest, this.selectedProject!.id);
        if(quest.hasSubtasks)
        {
          quest.children.forEach( child => {
            this.questService.editQuest(child, this.selectedProject!.id);
            
          })
        }
      });
    }
  }




  // ŽELJKO DEO
  deleteTask(parent: string, toDelete: string) {
    this.questService.deleteQuest(this.selectedProject!.id, toDelete);
    if (parent == "") {
      this.quests = this.quests.filter(x => x.id != toDelete);
    }
    else {
      var parentQuest = this.quests.find(x => x.id == parent);
      if (parentQuest !== null) {
        parentQuest!.children! = parentQuest!.children.filter(x => x.id != toDelete);
      }
    }
  }

  getRoleOnProject(projectId: string) {
    this.projectService.getRoleOnProject(projectId, this.user!.username).subscribe(data => {this.role = data.role; console.log(data)});
  }

  getRequests(projectId: string) {
    this.projectService.getRequests(projectId).subscribe(data => {this.requests = data; console.log(data)});
  }

  reply(response: boolean, username: string) {
    this.projectService.replyToRequest(username, this.selectedProject!.id, response);
    this.requests = this.requests.filter(x => x.username != username);
  }

  loadTags(): void {
    this.tagService.getAllTags()
    .subscribe(tags => this.allTags = tags);
  }

  getMembers(projectId: string) {
    this.projectService.getProjectMembers(projectId).subscribe(data => this.members = data);
  }

  getTags(projectId: string) {
    this.tagService.getProjectTags(projectId).subscribe(tags => this.projectTags = tags);
  }

  updateMenuTags() {
    this.menuTags = this.allTags.filter(x => !this.projectTags.some(y => y.tagName == x.tagName))
  }

  removeTag(tag: Tag) {
    const index = this.projectTags.indexOf(tag);
    if (index >= 0) {
      this.projectTags.splice(index, 1);
    }
    this.updateMenuTags();
  }

  addTag(tag: Tag) {
    if(!this.projectTags.includes(tag)) {
      this.projectTags.push(tag);
    }
    this.updateMenuTags();
  }

  submitTags() {
    this.tagService.updateProjectTags(this.selectedProject!.id,this.projectTags.map(x => x.tagName));
  }

  getRecommendations() {                                                //this.allTags.filter(x => !this.projectTags.some(y => y.tagName == x.tagName))
    this.projectService.getProjectRecommendations(this.selectedProject!.id).subscribe(data => this.recommendations = data.filter(x => !this.members.some(y => y.username == x.username)));
  }

  sortData(sort:Sort) {
    const data = this.members;
    if (!sort.active || sort.direction === '') {
      this.sortedMembers = data;
      return;
    }

    this.sortedMembers = data.sort((a, b) => {
      const isAsc = sort.direction === 'asc';
      switch(sort.active) {
        case 'username':
          return compare(a.username, b.username, isAsc);
        case 'creationDate':
          return compare(a.creationDate!, b.creationDate!, isAsc);
        case 'firstName':
          return compare(a.firstName, b.firstName, isAsc);
        case 'lastName':
          return compare(a.lastName, b.lastName, isAsc);
        case 'role':
          return compare(a.role!, b.role!, isAsc);
        case 'email':
          return compare(a.email, b.email, isAsc);
        default:
          return 0;
      }
    })

  }

  promoteToLeader(username: string) {
    this.projectService.changeProjectLeader(this.selectedProject!.id, username);
  }

  kickFromProject(username: string) {
    this.projectService.kickUserFromProject(this.selectedProject!.id, username);
  }

  navigateToEdit() {
    this.router.navigate(['newproject', true], {state:{project: this.selectedProject!}})
  }
  
}

function compare(a: number | string | Date, b: number | string | Date, isAsc: boolean) {
  return (a < b ? -1 : 1) * (isAsc ? 1 : -1);
}










































  // ZAMENITI SA REALNIM QUEST PODACIMA AKO ZNAŠ KAKO !!!!!!! TREBA DA SE UČITAJU DOLE!!
  // projectQuests: Quest[] = [
  //   {
  //     id: "prvi",
  //     title: "naslov",
  //     description: "opis",
  //     isCompleted: false,
  //     contribution: 0,
  //     hasSubtasks: true,
  //     dateCreated: undefined,
  //     children: [
  //       {
  //         id: "prvi_sub",
  //         title: "naslov_sub",
  //         description: "opis_1",
  //         isCompleted: false,
  //         contribution: 0,
  //         hasSubtasks: false,
  //         dateCreated: undefined,
  //         children: []
  //       },
  //       {
  //         id: "drugi_sub",
  //         title: "naslov_sub2",
  //         description: "opis_2",
  //         isCompleted: false,
  //         contribution: 0,
  //         hasSubtasks: false,
  //         dateCreated: undefined,
  //         children: []
  //       }
  //     ]
  //   },
  //   {
  //     id: "drugi",
  //     title: "naslov2",
  //     description: "opis3",
  //     isCompleted: false,
  //     contribution: 0,
  //     hasSubtasks: true,
  //     dateCreated: undefined,
  //     children: [
  //       {
  //         id: "drugi-prvi_sub",
  //         title: "naslov_sub4",
  //         description: "opis_5",
  //         isCompleted: false,
  //         contribution: 0,
  //         hasSubtasks: false,
  //         dateCreated: undefined,
  //         children: []
  //       },
  //       {
  //         id: "drugi-drugi_sub",
  //         title: "naslov_sub22",
  //         description: "opis_40",
  //         isCompleted: false,
  //         contribution: 0,
  //         hasSubtasks: false,
  //         dateCreated: undefined,
  //         children: []
  //       }
  //     ]
  //   }
  // ]