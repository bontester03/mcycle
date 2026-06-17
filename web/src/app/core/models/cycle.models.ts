export type FlowIntensity = 'None' | 'Light' | 'Medium' | 'Heavy';

export const FLOW_INTENSITIES: FlowIntensity[] = ['None', 'Light', 'Medium', 'Heavy'];

export type Symptom =
  | 'Cramps' | 'Headache' | 'Bloating' | 'Fatigue' | 'Acne'
  | 'BackPain' | 'Nausea' | 'TenderBreasts' | 'Cravings' | 'MoodSwings';

export const ALL_SYMPTOMS: Symptom[] = [
  'Cramps', 'Headache', 'Bloating', 'Fatigue', 'Acne',
  'BackPain', 'Nausea', 'TenderBreasts', 'Cravings', 'MoodSwings'
];

export interface DailyLog {
  id: string;
  cycleId: string;
  date: string;            // ISO date (yyyy-MM-dd)
  flowIntensity: FlowIntensity;
  mood?: string | null;
  symptoms: Symptom[];
  notes?: string | null;
}

export interface Cycle {
  id: string;
  startDate: string;
  endDate?: string | null;
  notes?: string | null;
  lengthInDays?: number | null;
  logs: DailyLog[];
}

export interface CreateCycleRequest {
  startDate: string;
  endDate?: string | null;
  notes?: string | null;
}

export type UpdateCycleRequest = CreateCycleRequest;

export interface DailyLogRequest {
  date: string;
  flowIntensity: FlowIntensity;
  mood?: string | null;
  symptoms?: Symptom[];
  notes?: string | null;
}
