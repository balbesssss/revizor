import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiFetch } from '../api';
import UserPanel from './UserPanel';
import styles from './ReportsPage.module.css';

const API_BASE = 'http://localhost:5196';

function ReportsPage() {
  const [reports, setReports] = useState([]);
  const [currentPlan, setCurrentPlan] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [downloadingId, setDownloadingId] = useState(null);
  const [generating, setGenerating] = useState(false);
  const navigate = useNavigate();

  const authHeaders = () => ({ 'Authorization': `Bearer ${localStorage.getItem('token')}` });

  const loadReports = () => {
    apiFetch(`${API_BASE}/reports/`, { headers: authHeaders() })
      .then(res => {
        if (!res.ok) throw new Error(`Ошибка ${res.status}`);
        return res.json();
      })
      .then(body => {
        const items = body?.data?.items ?? body?.data ?? [];
        setReports(Array.isArray(items) ? items : []);
      })
      .catch(err => setError(err.message))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    let cancelled = false;

    // Загрузка текущего плана
    apiFetch(`${API_BASE}/plan-assigment/current`, { headers: authHeaders() })
      .then(res => res.json())
      .then(body => {
        if (cancelled) return;
        const data = body?.data;
        if (data?.planId) {
          setCurrentPlan({ id: data.planId, name: data.namePlan });
        } else if (Array.isArray(data) && data.length > 0) {
          setCurrentPlan({ id: data[0].planId, name: 'Текущий план' });
        }
      })
      .catch(() => {});

    // Загрузка отчётов
    loadReports();

    return () => { cancelled = true; };
  }, []);

  const handleGenerate = async () => {
    if (!currentPlan?.id) {
      alert('Нет активного плана для генерации отчёта');
      return;
    }
    setGenerating(true);
    try {
      const res = await apiFetch(`${API_BASE}/reports/${currentPlan.id}/generate`, {
        method: 'GET',
        headers: authHeaders()
      });
      if (!res.ok) throw new Error('Ошибка генерации');
      
      // После генерации перезагружаем список отчётов
      loadReports();
    } catch (err) {
      alert(err.message);
    } finally {
      setGenerating(false);
    }
  };

  const handleDownload = async (report) => {
    setError(null);
    setDownloadingId(report.id);
    try {
      const res = await apiFetch(`${API_BASE}/reports/${report.id}/download`, { headers: authHeaders() });
      if (!res.ok) {
        const body = await res.json().catch(() => null);
        throw new Error(body?.message || `Ошибка ${res.status}`);
      }

      const blob = await res.blob();
      const url = URL.createObjectURL(blob);
      const disposition = res.headers.get('Content-Disposition') || '';
      const match = disposition.match(/filename\*?=(?:UTF-8''|")?([^";]+)/i);
      const filename = match
        ? decodeURIComponent(match[1].replace(/"/g, ''))
        : `${report.name}_${report.periodStart}.xlsx`;

      const a = document.createElement('a');
      a.href = url;
      a.download = filename;
      document.body.appendChild(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(url);
    } catch (err) {
      setError(err.message);
    } finally {
      setDownloadingId(null);
    }
  };

  return (
    <div className={styles.page}>
      <header className={styles.header}>
        <button className={styles.navButton} onClick={() => navigate('/revizor')}>
          ← На главную
        </button>
        <UserPanel />
      </header>

      <main className={styles.content}>
        {currentPlan && (
          <div style={{ marginBottom: '20px' }}>
            <button className={styles.navButton} onClick={handleGenerate} disabled={generating}>
              {generating ? 'Генерация…' : `Сгенерировать отчёт по плану «${currentPlan.name}»`}
            </button>
          </div>
        )}

        {loading && <div className={styles.message}>Загрузка отчётов…</div>}
        {!loading && error && <div className={styles.error}>{error}</div>}
        {!loading && !error && reports.length === 0 && (
          <div className={styles.message}>Отчётов пока нет</div>
        )}
        {!loading && !error && reports.length > 0 && (
          <div className={styles.grid}>
            {reports.map((r, index) => (
              <button
                key={r.id}
                className={styles.card}
                onClick={() => handleDownload(r)}
                disabled={downloadingId === r.id}
                style={{ animationDelay: `${index * 0.05}s` }}
                title={`${r.name} (${r.periodStart} — ${r.periodEnd})`}
              >
                <span className={styles.cardTitle}>{r.name}</span>
                <span className={styles.cardStatus}>
                  {r.periodStart} — {r.periodEnd}
                </span>
                <span className={styles.cardStatus}>
                  {downloadingId === r.id ? 'Скачивание…' : 'Скачать'}
                </span>
              </button>
            ))}
          </div>
        )}
      </main>
    </div>
  );
}

export default ReportsPage;