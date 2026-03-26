import React, { useState, useEffect } from 'react';
import { Search, Filter, Trash2, CheckCircle, Clock, AlertTriangle, ShieldAlert, Loader2, Info } from 'lucide-react';
import DataTable from '../components/DataTable';
import type { BusinessTopic, IDataResult } from '../types';
import api from '../api/axiosInstance';
import styles from './Topics.module.css';

const Topics: React.FC = () => {
  const [topics, setTopics] = useState<BusinessTopic[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState('');

  // Filtering Status
  const [statusFilter, setStatusFilter] = useState<'all' | 'processed' | 'pending'>('all');

  useEffect(() => {
    fetchTopics();
  }, []);

  const fetchTopics = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await api.get('/BusinessTopic') as unknown as IDataResult<BusinessTopic[]>;
      if (response.success) {
        setTopics(response.data);
      } else {
        setError(response.message || 'Veri yüklenemedi.');
      }
    } catch (err: any) {
      setError('Sunucu bağlantısı kurulamadı.');
    } finally {
      setIsLoading(false);
    }
  };

  const deleteTopic = async (id: string) => {
    if (!window.confirm('Bu iş konusunu silmek istediğinize emin misiniz?')) return;
    try {
      const response = await api.delete(`/BusinessTopic/${id}`) as unknown as IDataResult<any>;
      if (response.success) {
        setTopics(topics.filter(t => t.id !== id));
      }
    } catch (error) {
      alert('Silme işlemi başarısız.');
    }
  };

  const columns = [
    { 
      header: 'Konu / Başlık', 
      accessor: (item: BusinessTopic) => (
        <div className={styles.titleCell}>
          <span className={styles.topicTitle}>{item.title}</span>
          <span className={styles.topicId}>#{item.id.substring(0, 8)}</span>
        </div>
      )
    },
    { 
      header: 'İçerik Özeti', 
      accessor: (item: BusinessTopic) => (
        <div className={styles.contentCell}>
          <p className={styles.contentPreview}>{item.content}</p>
        </div>
      )
    },
    { 
      header: 'Hesaplanan Risk', 
      accessor: (item: BusinessTopic) => {
        const risk = item.calculatedRisk || 0;
        const riskLevel = risk > 70 ? 'high' : risk > 40 ? 'medium' : 'low';
        return (
          <div className={`${styles.riskWrapper} ${styles[`risk_${riskLevel}`]}`}>
            <div className={styles.riskHeader}>
               <ShieldAlert size={14} />
               <span>%{risk}</span>
            </div>
            <div className={styles.progressBar}>
              <div className={styles.progressFill} style={{ width: `${risk}%` }}></div>
            </div>
          </div>
        );
      }
    },
    { 
      header: 'İşlem Durumu', 
      accessor: (item: BusinessTopic) => (
        <div className={`${styles.statusBadge} ${item.isProcessed ? styles.processed : styles.pending}`}>
          {item.isProcessed ? <CheckCircle size={14} /> : <Clock size={14} />}
          <span>{item.isProcessed ? 'İşlendi' : 'Beklemede'}</span>
        </div>
      )
    },
    { 
      header: 'Kayıt Tarihi', 
      accessor: (item: BusinessTopic) => (
        <div className={styles.dateInfo}>
          {new Date(item.createdAt || Date.now()).toLocaleDateString('tr-TR')}
        </div>
      ) 
    },
    {
      header: 'Bilgi',
      accessor: (item: BusinessTopic) => (
        <div className={styles.actions}>
          <button className={styles.infoBtn} title="Detay"><Info size={16} /></button>
          <button className={styles.deleteBtn} onClick={() => deleteTopic(item.id)} title="Sil"><Trash2 size={16} /></button>
        </div>
      )
    }
  ];

  const filteredTopics = topics.filter(t => {
    const matchesSearch = t.title.toLowerCase().includes(searchTerm.toLowerCase()) || 
                          t.content.toLowerCase().includes(searchTerm.toLowerCase());
    
    const matchesStatus = statusFilter === 'all' ? true : 
                          statusFilter === 'processed' ? t.isProcessed : !t.isProcessed;

    return matchesSearch && matchesStatus;
  });

  return (
    <div className={`${styles.page} fade-in`}>
      <header className={styles.header}>
        <div className={styles.titleInfo}>
          <h1>İş Konuları & Risk İzleme</h1>
          <p>Dış sistemlerden gelen talepleri ve hesaplanmış risk skorlarını anlık takip edin.</p>
        </div>
      </header>

      <div className={`${styles.controls} glass`}>
        <div className={styles.searchBox}>
          <Search size={18} className={styles.searchIcon} />
          <input 
            type="text" 
            placeholder="Başlık veya içerikte hızlı arama..." 
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
        
        <div className={styles.filterGroup}>
          <button 
            className={`${styles.filterOption} ${statusFilter === 'all' ? styles.active : ''}`}
            onClick={() => setStatusFilter('all')}
          >
            Hepsi
          </button>
          <button 
            className={`${styles.filterOption} ${statusFilter === 'pending' ? styles.active : ''}`}
            onClick={() => setStatusFilter('pending')}
          >
            Bekleyenler
          </button>
          <button 
            className={`${styles.filterOption} ${statusFilter === 'processed' ? styles.active : ''}`}
            onClick={() => setStatusFilter('processed')}
          >
            İşlenenler
          </button>
        </div>
      </div>

      {isLoading ? (
        <div className={styles.loadingArea}>
          <Loader2 className={styles.spin} />
          <span>İş konuları yükleniyor...</span>
        </div>
      ) : error ? (
        <div className={styles.errorArea}>
          <AlertTriangle />
          <span>{error}</span>
          <button onClick={fetchTopics}>Yenile</button>
        </div>
      ) : (
        <DataTable columns={columns} data={filteredTopics} />
      )}
    </div>
  );
};

export default Topics;
