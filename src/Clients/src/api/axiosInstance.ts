import axios from 'axios';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'https://localhost:7230/api', // LaunchSettings'daki HTTPS portu
  headers: {
    'Content-Type': 'application/json',
  },
});

let isRefreshing = false;
let failedQueue: any[] = [];

const processQueue = (error: any, token: string | null = null) => {
  failedQueue.forEach((prom) => {
    if (error) {
      prom.reject(error);
    } else {
      prom.resolve(token);
    }
  });
  failedQueue = [];
};

// Request interceptor to add the auth token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor to handle errors
api.interceptors.response.use(
  (response) => {
    return response.data;
  },
  async (error) => {
    const originalRequest = error.config;
    
    // If unauthorized and we have a refresh token
    if (error.response?.status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            originalRequest.headers.Authorization = `Bearer ${token}`;
            return axios(originalRequest);
          })
          .catch((err) => Promise.reject(err));
      }

      originalRequest._retry = true;
      isRefreshing = true;

      const refreshToken = localStorage.getItem('refreshToken');
      
      if (refreshToken) {
        try {
          // Note: response here is a raw Axios response because we aren't using the instance
          const response = await axios.post(`${api.defaults.baseURL}/Auth/refresh`, {
            refreshToken,
          });
          
          if (response.data.success) {
            // Check both accessToken and AccessToken for robustness
            const { accessToken, AccessToken, refreshToken: newRefreshToken, RefreshToken } = response.data.data;
            const finalToken = accessToken || AccessToken;
            const finalRefreshToken = newRefreshToken || RefreshToken;

            localStorage.setItem('token', finalToken);
            localStorage.setItem('refreshToken', finalRefreshToken);
            
            processQueue(null, finalToken);

            originalRequest.headers.Authorization = `Bearer ${finalToken}`;
            return axios(originalRequest);
          }
        } catch (refreshError) {
          processQueue(refreshError, null);
          localStorage.clear();
          window.location.href = '/login';
        } finally {
          isRefreshing = false;
        }
      } else {
        localStorage.clear();
        window.location.href = '/login';
      }
    }
    
    return Promise.reject(error.response?.data || error);
  }
);

export default api;
