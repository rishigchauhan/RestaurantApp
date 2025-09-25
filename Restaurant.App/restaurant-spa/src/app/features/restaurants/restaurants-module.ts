import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RestaurantsRoutingModule } from './restaurants-routing-module';
import { List } from './pages/list/list';
import { Form } from './pages/form/form';


@NgModule({
  declarations: [
    List,
    Form
  ],
  imports: [
    CommonModule,
    RestaurantsRoutingModule
  ]
})
export class RestaurantsModule { }
