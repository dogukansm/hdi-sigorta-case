import React, { useState, useEffect } from 'react';
import { Save, User as UserIcon, Mail, Lock, CheckCircle, Loader2, AlertCircle } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import api from '../api/axiosInstance';
import styles from './Settings.module.css';

const Settings: React.FC = () => {
  const { user, updateUser } = useAuth();
  const [isSaving, setIsSaving] = useState(false);
  const [feedback, setFeedback] = useState<{ type: 'success' | 'error', message: string } | null>(null);

  // Profile states
  const [firstName, setFirstName] = useState(user?.firstName || '');
  const [lastName, setLastName] = useState(user?.lastName || '');
  const [email, setEmail] = useState(user?.email || '');

  // Password states
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');

  // Update states if user context changes
  useEffect(() => {
    if (user) {
      setFirstName(user.firstName || '');
      setLastName(user.lastName || '');
      setEmail(user.email || '');
    }
  }, [user]);

  const handleSave = async () => {
    setIsSaving(true);
    setFeedback(null);
    
    try {
      // 1. Update Profile (Name and Email)
      const profileResponse = await api.post('/Auth/update-profile', {
        firstName,
        lastName,
        email
      }) as any;

      if (!profileResponse.success) {
        throw new Error(profileResponse.message || 'Profil güncellenemedi.');
      }

      // Update local state in AuthContext
      updateUser({ firstName, lastName, email });

      // 2. Change Password if new password is provided
      if (newPassword) {
        if (!currentPassword) {
          throw new Error('Şifre değiştirmek için mevcut şifrenizi girmelisiniz.');
        }
        if (newPassword !== confirmPassword) {
          throw new Error('Yeni şifreler eşleşmiyor.');
        }

        const passResponse = await api.post('/Auth/change-password', {
          currentPassword,
          newPassword,
          confirmPassword
        }) as any;

        if (!passResponse.success) {
          throw new Error(passResponse.message || 'Şifre güncellenemedi.');
        }
        
        // Clear password fields on success
        setCurrentPassword('');
        setNewPassword('');
        setConfirmPassword('');
      }

      setFeedback({ type: 'success', message: 'Tüm değişiklikler başarıyla kaydedildi!' });
      
    } catch (err: any) {
      setFeedback({ 
        type: 'error', 
        message: err.message || 'Bir hata oluştu. Lütfen bilgilerinizi kontrol edin.' 
      });
    } finally {
      setIsSaving(false);
      // Success auto-hide
      if (feedback?.type === 'success') {
        setTimeout(() => setFeedback(null), 5000);
      }
    }
  };

  return (
    <div className={`${styles.page} fade-in`}>
      <header className={styles.header}>
        <div className={styles.titleInfo}>
          <h1>Hesap Ayarları</h1>
          <p>Kişisel bilgilerinizi ve giriş şifrenizi buradan güncelleyebilirsiniz.</p>
        </div>
        <button 
          className={styles.saveBtn} 
          onClick={handleSave} 
          disabled={isSaving}
        >
          {isSaving ? (
            <>
              <Loader2 size={18} className={styles.spin} /> Kaydediliyor...
            </>
          ) : (
            <>
              <Save size={18} /> Değişiklikleri Kaydet
            </>
          )}
        </button>
      </header>

      {feedback && (
        <div className={`${styles.banner} ${feedback.type === 'success' ? styles.successBanner : styles.errorBanner} slide-down`}>
          {feedback.type === 'success' ? <CheckCircle size={20} /> : <AlertCircle size={20} />}
          <span>{feedback.message}</span>
        </div>
      )}

      <div className={styles.contentWrapper}>
        <section className={`${styles.card} glass`}>
          <div className={styles.cardHeader}>
            <UserIcon size={20} className={styles.cardIcon} />
            <h2>Profil Bilgileri</h2>
          </div>
          
          <div className={styles.cardBody}>
            <div className={styles.fieldGroup}>
              <div className={styles.field}>
                <label>Ad</label>
                <div className={styles.inputWrapper}>
                  <UserIcon size={18} className={styles.inputIcon} />
                  <input 
                    type="text" 
                    value={firstName}
                    onChange={(e) => setFirstName(e.target.value)}
                  />
                </div>
              </div>

              <div className={styles.field}>
                <label>Soyad</label>
                <div className={styles.inputWrapper}>
                  <UserIcon size={18} className={styles.inputIcon} />
                  <input 
                    type="text" 
                    value={lastName}
                    onChange={(e) => setLastName(e.target.value)}
                  />
                </div>
              </div>

              <div className={styles.field}>
                <label>E-posta Adresi</label>
                <div className={styles.inputWrapper}>
                  <Mail size={18} className={styles.inputIcon} />
                  <input 
                    type="email" 
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                  />
                </div>
              </div>
            </div>

            <div className={styles.divider}></div>

            <div className={styles.cardHeader} style={{ marginTop: '1rem' }}>
              <Lock size={20} className={styles.cardIcon} />
              <h2>Şifre Değiştir</h2>
            </div>

            <p className={styles.sectionHint}>Şifrenizi değiştirmek istemiyorsanız bu alanları boş bırakabilirsiniz.</p>

            <div className={styles.fieldGroup}>
              <div className={styles.field}>
                <label>Mevcut Şifre</label>
                <div className={styles.inputWrapper}>
                  <Lock size={18} className={styles.inputIcon} />
                  <input 
                    type="password" 
                    placeholder="Değişiklik için şifre gereklidir" 
                    value={currentPassword}
                    onChange={(e) => setCurrentPassword(e.target.value)}
                  />
                </div>
              </div>

              <div className={styles.field}>
                <label>Yeni Şifre</label>
                <div className={styles.inputWrapper}>
                  <Lock size={18} className={styles.inputIcon} />
                  <input 
                    type="password" 
                    placeholder="En az 6 karakter" 
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                  />
                </div>
              </div>

              <div className={styles.field}>
                <label>Yeni Şifre (Tekrar)</label>
                <div className={styles.inputWrapper}>
                  <Lock size={18} className={styles.inputIcon} />
                  <input 
                    type="password" 
                    placeholder="Yeniden girin" 
                    value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)}
                  />
                </div>
              </div>
            </div>
          </div>
        </section>
      </div>
    </div>
  );
};

export default Settings;
