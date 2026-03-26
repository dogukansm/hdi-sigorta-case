import React, { useState, useEffect } from 'react';
import { 
  AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Legend
} from 'recharts';
import { 
  TrendingUp, 
  Users, 
  FileCheck, 
  AlertTriangle,
  ArrowUpRight,
  ArrowDownRight,
  Loader2,
  FileText
} from 'lucide-react';
import type { Agreement, Partner, RiskAnalysis, BusinessTopic, IDataResult } from '../types';
import api from '../api/axiosInstance';
import styles from './Dashboard.module.css';

const COLORS = ['#f43f5e', '#fbbf24', '#3b82f6', '#10b981'];

const StatCard = ({ title, value, change, icon, color, isLoading }: any) => (
  <div className={`${styles.statCard} glass fade-in`}>
    <div className={styles.statIcon} style={{ backgroundColor: `${color}20`, color }}>
      {icon}
    </div>
    <div className={styles.statContent}>
      <h3 className={styles.statTitle}>{title}</h3>
      {isLoading ? (
        <div className={styles.skeletonValue}></div>
      ) : (
        <div className={styles.statValue}>{value}</div>
      )}
      <div className={`${styles.statChange} ${change >= 0 ? styles.positive : styles.negative}`}>
        {change >= 0 ? <ArrowUpRight size={14} /> : <ArrowDownRight size={14} />}
        <span>%{Math.abs(change)}</span>
      </div>
    </div>
  </div>
);

