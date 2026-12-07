import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { UserService } from 'src/app/services/user.service';
import { TokenStorageService } from 'src/app/services/token-storage.service';
import { Router } from '@angular/router';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {

  login: FormGroup = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, 
      Validators.minLength(8)])
  });
  
  constructor(
    private userService: UserService,
    private tokenService: TokenStorageService,
    private router: Router) { }

  ngOnInit(): void {
    //proveri da li ima validan token u storage-u, ako da onda ga rutiraj odmah na dashboard
  }

  get email() {
    return this.login.get('email');
  }

  get password() {
    return this.login.get('password');
  }

  onSubmit(): void {
    var username:string = "";
    var email = this.login.get('email')!.value;
    var password = this.login.get('password')!.value;
    this.userService.login(username, email, password).subscribe(
      data => {
        this.tokenService.saveToken(data.accessToken);
        console.log(data.accessToken);
        this.tokenService.saveUser(data.user);
        console.log(data.user);
        this.router.navigate(['/dashboard']);
      }
    );
  }
}
