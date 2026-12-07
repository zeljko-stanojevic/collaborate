import { Component, OnInit, AfterViewInit, ViewChild, ElementRef, OnDestroy, Input } from '@angular/core';
import { Tag } from '../../models/tag';
import { TagService } from 'src/app/services/tag.service';
import { debounceTime, fromEvent, map, switchMap, filter, Observable, Subscription } from 'rxjs';
import { UserService } from 'src/app/services/user.service';
import { User } from 'src/app/models/user';
import { FormControl } from '@angular/forms';

@Component({
  selector: 'app-user-search',
  templateUrl: './user-search.component.html',
  styleUrls: ['./user-search.component.scss']
})
export class UserSearchComponent implements OnInit, OnDestroy {
  @Input()
  usernameOnly: boolean = true;

  @Input()
  embed: boolean = false;

  
  selectedTags: Tag[] = [];
  tags: Tag[] = [];
  users: User[] = [];
  userSearchInput = new FormControl();
  userSearchSub?: Subscription;
  
  constructor(private userService: UserService,
    private tagService: TagService) { }

  ngOnInit(): void {
    this.loadTags();
    //this.findUsers();
    this.userSearchSub = this.userSearchInput.valueChanges.pipe(
      debounceTime(500),
      filter((txt: string) => (txt.length >= 3 && txt.charAt(txt.length - 1) != ' ')),
      switchMap((keywords: string) => this.userService.searchUsers(
        (keywords.replaceAll(' ', '+')),
        (this.selectedTags.map(tags => tags.tagName))
      ))).subscribe(users => {
        this.users = users;
        this.getTags()
      });
  }

  ngOnDestroy() {
    this.userSearchSub?.unsubscribe();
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

  getTags(): void {
    this.users.forEach(element => {
      this.tagService.getUserTags(element.username).subscribe(data => element.tags = data);
    });
  }
}
