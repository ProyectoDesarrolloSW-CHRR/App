import { mapEnumToOptions } from '@abp/ng.core';

export enum Appreciation {
  Negative = 1,
  Neutral = 2,
  Positive = 3,
}

export const appreciationOptions = mapEnumToOptions(Appreciation);
