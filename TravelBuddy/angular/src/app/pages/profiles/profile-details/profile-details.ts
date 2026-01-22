import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ProfileService } from 'src/app/proxy/profiles';

@Component({
  selector: 'app-profile-details',
  imports: [RouterModule],
  templateUrl: './profile-details.html',
  styleUrl: './profile-details.scss'
})
export class ProfileDetails implements OnInit {
  user: any;

  constructor(
    private profileAppService: ProfileService,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {

    this.route.params.subscribe(params => {
      const userName = params['userName'];

      this.profileAppService.getProfileByUserName(userName).subscribe(u => {
        this.user = u
        console.log(u)
      })      
    })

  }
}
