import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Issue } from 'src/app/models/issue';
import { User } from 'src/app/models/user';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-admin-board',
  templateUrl: './admin-board.component.html',
  styleUrls: ['./admin-board.component.scss']
})
export class AdminBoardComponent implements OnInit {

  user: User | null;
  issues: Issue[] = [];
  constructor(private tokenService: TokenStorageService,
    private userService: UserService,
    private router: Router) {
    this.user = tokenService.getUser();
   }

  ngOnInit(): void {
    if (this.user == null || this.user?.role != "Administrator") {
      alert("You are not permmited to be on this page!")
      this.router.navigate(['/login']);
    }
    else {
      this.getNotifications()
    }
  }

  getNotifications() {
    this.userService.getIssues().subscribe(data => this.issues = data);
  } 

}
