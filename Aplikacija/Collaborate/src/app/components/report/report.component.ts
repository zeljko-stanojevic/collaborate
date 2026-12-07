import { FocusMonitor } from '@angular/cdk/a11y';
import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { Issue } from 'src/app/models/issue';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { UserService } from 'src/app/services/user.service';

@Component({
  selector: 'app-report',
  templateUrl: './report.component.html',
  styleUrls: ['./report.component.scss']
})
export class ReportComponent implements OnInit {

  constructor(private userService: UserService,
    private router: Router,
    private tokenService: TokenStorageService) { }

  issue: FormGroup = new FormGroup({
    subject: new FormControl(),
    content: new FormControl(),
    isUrgent: new FormControl()
  })
  ngOnInit(): void {
  }

  onSubmit() {
    let user = this.tokenService.getUser()
    if (user == null)
      return;
    let issue: Issue = {
      source: user.username,
      subject: this.issue.value.subject,
      content: this.issue.value.content,
      isUrgent: this.issue.value.isUrgent
    }

    this.userService.reportIssue(issue).subscribe(resp => {
      if (resp) {
        alert("Successfully reported!")
      } else {
        alert("Problem reporting issue, please try later!")
      }
      this.router.navigate(['/dashboard'])
    })
  }
}
