import { Component } from '@angular/core';
import { OrderSearchComponent } from './components/order-search/order-search';

@Component({
  selector: 'app-root',
  imports: [OrderSearchComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {}
