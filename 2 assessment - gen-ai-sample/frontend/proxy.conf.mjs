// Forwards API calls from `ng serve` to the .NET API.
// The e2e suite overrides API_URL so it can run on its own port.
const target = process.env.API_URL ?? 'http://localhost:5000';

export default {
  '/api': { target, secure: false, changeOrigin: true },
  '/health': { target, secure: false, changeOrigin: true },
};
