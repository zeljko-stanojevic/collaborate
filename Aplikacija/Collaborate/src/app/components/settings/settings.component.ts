import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Tag } from 'src/app/models/tag';
import { User } from 'src/app/models/user';
import { TagService } from 'src/app/services/tag.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { UserService } from 'src/app/services/user.service';

const passwordsMustMatch: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('newPassword');
  const apassword = control.get('newPasswordConfirm');
  return password && apassword && password.value !== apassword.value ? { passwordsDontMatch: true } : null;
}

@Component({
  selector: 'app-settings',
  templateUrl: './settings.component.html',
  styleUrls: ['./settings.component.scss']
})
export class SettingsComponent implements OnInit {

  user: User | null;
  allTags: Tag[] = [];
  menuTags: Tag[] = [];
  userTags: Tag[] = [];
  personalInfo: FormGroup;
  privacy: FormGroup;

  constructor(private _formBuilder: FormBuilder,
    private tokenService: TokenStorageService,
    private userService: UserService,
    private router: Router,
    private tagService: TagService) { 
      this.user = tokenService.getUser();

      this.personalInfo = this._formBuilder.group({
        username: [this.user?.username, [Validators.required, Validators.minLength(4)]],
        firstName: [this.user?.firstName, [Validators.required, Validators.pattern('[a-zA-ZčćžšđČĆŽŠĐ]*')]],
        lastName: [this.user?.lastName, [Validators.required, Validators.pattern('[a-zA-ZčćžšđČĆŽŠĐ]*')]],
        email: [this.user?.email, [Validators.required, Validators.email]],
        description: this.user?.description
      });

      this.privacy = this._formBuilder.group({
        isPublic: this.user?.isPublic,
        isRecommendable: this.user?.isRecommendable
      });
    }

  passwordSettings: FormGroup = new FormGroup({
    oldPassword: new FormControl('', [Validators.required, 
      Validators.minLength(8)]),
    newPassword: new FormControl('', [Validators.required, 
      Validators.minLength(8)]),
    newPasswordConfirm: new FormControl('', [Validators.required, 
      Validators.minLength(8)])
  }, {validators: passwordsMustMatch});

  ngOnInit(): void {
    this.loadTags();
    this.getTags(this.user!.username);
  }

  loadTags(): void {
    this.tagService.getAllTags()
    .subscribe(tags => this.allTags = tags);
  }

  getTags(username: string) {
    this.tagService.getUserTags(username).subscribe(tags => this.userTags = tags);
  }

  updateMenuTags() {
    this.menuTags = this.allTags.filter(x => !this.userTags.some(y => y.tagName == x.tagName))
  }

  removeTag(tag: Tag) {
    const index = this.userTags.indexOf(tag);
    if (index >= 0) {
      this.userTags.splice(index, 1);
    }
    this.updateMenuTags();
  }

  addTag(tag: Tag) {
    if(!this.userTags.includes(tag)) {
      this.userTags.push(tag);
    }
    this.updateMenuTags();
  }

  submitPersonalInfoChanges() {
    console.log("Submit personal info.")
    if (this.user == null)
      return;
    var oldUsername = this.user.username;
    this.user.username = this.personalInfo.value.username;
    this.user.firstName = this.personalInfo.value.firstName;
    this.user.lastName = this.personalInfo.value.lastName;
    this.user.email = this.personalInfo.value.email;
    this.user.description = this.personalInfo.value.description;
    
    if (oldUsername != this.user.username)
    {
      if(confirm("Since you are changing your username, we will have to sign you out, is that OK?")) {
        this.userService.editUser(this.user).subscribe(user => this.user = user);
        this.tokenService.signOut();
        this.router.navigate(['/login'])
      }
      else return;
    }
    else {
      this.tokenService.saveUser(this.user)
      this.userService.editUser(this.user).subscribe(user => this.user = user);
    }
    
    
  }

  submitPasswordChange() {
    if (this.passwordSettings.value.newPasswordConfirm != this.passwordSettings.value.newPassword)
    {
      alert("Your passwords do not match!");
      return;
    }
    this.userService.changePassword(this.passwordSettings.value.oldPassword, this.passwordSettings.value.newPassword, this.user!.username);
  }

  submitPrivacySettings() {
    if (this.user == null)
      return;
    this.user.isPublic = this.privacy.value.isPublic;
    this.user.isRecommendable = this.privacy.value.isRecommendable;
    this.tokenService.saveUser(this.user)
    console.log(this.user)
    this.userService.editUser(this.user).subscribe(user => this.user = user);
  }

  submitTags() {
    this.tagService.updateUserTags(this.userTags.map(x => x.tagName));
  }

  deleteProfile() {
    console.log("Delete profile.")
    this.userService.deleteAccount(this.user!.username)
    this.tokenService.signOut();
  }

  archiveProfile() {
    console.log("Archive profile")
  }

  get username() {
    return this.personalInfo.get('username')
  }

  get email() {
    return this.personalInfo.get('email')
  }

  get firstName() {
    return this.personalInfo.get('firstName')
  }

  get lastName() {
    return this.personalInfo.get('lastName')
  }

  get oldPassword() {
    return this.passwordSettings.get('oldPassword')
  }

  get newPassword() {
    return this.passwordSettings.get('newPassword')
  }

  get newPasswordConfirm() {
    return this.passwordSettings.get('newPasswordConfirm')
  }
}
