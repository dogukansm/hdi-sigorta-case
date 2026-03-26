import React, { useState, useEffect } from 'react';
import { Search, UserPlus, Mail, Edit, Trash2, X, Check, Loader2, AlertCircle } from 'lucide-react';
import DataTable from '../components/DataTable';
import type { Partner, IDataResult } from '../types';
import api from '../api/axiosInstance';
import { useAuth } from '../context/AuthContext';
import styles from './Partners.module.css';

const Partners: React.FC = () => {
  const [partners, setPartners] = useState<Partner[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { user } = useAuth();
  
  // Search and Suggestions
  const [searchTerm, setSearchTerm] = useState('');
  const [suggestions, setSuggestions] = useState<string[]>([]);
  const [showSuggestions, setShowSuggestions] = useState(false);

  // Modal State
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingPartner, setEditingPartner] = useState<Partner | null>(null);
  const [formData, setFormData] = useState({
    name: '',
    code: '',
    contactEmail: ''
  });
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    fetchPartners();
  }, []);

  const fetchPartners = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await api.get('/partner') as unknown as IDataResult<Partner[]>;
      if (response.success) {
        setPartners(response.data);
      } else {
        setError(response.message || 'Veri yüklenemedi.');
      }
    } catch (err: any) {
      setError('Sunucu bağlantı hatası. API\'nin çalıştığından emin olun.');
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearchTerm(value);
    
    if (value.length > 1) {
      const filtered = partners
        .filter(p => p.name.toLowerCase().includes(value.toLowerCase()))
        .map(p => p.name)
        .slice(0, 5);
      setSuggestions(filtered);
      setShowSuggestions(true);
    } else {
      setShowSuggestions(false);
    }
  };

  const selectSuggestion = (name: string) => {
    setSearchTerm(name);
    setShowSuggestions(false);
  };

  const openAddModal = () => {
    setEditingPartner(null);
    setFormData({ name: '', code: '', contactEmail: '' });
    setIsModalOpen(true);
  };

  const openEditModal = (partner: Partner) => {
    setEditingPartner(partner);
    setFormData({ 
      name: partner.name, 
      code: partner.code, 
      contactEmail: partner.contactEmail || '' 
    });
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm('Bu iş ortağını silmek istediğinize emin misiniz?')) return;
    
    try {
      const response = await api.delete(`/partner/${id}`) as unknown as IDataResult<any>;
      if (response.success) {
        setPartners(prev => prev.filter(p => p.id !== id));
      } else {
        alert(response.message || 'Silme işlemi başarısız.');
      }
    } catch (err) {
      alert('Bir hata oluştu.');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    
    try {
      const payload = {
        name: formData.name,
        code: formData.code,
        contactEmail: formData.contactEmail,
        tenantId: user?.tenantId || "00000000-0000-0000-0000-000000000000",
        status: true,
        isDeleted: false
      };

      if (editingPartner) {
        // Update
        const response = await api.put('/partner', {
          ...payload,
          id: editingPartner.id
        }) as unknown as IDataResult<Partner>;
        
        if (response.success) {
          fetchPartners();
          setIsModalOpen(false);
        } else {
          alert(response.message || 'Güncelleme başarısız.');
        }
      } else {
        // Add
        const response = await api.post('/partner', payload) as unknown as IDataResult<Partner>;
        if (response.success) {
          fetchPartners();
          setIsModalOpen(false);
        } else {
          alert(response.message || 'Ekleme başarısız.');
        }
      }
    } catch (err: any) {
      console.error('Partner API Error:', err);
      const data = err.response?.data || err;
      const validationErrors = data?.errors;
      let errorMsg = data?.message || data?.Message || data?.title || 'API Bağlantı Hatası.';
      
      if (validationErrors) {
        const errorDetails = Object.values(validationErrors).flat().join('\n');
        errorMsg = `Doğrulama Hatası:\n${errorDetails}`;
      }
      alert(errorMsg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const columns = [
    { header: 'İş Ortağı', accessor: 'name' as keyof Partner },
    { header: 'Kod', accessor: 'code' as keyof Partner },
    { 
      header: 'İletişim', 
      accessor: (item: Partner) => (
        <div className={styles.contactCell}>
          <div className={styles.contactItem}><Mail size={14} /> {item.contactEmail || 'Belirtilmemiş'}</div>
        </div>
      )
    },
    {
      header: 'İşlemler',
      accessor: (item: Partner) => (
        <div className={styles.actions}>
          <button className={styles.editBtn} onClick={() => openEditModal(item)}><Edit size={16} /></button>
          <button className={styles.deleteBtn} onClick={() => handleDelete(item.id)}><Trash2 size={16} /></button>
        </div>
      )
    }
  ];

  const filteredPartners = partners.filter(p => 
    p.name.toLowerCase().includes(searchTerm.toLowerCase()) || 
    p.code.toLowerCase().includes(searchTerm.toLowerCase()) ||
    (p.contactEmail && p.contactEmail.toLowerCase().includes(searchTerm.toLowerCase()))
  );

  return (
    <div className={`${styles.page} fade-in`}>
      <header className={styles.header}>
        <div className={styles.titleInfo}>
          <h1>İş Ortakları</h1>
          <p>Anlaşmalı dış kurumları ve sistem erişimlerini buradan yönetebilirsiniz.</p>
        </div>
        <button className={styles.addButton} onClick={openAddModal}>
          <UserPlus size={20} /> Yeni Ortak Ekle
        </button>
      </header>

      <div className={`${styles.searchSection} glass`}>
        <div className={styles.searchContainer}>
          <div className={styles.searchInputWrapper}>
            <Search size={20} className={styles.searchIcon} />
            <input 
              type="text" 
              placeholder="İsim, kod veya e-posta ile ara... (Auto-complete)" 
              value={searchTerm}
              onChange={handleSearchChange}
              onBlur={() => setTimeout(() => setShowSuggestions(false), 200)}
              onFocus={() => searchTerm.length > 1 && setShowSuggestions(true)}
            />
          </div>
          {showSuggestions && suggestions.length > 0 && (
            <ul className={`${styles.suggestions} glass`}>
              {suggestions.map((s, i) => (
                <li key={i} onClick={() => selectSuggestion(s)}>{s}</li>
              ))}
            </ul>
          )}
        </div>
      </div>

      {isLoading ? (
        <div className={styles.loaderArea}>
          <Loader2 className={styles.spin} />
          <span>Veriler yükleniyor...</span>
        </div>
      ) : error ? (
        <div className={styles.errorArea}>
          <AlertCircle />
          <span>{error}</span>
          <button onClick={fetchPartners}>Tekrar Dene</button>
        </div>
      ) : (
        <DataTable columns={columns} data={filteredPartners} />
      )}

      {/* Add/Edit Modal */}
      {isModalOpen && (
        <div className={styles.modalOverlay}>
          <div className={`${styles.modal} glass fade-in`}>
            <header className={styles.modalHeader}>
              <h2>{editingPartner ? 'İş Ortağı Düzenle' : 'Yeni İş Ortağı Kaydı'}</h2>
              <button onClick={() => setIsModalOpen(false)}><X size={20} /></button>
            </header>
            <form onSubmit={handleSubmit} className={styles.modalForm}>
              <div className={styles.formGroup}>
                <label>Kurum Adı</label>
                <input 
                  type="text" 
                  required 
                  value={formData.name}
                  onChange={e => setFormData({...formData, name: e.target.value})}
                  placeholder="Örn: Global Sağlık A.Ş."
                />
              </div>
              <div className={styles.formGroup}>
                <label>Kurum Kodu (Benzersiz)</label>
                <input 
                  type="text" 
                  required 
                  value={formData.code}
                  onChange={e => setFormData({...formData, code: e.target.value})}
                  placeholder="Örn: GSA-01"
                />
              </div>
              <div className={styles.formGroup}>
                <label>İletişim E-postası</label>
                <input 
                  type="email" 
                  required 
                  value={formData.contactEmail}
                  onChange={e => setFormData({...formData, contactEmail: e.target.value})}
                  placeholder="iletisim@kurum.com"
                />
              </div>
              <footer className={styles.modalFooter}>
                <button type="button" className={styles.cancelBtn} onClick={() => setIsModalOpen(false)}>İptal</button>
                <button type="submit" className={styles.saveBtn} disabled={isSubmitting}>
                  {isSubmitting ? <Loader2 className={styles.spin} size={18} /> : <Check size={18} />}
                  {editingPartner ? 'Güncelle' : 'Kaydet'}
                </button>
              </footer>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Partners;
