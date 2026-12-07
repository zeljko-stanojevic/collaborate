import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AppRoutingModule } from './app-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { AppComponent } from './app.component';
import { FormsModule } from '@angular/forms';

import { MaterialModule } from './material/material.module';
import { LandingPageComponent } from './components/landing-page/landing-page.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { SettingsComponent } from './components/settings/settings.component';
import { ProjectsListComponent } from './components/projects-list/projects-list.component';
import { ReportComponent } from './components/report/report.component';

import { NewProjectComponent } from './components/new-project/new-project.component';
import { AddTaskComponent } from './components/add-task/add-task.component';
import { SearchComponent } from './components/search/search.component';

import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { HttpClient } from '@angular/common/http';
import { getInterpolationArgsLength } from '@angular/compiler/src/render3/view/util';
import { AdminBoardComponent } from './components/admin-board/admin-board.component';
import { UserSearchComponent } from './components/user-search/user-search.component';
import { ProjectDisplayComponent } from './components/project-display/project-display.component';
import { AdminUsersComponent } from './components/admin-users/admin-users.component';
import { AdminProjectsComponent } from './components/admin-projects/admin-projects.component';
import { UserProfileComponent } from './components/user-profile/user-profile.component';
import { SidebarUsersComponent } from './components/sidebar-users/sidebar-users.component';
import { HeaderLessTabsDirective } from './directives/header-less-tabs.directive';
import { InvitesComponent } from './components/invites/invites.component';





@NgModule({
  declarations: [
    AppComponent,
    LandingPageComponent,
    LoginComponent,
    RegisterComponent,
    DashboardComponent,
    SettingsComponent,
    ProjectsListComponent,
    ReportComponent,
    NewProjectComponent,
    AddTaskComponent,
    SearchComponent,
    AdminBoardComponent,
    UserSearchComponent,
    ProjectDisplayComponent,
    AdminUsersComponent,
    AdminProjectsComponent,
    UserProfileComponent,
    SidebarUsersComponent,
    HeaderLessTabsDirective,
    InvitesComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    AppRoutingModule,
    ReactiveFormsModule,
    HttpClientModule,
    MaterialModule,
    FormsModule,

    TranslateModule.forRoot({
      loader: {
        provide:TranslateLoader,
        useFactory: httpTranslateLoader,
        deps: [HttpClient]

      }
    })
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
export function httpTranslateLoader(http: HttpClient) {
  return new TranslateHttpLoader(http);
}