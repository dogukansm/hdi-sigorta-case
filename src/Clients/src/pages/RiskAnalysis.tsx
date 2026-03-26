import React, { useState, useEffect } from 'react';
import { Search, Filter, ShieldAlert, TrendingUp, AlertTriangle, RefreshCcw, FileCheck, FileText, CheckCircle, Info } from 'lucide-react';
import DataTable from '../components/DataTable';
import type { RiskAnalysis, IDataResult } from '../types';
import api from '../api/axiosInstance';
import styles from './RiskAnalysis.module.css';

const RiskAnalysisPage: React.FC = () => {
  const [analyses, setAnalyses] = useState<RiskAnalysis[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState('');
  const [isRefreshing, setIsRefreshing] = useState(false);

  useEffect(() => {
    fetchAnalyses();
  }, []);

  const fetchAnalyses = async () => {
    setIsLoading(true);
    try {
      const response = await api.get('/RiskAnalysis') as unknown as IDataResult<RiskAnalysis[]>;
      if (response.success) {
        setAnalyses(response.data);
      }
    } catch (error) {
      console.error('Failed to fetch risk analyses', error);
      // Fallback dummy for demo if needed
      setAnalyses([
        { id: '1', businessTopicId: '1', agreementId: '1', riskScore: 85.5, riskLevel: 3, notes: 'Yüksek öncelikli kritik kelime eşleşmesi.' },
        { id: '2', businessTopicId: '2', agreementId: '1', riskScore: 42.0, riskLevel: 1, notes: 'Düşük riskli eşleşme.' },
        { id: '3', businessTopicId: '3', agreementId: '2', riskScore: 72.8, riskLevel: 2, notes: 'Orta seviye analiz sonucu.' },
      ]);
    } finally {
      setIsLoading(false);
      setIsRefreshing(false);
    }
  };

  const getRiskLevelBadge = (level: number) => {
    switch (level) {
      case 0: return <span className={`${styles.badge} ${styles.low}`}>Düşük</span>;
      case 1: return <span className={`${styles.badge} ${styles.medium}`}>Orta</span>;
      case 2: return <span className={`${styles.badge} ${styles.high}`}>Yüksek</span>;
      case 3: return <span className={`${styles.badge} ${styles.critical}`}>Kritik</span>;
      default: return <span className={styles.badge}>Bilinmiyor</span>;
    }
  };

  const columns = [
    { 
      header: 'İş Konusu / Anlaşma', 
      accessor: (item: RiskAnalysis) => (
        <div className={styles.topicInfo}>
          <div className={styles.topicHeader}>
            <FileText size={14} className={styles.topicIcon} />
            <span className={styles.topicId}>İş Konusu: #{item.businessTopicId.substring(0, 8)}</span>
          </div>
          <div className={styles.agreementHeader}>
            <FileCheck size={14} className={styles.agreementIcon} />
            <span className={styles.agreementId}>Anlaşma ID: #{item.agreementId.substring(0, 8)}</span>
          </div>
        </div>
      )
    },
    { 
      header: 'Notlar / Analiz Özeti', 
      accessor: (item: RiskAnalysis) => (
        <p className={styles.notesPreview}>{item.notes || 'Detaylı not bulunmuyor.'}</p>
      )
    },
    { 
      header: 'Risk Skoru', 
      accessor: (item: RiskAnalysis) => (
        <div className={styles.scoreContainer}>
          <TrendingUp size={14} className={styles.trendIcon} />
          <span className={styles.scoreText}>%{item.riskScore}</span>
        </div>
      )
    },
    { 
      header: 'Derecelendirme', 
      accessor: (item: RiskAnalysis) => getRiskLevelBadge(item.riskLevel) 
    },
    {
       header: 'İşlemler',
       accessor: (item: RiskAnalysis) => (
         <div className={styles.actions}>
           <button className={styles.detailsBtn} title="Detaylı Rapor"><Info size={16} /></button>
           <button className={styles.approveBtn} title="Onayla"><CheckCircle size={16} /></button>
         </div>
       )
    }
  ];

  const filteredAnalyses = analyses.filter(a => 
    a.notes?.toLowerCase().includes(searchTerm.toLowerCase()) ||
    a.businessTopicId.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className={`${styles.page} fade-in`}>
      <header className={styles.header}>
        <div className={styles.titleInfo}>
          <h1>Risk Analiz Merkezi</h1>
          <p>Anlaşma bazlı hesaplanan risk skorları ve sistem kararlarını izleyin.</p>
        </div>
        <button className={styles.refreshBtn} onClick={() => { setIsRefreshing(true); fetchAnalyses(); }} disabled={isRefreshing}>
          <RefreshCcw size={18} className={isRefreshing ? styles.spin : ''} />
          Yenile
        </button>
      </header>

      <div className={styles.topStats}>
        <div className={`${styles.statCard} glass`}>
          <ShieldAlert size={28} className={styles.statIconDanger} />
          <div className={styles.statContent}>
            <h3>Kritik Riskli Dosyalar</h3>
            <p className={styles.statVal}>{analyses.filter(a => a.riskLevel === 3).length} Kayıt</p>
          </div>
        </div>
        <div className={`${styles.statCard} glass`}>
          <TrendingUp size={28} className={styles.statIconInfo} />
          <div className={styles.statContent}>
            <h3>Ortalama Risk</h3>
            <p className={styles.statVal}>%{analyses.length > 0 ? (analyses.reduce((acc, curr) => acc + curr.riskScore, 0) / analyses.length).toFixed(1) : 0}</p>
          </div>
        </div>
        <div className={`${styles.statCard} glass`}>
          <AlertTriangle size={28} className={styles.statIconWarning} />
          <div className={styles.statContent}>
            <h3>Sistem Uyarıları</h3>
            <p className={styles.statVal}>{analyses.filter(a => a.riskLevel >= 2).length} Uyarı</p>
          </div>
        </div>
      </div>

      <div className={`${styles.filters} glass`}>
        <div className={styles.searchBox}>
          <Search size={18} className={styles.searchIcon} />
          <input 
            type="text" 
            placeholder="İş konusu veya nota göre filtrele..." 
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
        <button className={styles.advancedFilterBtn}><Filter size={18} /> Gelişmiş Filtreleme</button>
      </div>

      <DataTable columns={columns} data={filteredAnalyses} />
    </div>
  );
};

export default RiskAnalysisPage;
