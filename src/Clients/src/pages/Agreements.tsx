import React, { useState, useEffect } from 'react';
import { Plus, Search, Filter, Edit, Trash2, Calendar, TrendingUp, AlertTriangle, Loader2, X, Check } from 'lucide-react';
import DataTable from '../components/DataTable';
import type { Agreement, IDataResult } from '../types';
import api from '../api/axiosInstance';
import { useAuth } from '../context/AuthContext';
import styles from './Agreements.module.css';

const Agreements: React.FC = () => {
  const [agreements, setAgreements] = useState<Agreement[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { user } = useAuth();

  // Search and Advanced Filters
  const [searchTerm, setSearchTerm] = useState('');
  const [showFilters, setShowFilters] = useState(false);
  const [filterData, setFilterData] = useState({
    minRisk: '',
    startDate: '',
    endDate: ''
  });

  // Modal State
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingAgreement, setEditingAgreement] = useState<Agreement | null>(null);
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(new Date().setFullYear(new Date().getFullYear() + 1)).toISOString().split('T')[0],
    riskThreshold: 50
  });
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    fetchAgreements();
  }, []);

  const fetchAgreements = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await api.get('/agreement') as unknown as IDataResult<Agreement[]>;
      if (response.success) {
        setAgreements(response.data);
      } else {
        setError(response.message || 'Veri yüklenemedi.');
      }
    } catch (err: any) {
      setError('Sunucu bağlantı hatası.');
      console.error(err);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearch = (e: React.ChangeEvent<HTMLInputElement>) => setSearchTerm(e.target.value);

  const openAddModal = () => {
    setEditingAgreement(null);
    setFormData({
      name: '',
      description: '',
      startDate: new Date().toISOString().split('T')[0],
      endDate: new Date(new Date().setFullYear(new Date().getFullYear() + 1)).toISOString().split('T')[0],
      riskThreshold: 50
    });
    setIsModalOpen(true);
  };

  const openEditModal = (agreement: Agreement) => {
    setEditingAgreement(agreement);
    setFormData({
      name: agreement.name,
      description: agreement.description || '',
      startDate: new Date(agreement.startDate).toISOString().split('T')[0],
      endDate: new Date(agreement.endDate).toISOString().split('T')[0],
      riskThreshold: agreement.riskThreshold || 50
    });
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!window.confirm('Bu anlaşmayı silmek istediğinize emin misiniz?')) return;
    try {
      const response = await api.delete(`/agreement/${id}`) as unknown as IDataResult<any>;
      if (response.success) {
        setAgreements(prev => prev.filter(a => a.id !== id));
      } else {
        alert(response.message || 'Silme işlemi başarısız.');
      }
    } catch (err) {
      alert('Hata oluştu.');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    try {
      const payload = {
        name: formData.name,
        description: formData.description,
        startDate: formData.startDate,
        endDate: formData.endDate,
        riskThreshold: formData.riskThreshold,
        tenantId: user?.tenantId || "00000000-0000-0000-0000-000000000000"
      };

      if (editingAgreement) {
        const response = await api.put('/agreement', {
          ...payload,
          id: editingAgreement.id
        }) as unknown as IDataResult<Agreement>;
        if (response.success) {
          fetchAgreements();
          setIsModalOpen(false);
        } else {
          alert(response.message || 'Güncelleme hatası.');
        }
      } else {
        const response = await api.post('/agreement', payload) as unknown as IDataResult<Agreement>;
        if (response.success) {
          fetchAgreements();
          setIsModalOpen(false);
        } else {
          alert(response.message || 'Kaydetme hatası.');
        }
      }
    } catch (err: any) {
      console.error('Agreement API Error:', err);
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
    { header: 'Anlaşma Adı', accessor: 'name' as keyof Agreement },
    { 
      header: 'Vade Aralığı', 
      accessor: (item: Agreement) => (
        <div className={styles.dateCell}>
          <Calendar size={14} />
          <span>{new Date(item.startDate).toLocaleDateString('tr-TR')} - {new Date(item.endDate).toLocaleDateString('tr-TR')}</span>
        </div>
      )
    },
    { 
      header: 'Risk Eşiği', 
      accessor: (item: Agreement) => (
        <div className={styles.riskBadge}>
          <TrendingUp size={14} />
          <span>%{item.riskThreshold}</span>
        </div>
      ) 
    },
    {
      header: 'Durum',
      accessor: (item: Agreement) => {
        const isExpired = new Date(item.endDate) < new Date();
        return (
          <span className={`${styles.status} ${isExpired ? styles.statusExpired : styles.statusActive}`}>
            {isExpired ? 'Süresi Dolmuş' : 'Aktif'}
          </span>
        );
      }
    },
    {
      header: 'İşlemler',
      accessor: (item: Agreement) => (
        <div className={styles.actions}>
          <button className={styles.actionBtn} onClick={() => openEditModal(item)}><Edit size={16} /></button>
          <button className={`${styles.actionBtn} ${styles.deleteBtn}`} onClick={() => handleDelete(item.id)}><Trash2 size={16} /></button>
        </div>
      )
    }
  ];

  const filteredAgreements = agreements.filter(a => {
    const matchesSearch = a.name.toLowerCase().includes(searchTerm.toLowerCase()) || 
                          (a.description && a.description.toLowerCase().includes(searchTerm.toLowerCase()));
    
    // Multi-field criteria
    const matchesRisk = filterData.minRisk ? a.riskThreshold >= parseInt(filterData.minRisk) : true;
    const matchesStart = filterData.startDate ? new Date(a.startDate) >= new Date(filterData.startDate) : true;
    
    return matchesSearch && matchesRisk && matchesStart;
  });

  return (
    <div className={`${styles.page} fade-in`}>
      <header className={styles.header}>
        <div className={styles.titleInfo}>
          <h1>Anlaşma Yönetimi</h1>
          <p>Sigorta poliçelerini, risk eşiklerini ve vade sürelerini yönetin.</p>
        </div>
        <button className={styles.addButton} onClick={openAddModal}>
          <Plus size={20} /> Yeni Anlaşma
        </button>
      </header>

      <div className={`${styles.filterActionArea} glass`}>
        <div className={styles.searchBox}>
          <Search size={18} className={styles.searchIcon} />
          <input 
            type="text" 
            placeholder="İsim veya açıklama ile ara..." 
            value={searchTerm}
            onChange={handleSearch}
          />
        </div>
        <button 
          className={`${styles.filterToggleBtn} ${showFilters ? styles.active : ''}`}
          onClick={() => setShowFilters(!showFilters)}
        >
          <Filter size={18} />
          {showFilters ? 'Filtreleri Kapat' : 'Gelişmiş Filtreleme'}
        </button>
      </div>

      {showFilters && (
        <div className={`${styles.advancedFilters} glass slide-down`}>
          <div className={styles.filterGrid}>
            <div className={styles.filterItem}>
              <label>Minimum Risk Eşiği (%)</label>
              <input 
                type="number" 
                value={filterData.minRisk}
                onChange={e => setFilterData({...filterData, minRisk: e.target.value})}
                placeholder="Örn: 20"
              />
            </div>
            <div className={styles.filterItem}>
              <label>Başlangıç Tarihi sonrası</label>
              <input 
                type="date" 
                value={filterData.startDate}
                onChange={e => setFilterData({...filterData, startDate: e.target.value})}
              />
            </div>
            <button className={styles.clearBtn} onClick={() => setFilterData({minRisk: '', startDate: '', endDate: ''})}>
              Filtreleri Temizle
            </button>
          </div>
        </div>
      )}

      {isLoading ? (
        <div className={styles.loaderArea}>
          <Loader2 className={styles.spin} />
          <span>Anlaşmalar getiriliyor...</span>
        </div>
      ) : error ? (
        <div className={styles.errorArea}>
          <AlertTriangle />
          <span>{error}</span>
          <button onClick={fetchAgreements}>Yenile</button>
        </div>
      ) : (
        <DataTable columns={columns} data={filteredAgreements} />
      )}

      {/* Modal */}
      {isModalOpen && (
        <div className={styles.modalOverlay}>
          <div className={`${styles.modal} glass fade-in`}>
            <header className={styles.modalHeader}>
              <h2>{editingAgreement ? 'Anlaşmayı Güncelle' : 'Yeni Anlaşma Tanımla'}</h2>
              <button onClick={() => setIsModalOpen(false)}><X size={20} /></button>
            </header>
            <form onSubmit={handleSubmit} className={styles.modalForm}>
              <div className={styles.formGroup}>
                <label>Anlaşma Adı</label>
                <input type="text" required value={formData.name} onChange={e => setFormData({...formData, name: e.target.value})} />
              </div>
              <div className={styles.formGroup}>
                <label>Açıklama</label>
                <textarea rows={2} value={formData.description} onChange={e => setFormData({...formData, description: e.target.value})} />
              </div>
              <div className={styles.formRow}>
                <div className={styles.formGroup}>
                  <label>Başlangıç Tarihi</label>
                  <input type="date" required value={formData.startDate} onChange={e => setFormData({...formData, startDate: e.target.value})} />
                </div>
                <div className={styles.formGroup}>
                  <label>Bitiş Tarihi</label>
                  <input type="date" required value={formData.endDate} onChange={e => setFormData({...formData, endDate: e.target.value})} />
                </div>
              </div>
              <div className={styles.formGroup}>
                <label>Risk Eşiği (%)</label>
                <input type="range" min="0" max="100" value={formData.riskThreshold} onChange={e => setFormData({...formData, riskThreshold: parseInt(e.target.value)})} />
                <div className={styles.rangeLabels}>
                  <span>0%</span>
                  <span className={styles.rangeValue}>%{formData.riskThreshold}</span>
                  <span>100%</span>
                </div>
              </div>
              <footer className={styles.modalFooter}>
                <button type="button" className={styles.cancelBtn} onClick={() => setIsModalOpen(false)}>Vazgeç</button>
                <button type="submit" className={styles.saveBtn} disabled={isSubmitting}>
                  {isSubmitting ? <Loader2 className={styles.spin} size={18} /> : <Check size={18} />}
                  {editingAgreement ? 'Güncelle' : 'Kaydet'}
                </button>
              </footer>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Agreements;
