import { defineStore } from 'pinia';
import { Preferences } from '@capacitor/preferences';

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: null,
    username: localStorage.getItem('username') || null,
  }),
  actions: {
    async initAuth() {
      try {
        const { value } = await Preferences.get({ key: 'auth_token' });
        this.token = value;
        return value;
      } catch (err) {
        console.warn('[useAuthStore] Failed to read auth_token:', err);
        return null;
      }
    },
    async setUser(token, username) {
      this.token = token;
      this.username = username;
      await Preferences.set({ key: 'auth_token', value: token });
      localStorage.setItem('username', username);
    },
    async logout() {
      this.token = null;
      this.username = null;
      await Preferences.remove({ key: 'auth_token' });
      localStorage.removeItem('username');
    },
  },
});