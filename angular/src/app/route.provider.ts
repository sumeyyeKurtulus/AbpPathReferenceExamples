import { RoutesService, eLayoutType } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

function configureRoutes() {
  const routes = inject(RoutesService);
  routes.add([
    {
      path: '/',
      name: '::Menu:Home',
      iconClass: 'fas fa-home',
      order: 1,
      layout: eLayoutType.application,
    },
    {
      path: '/my-package',
      name: 'My Package',
      iconClass: 'fas fa-podcast',
      order: 2,
      layout: eLayoutType.application,
    },
    {
      path: '/my-second-package',
      name: 'My Second Package',
      iconClass: 'fas fa-box',
      order: 3,
      layout: eLayoutType.application,
    },
    {
      path: '/my-second-package/my-first-component',
      parentName: 'My Second Package',
      name: 'My First Component',
      iconClass: 'fas fa-code',
      order: 3,
      layout: eLayoutType.application,
    },
  ]);
}
