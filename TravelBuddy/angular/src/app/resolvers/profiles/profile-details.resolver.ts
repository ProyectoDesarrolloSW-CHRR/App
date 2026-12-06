import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { catchError, EMPTY } from 'rxjs';
import { ProfileService, PublicProfileDTO } from 'src/app/proxy/profiles';

export const profileDetailsResolver: ResolveFn<PublicProfileDTO> = (route) => {
  const profileService = inject(ProfileService);
  const router = inject(Router);
  const userName = route.paramMap.get('userName');

  if (!userName) {
    router.navigate(['/404']);
    return EMPTY;
  }

  return profileService.getProfileByUserName(userName, { skipHandleError: true }).pipe(
    catchError((err) => {
      router.navigate(['/404']);
      return EMPTY;
    })
  );
};
