import { AfterViewInit, Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Project } from 'src/app/models/project';
import { ProjectService } from 'src/app/services/project.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';

@Component({
  selector: 'app-new-project',
  templateUrl: './new-project.component.html',
  styleUrls: ['./new-project.component.scss']
})
export class NewProjectComponent implements OnInit, AfterViewInit {

  selectedProject: Project | null = null;
  project: FormGroup = new FormGroup({
    title: new FormControl(),
    description: new FormControl(),
    limit: new FormControl(),
    isPrivate: new FormControl()
  })
  constructor(private projectService: ProjectService,
    private router: Router,
    private route: ActivatedRoute) {
      const isEdit = this.route.snapshot.paramMap.get('isEdit') === 'true';
      console.log(isEdit);
      if (isEdit)
        this.selectedProject = this.router.getCurrentNavigation()!.extras!.state!['project'];
        console.log(this.selectedProject)
     }

  ngOnInit(): void {
    if (this.selectedProject != null) {
      this.project.setValue({
        title: this.selectedProject.projectName,
        description: this.selectedProject.description,
        limit: this.selectedProject.memberLimit,
        isPrivate:this.selectedProject.isPrivate
      })
    }
  }

  ngAfterViewInit(): void {
    
  }

  onSubmit(): void {
    
    if (this.selectedProject !== null) {
      this.selectedProject.projectName = this.project.value.title;
      this.selectedProject.description = this.project.value.description;
      this.selectedProject.memberLimit = this.project.value.limit;
      this.selectedProject.isPrivate = this.project.value.isPrivate;
      this.projectService.editProject(this.selectedProject);
      this.router.navigate(['/dashboard']);
    }
    else {
      var project: Project = {
        id: "",
        projectName: this.project.value.title,
        description: this.project.value.description,
        memberLimit: this.project.value.limit,
        isPrivate: true
      }
      this.projectService.addProject(project).subscribe(data => {
        this.router.navigate(['/dashboard']);
      })
    }
    
  }

  abort() {
    this.router.navigate(['/dashboard']);
  }
}
