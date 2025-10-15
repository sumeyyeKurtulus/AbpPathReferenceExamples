import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44363/',
  redirectUri: baseUrl,
  clientId: 'AbpPathReferenceExamples_App',
  responseType: 'code',
  scope: 'offline_access AbpPathReferenceExamples',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'AbpPathReferenceExamples',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44363',
      rootNamespace: 'AbpPathReferenceExamples',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
  remoteEnv: {
    url: '/getEnvConfig',
    mergeStrategy: 'deepmerge'
  }
} as Environment;
