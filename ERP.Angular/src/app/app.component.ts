import { WeatherforecastService } from './weatherforecast.service';
import { Component, inject } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css'
})

export class AppComponent {
  weatherForecastService = inject(WeatherforecastService);
  weathers: any[] = [];
  constructor() {
    this.weatherForecastService.getWeather().subscribe(result => {
      this.weathers = result;
    });
  }
}
