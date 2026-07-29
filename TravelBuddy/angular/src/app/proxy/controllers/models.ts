import type { Appreciation } from '../travel-experiences/appreciation.enum';
import type { IFormFile } from '../microsoft/asp-net-core/http/models';

export interface CreateUpdateTravelExperienceForm {
  comment?: string;
  appreciation?: Appreciation;
  destinationId?: string;
  keyWords: string[];
  files: IFormFile[];
  existingImageIds: string[];
}
