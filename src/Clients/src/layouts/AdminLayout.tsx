import React, { useState } from 'react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { 
  LayoutDashboard, 
  FileCheck, 
  Users, 
  FileText, 
  LineChart, 
  Settings as SettingsIcon, 
  LogOut, 
  Menu,
  ChevronLeft,
  Search,
  User as UserIcon
} from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import styles from './AdminLayout.module.css';

const AdminLayout: React.FC = () => {
  const [isSidebarOpen, setSidebarOpen] = useState(true);
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const toggleSidebar = () => setSidebarOpen(!isSidebarOpen);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const navItems = [
    { icon: <LayoutDashboard size={20} />, label: 'Dashboard', path: '/' },
    { icon: <FileCheck size={20} />, label: 'Anlaşmalar', path: '/agreements' },
    { icon: <Users size={20} />, label: 'İş Ortakları', path: '/partners' },
    { icon: <FileText size={20} />, label: 'İş Konuları', path: '/topics' },
    { icon: <LineChart size={20} />, label: 'Risk Analizi', path: '/risk' },
  ];

  return (
    <div className={styles.container}>
      {/* Sidebar */}
      <aside className={`${styles.sidebar} ${!isSidebarOpen ? styles.collapsed : ''} glass`}>
        <div className={styles.sidebarHeader}>
          <div className={styles.logo}>
            <LineChart className={styles.logoIcon} />
            {isSidebarOpen && <span>HDI Yönetim</span>}
          </div>
          <button className={styles.sidebarToggle} onClick={toggleSidebar}>
            {isSidebarOpen ? <ChevronLeft size={18} /> : <Menu size={18} />}
          </button>
        </div>

        <nav className={styles.nav}>
          {navItems.map((item) => (
            <NavLink 
              key={item.path} 
              to={item.path} 
              className={({ isActive }) => `${styles.navLink} ${isActive ? styles.active : ''}`}
            >
              <span className={styles.navIcon}>{item.icon}</span>
              {isSidebarOpen && <span className={styles.navLabel}>{item.label}</span>}
            </NavLink>
          ))}
        </nav>

        <div className={styles.sidebarFooter}>
          {/* Settings moved to footer for clarity */}
          <NavLink 
            to="/settings" 
            className={({ isActive }) => `${styles.navLink} ${isActive ? styles.active : ''} ${styles.footerLink}`}
          >
            <span className={styles.navIcon}><SettingsIcon size={20} /></span>
            {isSidebarOpen && <span className={styles.navLabel}>Ayarlar</span>}
          </NavLink>

          <button onClick={handleLogout} className={styles.logoutButton}>
            <LogOut size={20} />
            {isSidebarOpen && <span>Çıkış Yap</span>}
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <main className={styles.main}>
        {/* Header */}
        <header className={`${styles.header} glass`}>
          <div className={styles.headerLeft}>
            <div className={styles.searchBar}>
              <Search size={18} className={styles.searchIcon} />
              <input type="text" placeholder="Hızlı ara..." />
            </div>
          </div>

          <div className={styles.headerRight}>
            <div className={styles.userProfile}>
              <div className={styles.userInfo}>
                <span className={styles.userName}>{user?.firstName || user?.userName}</span>
                <span className={styles.userRole}>Yönetici</span>
              </div>
              <div className={styles.userAvatar}>
                <UserIcon size={20} />
              </div>
            </div>
          </div>
        </header>

        {/* Content Area */}
        <div className={styles.content}>
          <Outlet />
        </div>
      </main>
    </div>
  );
};

export default AdminLayout;
