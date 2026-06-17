import { Pipe, PipeTransform } from '@angular/core';
import { Symptom } from '../../core/models/cycle.models';

const LABELS: Record<Symptom, string> = {
  Cramps: 'Cramps',
  Headache: 'Headache',
  Bloating: 'Bloating',
  Fatigue: 'Fatigue',
  Acne: 'Acne',
  BackPain: 'Back pain',
  Nausea: 'Nausea',
  TenderBreasts: 'Tender breasts',
  Cravings: 'Cravings',
  MoodSwings: 'Mood swings'
};

@Pipe({ name: 'symptomLabel', standalone: true })
export class SymptomLabelPipe implements PipeTransform {
  transform(value: Symptom): string {
    return LABELS[value] ?? value;
  }
}
