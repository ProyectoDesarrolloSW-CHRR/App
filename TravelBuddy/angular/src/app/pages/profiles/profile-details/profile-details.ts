import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProfileService, PublicProfileDTO } from 'src/app/proxy/profiles';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { environment } from 'src/environments/environment';
import { AuthService, ConfigStateService } from '@abp/ng.core';

@Component({
  selector: 'app-profile-details',
  imports: [CommonModule],
  templateUrl: './profile-details.html',
  styleUrls: ['./profile-details.scss'],
})
export class ProfileDetails implements OnInit {

  user?: PublicProfileDTO;
  photoUrl?: string;
  uploading = false;
  error?: string;

  currentUser: any;

  constructor(
    private config: ConfigStateService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private profileService: ProfileService,
    private http: HttpClient
  ) {}

  ngOnInit(): void {
    this.currentUser = this.config.getOne("currentUser")

    if (!this.currentUser) this.authService.navigateToLogin()

    this.route.params.subscribe(params => {
      const userName = params['userName'];

      this.profileService.getProfileByUserName(userName).subscribe({
        next: user => {
          this.user = user;
          this.photoUrl = user.profilePhoto
            ? `${environment.apis.default.url}/api/profile/photo/${user.id}`
            : 'assets/images/default-avatar.png';
        },
        error: () => this.error = 'No se pudo cargar el perfil'
      });
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) {
      return;
    }

    const file = input.files[0];

    if (!['image/png', 'image/jpeg'].includes(file.type)) {
      this.error = 'Solo se permiten imágenes PNG o JPG';
      return;
    }

    const formData = new FormData();
    formData.append('file', file);

    this.uploading = true;

    this.http.post(
      `${environment.apis.default.url}/api/profile/upload-photo`,
      formData
    ).subscribe({
      next: () => {
        this.photoUrl = `${environment.apis.default.url}/api/profile/photo/${this.user.id}?t=${Date.now()}`;
        this.uploading = false;
      },
      error: () => {
        this.error = 'Error al subir la imagen';
        this.uploading = false;
      }
    });
  }
}