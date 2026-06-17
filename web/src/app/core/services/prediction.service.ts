import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Prediction } from '../models/prediction.models';

@Injectable({ providedIn: 'root' })
export class PredictionService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/predictions`;

  getPrediction(): Observable<Prediction> {
    return this.http.get<Prediction>(this.base);
  }
}
