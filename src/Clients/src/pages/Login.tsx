import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Mail, Lock, LogIn, LineChart, AlertCircle } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import axios from 'axios';
import styles from './Login.module.css';

const Login: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  
  const { login } = useAuth();
  const navigate = useNavigate();

  const decodeToken = (token: string) => {
    try {
      const base64Url = token.split('.')[1];
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const jsonPayload = decodeURIComponent(atob(base64).split('').map(function(c) {
          return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
      }).join(''));

      return JSON.parse(jsonPayload);
    } catch (e) {
      return null;
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsLoading(true);
    setError('');

    try {
      const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7230/api';
      const response = await axios.post(`${API_URL}/Auth/login`, { 
        email: email, 
        password: password 
      });
      
      if (response.data.success) {
        // Map AccessToken/accessToken from backend to our frontend type
        const userData = response.data.data;
        const normalizedUser = {
          ...userData,
          accessToken: userData.accessToken || userData.AccessToken,
          refreshToken: userData.refreshToken || userData.RefreshToken
        };

        // Extract and set TenantId from the token
        const decoded = decodeToken(normalizedUser.accessToken);
        if (decoded && decoded.TenantId) {
          normalizedUser.tenantId = decoded.TenantId;
        }

        login(normalizedUser);
        navigate('/');
      } else {
        setError(response.data.message || 'Giriş bilgileriniz hatalı.');
      }
    } catch (err: any) {
      setError(err?.response?.data?.message || err?.message || 'Sunucuya bağlanılamadı. Lütfen API\'nin çalıştığından emin olun.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className={styles.container}>
      <div className={`${styles.loginWrapper} glass fade-in`}>
        <div className={styles.heroSide}>
          <img src="/src/assets/hero.png" alt="HDI Risk Yönetimi" />
          <div className={styles.heroOverlay}>
            <h2>Stratejik Risk Yönetimi</h2>
            <p>Finansal kararlarınızı veriye dayalı öngörüler ve gerçek zamanlı analizlerle optimize edin.</p>
          </div>
        </div>
        
        <div className={styles.loginSide}>
          <header className={styles.header}>
            <div className={styles.logo}>
              <LineChart className={styles.logoIcon} />
              <span>HDI Advisor</span>
            </div>
            <h1>Tekrar Hoş Geldiniz</h1>
            <p>Lütfen giriş yapın</p>
          </header>

          <form className={styles.form} onSubmit={handleSubmit}>
            {error && (
              <div className={styles.errorBox}>
                <AlertCircle size={18} />
                <span>{error}</span>
              </div>
            )}

            <div className={styles.inputGroup}>
              <label htmlFor="email">E-posta Adresi</label>
              <div className={styles.inputWrapper}>
                <Mail className={styles.inputIcon} size={20} />
                <input 
                  id="email"
                  type="email" 
                  placeholder="admin@hdi.com" 
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                />
              </div>
            </div>

            <div className={styles.inputGroup}>
              <div className={styles.labelRow}>
                <label htmlFor="password">Şifre</label>
              </div>
              <div className={styles.inputWrapper}>
                <Lock className={styles.inputIcon} size={20} />
                <input 
                  id="password"
                  type="password" 
                  placeholder="••••••••" 
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />
              </div>
            </div>

            <button 
              type="submit" 
              className={styles.loginBtn}
              disabled={isLoading}
            >
              {isLoading ? 'Giriş Yapılıyor...' : (
                <>
                  <LogIn size={20} />
                  Giriş Yap
                </>
              )}
            </button>

          </form>
        </div>
      </div>
      
      <div className={styles.backgroundAccent}></div>
    </div>
  );
};

export default Login;
