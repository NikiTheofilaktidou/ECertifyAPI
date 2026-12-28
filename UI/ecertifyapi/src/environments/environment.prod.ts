// This file can be replaced during build by using the `fileReplacements` array.
// `ng build` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

import { EnvironmentConfiguration } from "../app/models/environment-configuration";

const serverUrl = 'https://ecertify-web-prod-fye8gcd9cpcgd9cc.italynorth-01.azurewebsites.net/api';

// The list of file replacements can be found in `angular.json`.
export const environment: EnvironmentConfiguration = {
  env_name: 'prod',
  production: true,
  apiUrl: serverUrl,
  entraIdConfig: {
    clientId: '1e46a58c-bf27-40cc-9ce4-346c1c044eb4',
    authority: 'https://ecertifynew.ciamlogin.com',
    redirectUri: 'https://ecertify-web-prod-fye8gcd9cpcgd9cc.italynorth-01.azurewebsites.net/auth',
    postLogoutRedirectUri: 'https://ecertify-web-prod-fye8gcd9cpcgd9cc.italynorth-01.azurewebsites.net/api/courses',
    scopeUrls: {
      userReadScope: 'api://f4d4bf68-2207-49ea-b7c9-19272121f8a5/User.Read',
      userWriteScope: 'api://f4d4bf68-2207-49ea-b7c9-19272121f8a5/User.Write'
    },
    apiEndpointUrl: serverUrl
  },
  cacheTimeInMinutes: 30,
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
