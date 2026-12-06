import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-custom-account-layout',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './custom-account-layout.html',
  styleUrl: './custom-account-layout.scss',
})
export class CustomAccountLayout {}
