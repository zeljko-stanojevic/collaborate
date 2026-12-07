import { Component, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder,FormControl, FormGroup, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { UserService } from 'src/app/services/user.service';
import { Router } from '@angular/router';
import { User } from 'src/app/models/user';


const passwordsMustMatch: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.get('password');
  const apassword = control.get('apassword');
  return password && apassword && password.value !== apassword.value ? { passwordsDontMatch: true } : null;
}

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})

export class RegisterComponent implements OnInit {

  
  register: FormGroup = new FormGroup({
   username: new FormControl('', [Validators.required,
    Validators.minLength(4)]),
   email:new FormControl('', [Validators.required, Validators.email]),
   password: new FormControl('', [Validators.required, 
    Validators.minLength(8)]),
   firstName: new FormControl('', [Validators.required, Validators.pattern('[a-zA-ZčćžšđČĆŽŠĐ]*')]),
   lastName: new FormControl('', [Validators.required, Validators.pattern('[a-zA-ZčćžšđČĆŽŠĐ]*')]),
   apassword: new FormControl('', [Validators.required]),
   description: new FormControl(''),
   isPublic: new FormControl(false),
   isRecommendable: new FormControl(false)
  }, {validators: passwordsMustMatch});


  constructor(
        private userService: UserService,
        private router: Router) { }

  ngOnInit(): void {
  }

  get username() {
    return this.register.get('username')
  }

  get email() {
    return this.register.get('email')
  }

  get firstName() {
    return this.register.get('firstName')
  }

  get lastName() {
    return this.register.get('lastName')
  }

  get password() {
    return this.register.get('password')
  }

  get apassword() {
    return this.register.get('apassword')
  }

  onSubmit(): void {
    if (this.register.value.password != this.register.value.apassword) {
      alert("Passwords do not match!");
      return;
    }
    var user: User = {
      username:this.register.get('username')!.value,
      password: this.register.get('password')!.value,
      email:this.register.get('email')!.value,
      firstName: this.register.get('firstName')!.value,
      lastName: this.register.get('lastName')!.value,
      description: this.register.get('description')!.value,
      isPublic: this.register.get('isPublic')!.value,
      isRecommendable: this.register.get('isRecommendable')!.value,
      isArchived: false
    }

    this.userService.register(user).subscribe(
      data => {
       if (data.username == user.username ) {
        alert("Uspesna registracija, možete da se prijavite!");
        this.router.navigate(['/login']);
       }
       
       else alert("Neuspesna registracija");
       
      }
    );   
  }
}
