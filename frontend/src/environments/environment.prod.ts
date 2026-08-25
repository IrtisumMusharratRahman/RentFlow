export const environment = {
  production: true,
  apiUrl: 'https://api.rentflow.app/api',
  auth: {
    domain: 'your-tenant.us.auth0.com',
    clientId: 'your-auth0-client-id',
    audience: 'https://api.rentflow.app',
    redirectUri: 'https://rentflow.vercel.app/callback',
  },
};
