import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Navbar } from '../../components/navbar/navbar';

@Component({
  selector: 'app-custom-layout',
  imports: [RouterOutlet, Navbar],
  templateUrl: './custom-layout.html',
  styleUrl: './custom-layout.scss'
})
export class CustomLayout {

}
