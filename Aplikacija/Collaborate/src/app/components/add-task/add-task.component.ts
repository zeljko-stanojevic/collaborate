import { Component, Input, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { ActivatedRoute, Route, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { Project } from 'src/app/models/project';
import { Quest } from 'src/app/models/quest';
import { ProjectService } from 'src/app/services/project.service';
import { QuestService } from 'src/app/services/quest.service';
import { map, concatMap } from 'rxjs';

@Component({
  selector: 'app-add-task',
  templateUrl: './add-task.component.html',
  styleUrls: ['./add-task.component.scss']
})
export class AddTaskComponent implements OnInit {

  //private projSub: Subscription;
  selectedProject: Project | undefined;

  selectedProjectID: string | null = "";

  quests: Quest[] = [];

  questF: FormGroup = new FormGroup({
    questName: new FormControl(),
    questDescription: new FormControl()
  })


  routeQuestId?: string | null;
  edit: boolean = false;

  editQuest: Quest | undefined; 
  parentQuest: Quest | undefined;
  

  constructor(private questService: QuestService,
    private projectService: ProjectService,
    private router: Router,
    private route: ActivatedRoute) {
      
      // this.projSub = this.projectService.getUpdate().subscribe(msg => this.loadSelectedProjectAndQuests(msg));
      this.selectedProjectID = this.route.snapshot.paramMap.get('projID');
      this.loadSelectedProjectAndQuests(this.selectedProjectID!);
      
    }

  ngOnInit(): void {
    
  }

  loadSelectedProjectAndQuests(projId: string): void {
    this.projectService.getProject(projId).pipe(
      map(p => this.selectedProject = p),
      concatMap( proj => this.questService.getSubquests(proj.id, proj.id))
    ).subscribe(xd => {
      this.quests = xd;
      this.edit = this.route.snapshot.paramMap.get('edit') == 'edit';
      if(this.edit) {
        this.routeQuestId = this.route.snapshot.paramMap.get('questId');
        this.editQuest = this.quests.find(q => q.id == this.routeQuestId);
        if(this.editQuest == undefined) {
          this.quests.forEach(q => {
            let sub = q.children.find(sub => sub.id == this.routeQuestId);
            if(sub) {
              this.editQuest = sub;
              if(this.edit) {
                this.questF.setValue({questName: this.editQuest!.title, questDescription: this.editQuest!.description});
              }
            }
          })
        }
      } else {
        this.parentQuest = this.quests.find(q => q.id == this.route.snapshot.paramMap.get('parentId'));
      }
    });
  }


  onSubmit(): void {
    if(this.edit == true) {
      this.editQuest!.title = this.questF.value.questName;
      this.editQuest!.description = this.questF.value.questDescription;  
      this.questService.editQuest(this.editQuest!, this.selectedProject!.id);
      return;
    }
      var quest: Quest = {
        id: "",
        title: this.questF.value.questName,
        description: this.questF.value.questDescription,
        isCompleted: false,
        hasSubtasks: false,
        children: []
      }
      if(this.parentQuest != undefined) {
        this.questService.createQuest(quest, this.selectedProjectID!, this.parentQuest.id).subscribe();
      } else {
        this.questService.createQuest(quest, this.selectedProjectID!, this.selectedProjectID!).subscribe();
      }
      // this.questService.createQuest(quest, this.selectedProjectID!, this.selectedProjectID!).subscribe();   
    this.router.navigate(['/dashboard']);
  }
}
