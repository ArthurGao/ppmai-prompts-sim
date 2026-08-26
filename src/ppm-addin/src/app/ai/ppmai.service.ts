import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

/** Word add-in: rewrites the step the author has selected, in the document's own style. */
@Injectable({ providedIn: 'root' })
export class PpmaiService {
  constructor(private http: HttpClient) {}

  rewriteStep(step: string, style: string) {
    const prompt = `Rewrite this Process Picture Map step so it is one short action that starts with a verb.
Keep every value, unit and part number exactly as written. Do not add a warning that is not in the step.
House style: ${style}.
Step: ${step}`;
    return this.http.post<{ text: string }>('/api/ppmai/complete', { prompt });
  }
}
