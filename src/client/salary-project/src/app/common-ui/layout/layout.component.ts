import { Component } from '@angular/core';
import {Sidebar} from '../sidebar/sidebar.component';
import {RouterOutlet} from '@angular/router';
import {AppbarComponent} from '../appbar/appbar.component';

@Component({
  selector: 'app-layout',
  imports: [
    Sidebar,
    RouterOutlet,
    AppbarComponent
  ],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss'
})
export class LayoutComponent {

}
