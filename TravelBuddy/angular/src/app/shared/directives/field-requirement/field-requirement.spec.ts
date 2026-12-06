import { ElementRef, Renderer2 } from '@angular/core';
import { FieldRequirement } from './field-requirement';

describe('FieldRequirement', () => {
  it('should create an instance', () => {
    const elementRef = new ElementRef(document.createElement('label'));
    const renderer = jasmine.createSpyObj<Renderer2>('Renderer2', ['createElement', 'setStyle', 'appendChild', 'createText', 'removeChild']);
    const directive = new FieldRequirement(elementRef, renderer);
    expect(directive).toBeTruthy();
  });
});
