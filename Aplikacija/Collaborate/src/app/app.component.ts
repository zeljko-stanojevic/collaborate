import { Component } from '@angular/core';
import { TranslateDefaultParser, TranslateService } from '@ngx-translate/core';
import { User } from './models/user';
import { TokenStorageService } from './services/token-storage.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title: string = 'Collaborate';
  selectedVal: string = 'rs';
  user:User | null;
  constructor(
    public translate: TranslateService,
    private tokenService:TokenStorageService)
    {
      translate.addLangs(['en','rs']);
      translate.setDefaultLang('rs');
      this.user = this.tokenService.getUser();
    }

    isAdmin(): boolean {
      this.user = this.tokenService.getUser()
      if (this.user != null && this.user.role == "Administrator") {
        return true;
      }
      else {
        return false;
      }
    }

    switchLanguage(lang: string) {
      this.translate.use(lang);
    }

    onValChange(val: string) {
      console.log(val);
      this.selectedVal = val;
      this.switchLanguage(val);
    }

    swapStyleSheet(sheet: string) {
      document.getElementById('pagestyle')!.setAttribute('href', sheet);
    }
}
