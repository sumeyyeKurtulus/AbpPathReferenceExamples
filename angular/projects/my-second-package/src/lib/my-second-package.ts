import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'lib-my-second-package',
  imports: [RouterOutlet],
  template: `
    <p>my-second-package works!</p>
    <router-outlet />
  `,
  styles: ``,
})
export class MySecondPackage {}
