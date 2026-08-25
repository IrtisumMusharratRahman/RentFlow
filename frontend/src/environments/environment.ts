export const environment = {
  production: false,
  apiUrl: '/api',
  auth: {
    domain: 'your-tenant.us.auth0.com',
    clientId: 'your-auth0-client-id',
    audience: 'https://api.rentflow.app',
    redirectUri: 'http://localhost:4200/callback',
  },
};