const Dashboard: React.FC = () => {
  const [stats, setStats] = useState({
    totalAgreements: 0,
    totalPartners: 0,
    avgRisk: 0,
    criticalAlerts: 0,
    totalTopics: 0
  });
  const [pieData, setPieData] = useState<any[]>([]);
  const [lineData, setLineData] = useState<any[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    fetchDashboardData();
  }, []);

  const fetchDashboardData = async () => {
    setIsLoading(true);
    try {
      const [agreementsRes, partnersRes, analysisRes, topicsRes] = await Promise.all([
        api.get('/Agreement') as unknown as IDataResult<Agreement[]>,
        api.get('/Partner') as unknown as IDataResult<Partner[]>,
        api.get('/RiskAnalysis') as unknown as IDataResult<RiskAnalysis[]>,
        api.get('/BusinessTopic') as unknown as IDataResult<BusinessTopic[]>
      ]);

      const agreements = agreementsRes.data || [];
      const partners = partnersRes.data || [];
      const analyses = analysisRes.data || [];
      const topics = topicsRes.data || [];

      // 1. Stats Calculation
      const avgRisk = analyses.length > 0 
        ? (analyses.reduce((acc, curr) => acc + curr.riskScore, 0) / analyses.length).toFixed(1)
        : 0;
      
      const criticals = analyses.filter(a => a.riskLevel === 3).length;

      setStats({
        totalAgreements: agreements.length,
        totalPartners: partners.length,
        avgRisk: Number(avgRisk),
        criticalAlerts: criticals,
        totalTopics: topics.length
      });

      // 2. Pie Chart: Risk Distribution (Real DB Based)
      const riskDist = [
        { name: 'Kritik Risk', value: analyses.filter(a => a.riskLevel === 3).length },
        { name: 'Yüksek Risk', value: analyses.filter(a => a.riskLevel === 2).length },
        { name: 'Orta Risk', value: analyses.filter(a => a.riskLevel === 1).length },
        { name: 'Düşük Risk', value: analyses.filter(a => a.riskLevel === 0).length },
      ].filter(d => d.value > 0);

      setPieData(riskDist.length > 0 ? riskDist : [{ name: 'Veri Yok', value: 1 }]);

      // 3. Line Chart: Monthly Trend (Real DB Based grouping)
      const processedLineData = topics.reduce((acc: any[], topic) => {
        const date = new Date(topic.createdAt || Date.now());
        const monthYear = date.toLocaleString('tr-TR', { month: 'short' });
        
        let existing = acc.find(d => d.name === monthYear);
        if (existing) {
          existing.value += 1;
          // If calculatedRisk is > 70, count as risk event
          if (topic.calculatedRisk && topic.calculatedRisk > 70) existing.risk += 1;
        } else {
          acc.push({ 
            name: monthYear, 
            value: 1, 
            risk: (topic.calculatedRisk && topic.calculatedRisk > 70) ? 1 : 0 
          });
        }
        return acc;
      }, []);

      // If no data, provide at least the current month
      if (processedLineData.length === 0) {
        const currentMonth = new Date().toLocaleString('tr-TR', { month: 'short' });
        processedLineData.push({ name: currentMonth, value: 0, risk: 0 });
      }

      setLineData(processedLineData.sort((a, b) => {
        const months = ['Oca', 'Şub', 'Mar', 'Nis', 'May', 'Haz', 'Tem', 'Ağu', 'Eyl', 'Eki', 'Kas', 'Ara'];
        return months.indexOf(a.name) - months.indexOf(b.name);
      }));

    } catch (err) {
      console.error('Dashboard load failed', err);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className={styles.container}>
      <header className={styles.header}>
        <div className={styles.welcome}>
          <h1>Analitik Kontrol Paneli</h1>
          <p>Sistem genelindeki performans ve anlık risk analizi dağılımı.</p>
        </div>
        <div className={styles.actions}>
          <button className={styles.refreshBtn} onClick={fetchDashboardData}>
            {isLoading ? <Loader2 className={styles.spin} size={18} /> : null}
            Yenile
          </button>
        </div>
      </header>

      {/* Stats Grid */}
      <div className={styles.statsGrid}>
        <StatCard 
          title="Toplam Anlaşma" 
          value={stats.totalAgreements} 
          change={12} 
          icon={<FileCheck size={24} />} 
          color="#5c6eff" 
          isLoading={isLoading}
        />
        <StatCard 
          title="İş Ortakları" 
          value={stats.totalPartners} 
          change={2} 
          icon={<Users size={24} />} 
          color="#10b981" 
          isLoading={isLoading}
        />
        <StatCard 
          title="İş Konuları" 
          value={stats.totalTopics} 
          change={8} 
          icon={<FileText size={24} />} 
          color="#8b5cf6" 
          isLoading={isLoading}
        />
        <StatCard 
          title="Kritik Riskler" 
          value={stats.criticalAlerts} 
          change={stats.criticalAlerts > 0 ? 5 : 0} 
          icon={<AlertTriangle size={24} />} 
          color="#f43f5e" 
          isLoading={isLoading}
        />
      </div>

      <div className={styles.chartsGrid}>
        {/* Main Chart */}
        <div className={`${styles.chartBox} glass fade-in`}>
          <div className={styles.chartHeader}>
            <h2 className={styles.chartTitle}>İş Hacmi ve Risk Trendi</h2>
            <div className={styles.chartLegend}>
              <div className={styles.legendItem}><span className={styles.dot} style={{backgroundColor: '#5c6eff'}}></span> Talep</div>
              <div className={styles.legendItem}><span className={styles.dot} style={{backgroundColor: '#f43f5e'}}></span> Risk</div>
            </div>
          </div>
          <div className={styles.chartBody}>
            <ResponsiveContainer width="100%" height={300}>
              <AreaChart data={lineData}>
                <defs>
                  <linearGradient id="colorValue" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#5c6eff" stopOpacity={0.3}/>
                    <stop offset="95%" stopColor="#5c6eff" stopOpacity={0}/>
                  </linearGradient>
                  <linearGradient id="colorRisk" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#f43f5e" stopOpacity={0.3}/>
                    <stop offset="95%" stopColor="#f43f5e" stopOpacity={0}/>
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="#334155" vertical={false} />
                <XAxis dataKey="name" stroke="#94a3b8" fontSize={12} tickLine={false} axisLine={false} />
                <YAxis stroke="#94a3b8" fontSize={12} tickLine={false} axisLine={false} />
                <Tooltip 
                  contentStyle={{ backgroundColor: '#1e293b', border: '1px solid #334155', borderRadius: '8px' }}
                  itemStyle={{ color: '#f8fafc' }}
                />
                <Area type="monotone" dataKey="value" stroke="#5c6eff" strokeWidth={2} fillOpacity={1} fill="url(#colorValue)" />
                <Area type="monotone" dataKey="risk" stroke="#f43f5e" strokeWidth={2} fillOpacity={1} fill="url(#colorRisk)" />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Side Chart (Risk Dist) */}
        <div className={`${styles.chartBox} glass fade-in`}>
          <div className={styles.chartHeader}>
            <h2 className={styles.chartTitle}>Analiz Dağılımı</h2>
          </div>
          <div className={styles.chartBody}>
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={pieData}
                  cx="50%"
                  cy="50%"
                  innerRadius={60}
                  outerRadius={80}
                  paddingAngle={5}
                  dataKey="value"
                >
                  {pieData.map((_, index) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip 
                   contentStyle={{ backgroundColor: '#1e293b', border: '1px solid #334155', borderRadius: '8px' }}
                />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
