import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class WeatherforecastService {

  constructor() { }
  private http = inject(HttpClient);
  private UrlBase = environment.apiURL + "/weatherforecast";

  public getWeather() {
    return this.http.get<any>(this.UrlBase);
  }
}
