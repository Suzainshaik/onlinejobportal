export class AuthService {
  private tokenKey = 'token';

  login(username: string, password: string): Promise<any> {
    return fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password })
    }).then(r => r.json()).then(data => {
      if (data.token) localStorage.setItem(this.tokenKey, data.token);
      return data;
    });
  }

  logout() { localStorage.removeItem(this.tokenKey); }

  getToken() { return localStorage.getItem(this.tokenKey); }

  isAuthenticated() { return !!this.getToken(); }
}
