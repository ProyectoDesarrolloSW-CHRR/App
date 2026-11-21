import { inject } from '@angular/core';
import { ResolveFn, Router } from '@angular/router';
import { catchError, EMPTY } from 'rxjs';
import { DestinationDTO, DestinationService } from 'src/app/proxy/destinations';

export const destinationDetailResolver: ResolveFn<DestinationDTO> = (route) => {
  const destinationService = inject(DestinationService);
  const router = inject(Router);
  const apiId = Number(route.paramMap.get('apiId'));

  if (isNaN(apiId)) {
    router.navigate(['/404']);
    return EMPTY;
  }

  return destinationService.getDestinationByApiIdFromApiByApiId(apiId, { skipHandleError: true }).pipe(
    catchError((err) => {
      router.navigate(['/404']);
      return EMPTY;
    })
  );
};
