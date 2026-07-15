import { Component } from '@angular/core';
import { NavMenuIcon } from '../shared/icons/nav-menu-icon/nav-menu-icon';

@Component({
  selector: 'app-navbar',
  imports: [NavMenuIcon],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss'
})
export class Navbar {
  mobileMenuOpen = false;

  toggleMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }
}
