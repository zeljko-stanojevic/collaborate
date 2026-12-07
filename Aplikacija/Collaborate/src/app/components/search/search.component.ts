import { Component, OnInit } from '@angular/core';
import { Tag } from '../../models/tag';
import { TagService } from 'src/app/services/tag.service';
import { Project } from 'src/app/models/project';
import { ProjectService } from 'src/app/services/project.service';
import { debounceTime, fromEvent, map, switchMap, filter, Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-search',
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.scss']
})
export class SearchComponent implements OnInit {

  selectedTags: Tag[] = [];
  tags: Tag[] = [];
  projects: Project[] = [];

  constructor(private tagService: TagService, 
    private projectService: ProjectService) {
  }

  ngOnInit(): void {
    this.loadTags();
    this.findProjects();
  }

  loadTags(): void {
    this.tagService.getAllTags()
    .subscribe(tags => this.tags = tags);
  }

  addTag(tag: Tag): void {
    if(!this.selectedTags.includes(tag)) {
      this.selectedTags.push(tag);
    }
    console.log(this.tags);
    console.log(this.selectedTags);
  }

  removeTag(tag: Tag): void {
    const index = this.selectedTags.indexOf(tag);
    if( index >= 0) {
      this.selectedTags.splice(index, 1);
    }
  }

  findProjects(): void {
    const inputElement = document.querySelector('.search-form-field-input')!;
    fromEvent(inputElement, "input").pipe(
      debounceTime(500),
      map((ev: Event) => (<HTMLInputElement>ev.target).value),
      filter((txt: string) => (txt.length >= 3 && txt.charAt(txt.length - 1) != ' ')),
      switchMap((keywords: string) => this.projectService.searchProjects(
        (keywords.replaceAll(' ', '+')), 
        (this.selectedTags.map(tags => tags.tagName))
      ))
    ).subscribe(proj => {
      this.projects = proj;
      this.getProjectTags();
    });
  }

  requestToJoin(projectId: string) {
    this.projectService.requestToJoin(projectId);
  }

  getProjectTags() {
    this.projects.forEach(element => {
      this.tagService.getProjectTags(element.id).subscribe(data => element.tags = data);
    })
  }
}
