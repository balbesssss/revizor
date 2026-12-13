import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiFetch } from '../api';
import UserPanel from './UserPanel';
import styles from './RevizorPage.module.css';

const API_BASE = 'http://localhost:5196';

function formatDate(value) {
  if (!value) return '—';
  const d = new Date(value);
  return isNaN(d.getTime()) ? '—' : d.toLocaleDateString('ru-RU');
}

function formatTime(value) {
  if (!value) return '—';
  const d = new Date(value);
  return isNaN(d.getTime())
    ? '—'
    : d.toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit' });
}

function RevizorPage() {
  const [assigments, setAssigments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [downloading, setDownloading] = useState(false);
  const [format, setFormat] = useState('xlsx'); // ← формат по умолчанию
  const navigate = useNavigate();

  useEffect(() => {
    let cancelled = false;

    apiFetch(`${API_BASE}/plan-assigment/current`, { method: 'GET' })
      .then((res) => {
        if (res.status === 404) return { data: [] };
        if (!res.ok) throw new Error(`Ошибка ${res.status}`);
        return res.json();
      })
      .then((body) => {
        if (cancelled) return;
        
        const candidate = body?.data?.assigments || body?.data?.items;
        const raw = Array.isArray(candidate) ? candidate : [];

        const sorted = [...raw].sort(
          (a, b) => new Date(b.passAt).getTime() - new Date(a.passAt).getTime()
        );
        setAssigments(sorted);
      })
      .catch((err) => {
        if (!cancelled) setError(err.message || 'Не удалось загрузить план');
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, []);

  const handleDownloadPlan = async () => {
    setDownloading(true);
    try {
      const res = await apiFetch(`${API_BASE}/plan-assigment/current?format=${format}`);
      if (!res.ok) throw new Error('Ошибка скачивания');

      const blob = await res.blob();
      const url = URL.createObjectURL(blob);

      const disposition = res.headers.get('Content-Disposition') || '';
      const match = disposition.match(/filename\*?=(?:UTF-8''|")?([^";]+)/i);
      const fileName = match
        ? decodeURIComponent(match[1].replace(/"/g, ''))
        : `current_plan_${new Date().toISOString().split('T')[0]}.${format}`;

      const a = document.createElement('a');
      a.href = url;
      a.download = fileName;
      document.body.appendChild(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(url);
    } catch (err) {
      alert(err.message);
    } finally {
      setDownloading(false);
    }
  };

  const handleCardClick = async (a) => {
    if (a.isDone) {
      const res = await apiFetch(`${API_BASE}/record/${a.id}`);
      if (!res.ok) {
        alert('Не удалось загрузить запись');
        return;
      }
      const body = await res.json();
      const record = body.data;
      navigate(`/record/edit/${a.id}`, { state: { record, assigment: a } });
      return;
    }
    navigate(`/record/${a.id}`, {
      state: {
        assigmentId: a.id,
        facilityTitle: a.facilityTitle,
        facilityLocation: a.facilityLocation,
        passAt: a.passAt,
      },
    });
  };

  return (
    <div className={styles.page}>
      <header className={styles.header}>
        <button className={styles.navButton} onClick={() => navigate('/reports')}>
          Отчёты
        </button>
        <UserPanel />
      </header>

      <main className={styles.content}>
        {/* Блок скачивания текущего плана */}
        {!loading && !error && assigments.length > 0 && (
          <div style={{ 
            display: 'flex', 
            gap: '10px', 
            alignItems: 'center', 
            marginBottom: '20px' 
          }}>
            <select
              value={format}
              onChange={(e) => setFormat(e.target.value)}
              style={{
                padding: '8px 12px',
                borderRadius: '8px',
                border: '1px solid var(--border)',
                background: 'var(--bg)',
                color: 'var(--text-h)',
                fontFamily: 'var(--sans)',
                cursor: 'pointer'
              }}
            >
              <option value="xlsx">Excel (.xlsx)</option>
              <option value="pdf">PDF (.pdf)</option>
              <option value="txt">Текст (.txt)</option>
            </select>

            <button
              className={styles.navButton}
              onClick={handleDownloadPlan}
              disabled={downloading}
            >
              {downloading ? 'Скачивание…' : 'Скачать текущий план'}
            </button>
          </div>
        )}

        {loading && <div className={styles.message}>Загрузка плана…</div>}
        {!loading && error && <div className={styles.error}>{error}</div>}
        {!loading && !error && assigments.length === 0 && (
          <div className={styles.message}>Активного плана нет</div>
        )}
        {!loading && !error && assigments.length > 0 && (
          <div className={styles.list}>
            {assigments.map((a, index) => (
              <button
                key={a.id}
                className={`${styles.card} ${a.isDone ? styles.cardDone : ''}`}
                onClick={() => handleCardClick(a)}
                style={{ animationDelay: `${index * 0.06}s` }}
              >
                <span className={styles.cardRow}>
                  <span className={styles.cardLabel}>Дата</span>
                  <span className={styles.cardValue}>{formatDate(a.passAt)}</span>
                </span>
                <span className={styles.cardRow}>
                  <span className={styles.cardLabel}>Объект</span>
                  <span className={styles.cardValue}>
                    {a.facilityTitle} {a.facilityLocation}
                  </span>
                </span>
                <span className={styles.cardRow}>
                  <span className={styles.cardLabel}>Время начала</span>
                  <span className={styles.cardValue}>{formatTime(a.passAt)}</span>
                </span>
                {a.isDone && (
                  <span className={styles.cardStatus}>✔ Выполнено (нажмите для изменения)</span>
                )}
              </button>
            ))}
          </div>
        )}
      </main>
    </div>
  );
}

export default RevizorPage;