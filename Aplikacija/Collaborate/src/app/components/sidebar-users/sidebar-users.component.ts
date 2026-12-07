import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MatTabGroup } from '@angular/material/tabs';
import { User } from 'src/app/models/user';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-sidebar-users',
  templateUrl: './sidebar-users.component.html',
  styleUrls: ['./sidebar-users.component.scss']
})
export class SidebarUsersComponent implements OnInit, AfterViewInit {

  @ViewChild('tabs') tabGroup: MatTabGroup | undefined;
  followers: User[] = [];
  following: User[] = [];
  selectedValue: string = "search";
  tabIndex = 0;
  constructor(private userService: UserService) { }

  ngOnInit(): void {
    this.loadFollowing();
    this.loadFollowers();
  }

  ngAfterViewInit(): void {
    
  }

  loadFollowing() : void {
    this.userService.getUserFollowing().subscribe(data => this.following = data);
  }

  loadFollowers() : void {
    this.userService.getUserFollowers().subscribe(data => this.followers = data);
  }

  changeTab(): void {
    switch (this.selectedValue) {
      case 'search':
        this.tabIndex = 0;
        break;
      case 'followers':
        this.tabIndex = 1;
        break;
      case 'following':
        this.tabIndex = 2;
        break;
      default:

    }
  }
}
