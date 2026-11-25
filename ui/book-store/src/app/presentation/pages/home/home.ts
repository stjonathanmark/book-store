import { Component } from '@angular/core';
import { Footer } from '../../components/footer/footer';
import { Header } from '../../components/header/header';
import { Content } from '../../components/content/content';

@Component({
  selector: 'app-home',
  imports: [Header, Content, Footer],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  
}
