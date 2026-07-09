
export interface CreateDestinationApiSearchMetricaDTO {
  responseTimeMs: number;
  isSuccess: boolean;
}

export interface DestinationApiSearchMetricaSummaryDTO {
  averageResponseTimeMs: number;
  totalSearches: number;
  failedSearches: number;
}
