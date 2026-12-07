import { Component, OnInit } from '@angular/core';
import { ProjectService } from 'src/app/services/project.service';
import { Project } from 'src/app/models/project';

@Component({
  selector: 'app-projects-list',
  templateUrl: './projects-list.component.html',
  styleUrls: ['./projects-list.component.scss']
})
export class ProjectsListComponent implements OnInit {

  projects: Project[] = [];

  projectTags: string[] = [
    'Glavni tag',
    'Tag1',
    'Tag2',
    'Tag3'
  ];

  constructor(private projectService: ProjectService) { }

  ngOnInit(): void {
    this.getPublicProjects();
  }

  getPublicProjects(): void {
    this.projectService.getPublicProjects().subscribe(projects => this.projects = projects);
  }
}
