import { useEffect, useState } from 'react';
import styles from './ReportContent.module.css';
import { apiFetch } from '../../api';
import { useDebounce } from '../../hooks/useDebounce';
import Pagination from '../../components/Pagination';

function ReportContent() {
  const [report, setReport] = useState([]);
  const [plan, setPlan] = useState([]);
  const [isMenuOpen, setIsMenuOpen] = useState(false);

  const [page, setPage] = useState(1);
  const [pageSize] = useState(10);
  const [search, setSearch] = useState('');
  const [sortBy, setSortBy] = useState('createdat');
  const [desc, setDesc] = useState(true);
  const [pagination, setPagination] = useState({ totalPages: 0, hasNextPage: false, hasPreviousPage: false });

  const debouncedSearch = useDebounce(search, 500);

  useEffect(() => {
    apiFetch('http://localhost:5196/plan?pageSize=1000') // Берем все планы для меню
      .then(res => res.json())
      .then(data => {
        const items = data?.data?.items ?? data?.data ?? [];
        setPlan(Array.isArray(items) ? items : []);
      })
      .catch(err => console.error(err));
  }, []);

  const loadReports = () => {
    const params = new URLSearchParams({
      page: String(page),
      pageSize: String(pageSize),
      ...(debouncedSearch && { search: debouncedSearch }),
      sortBy,
      desc: String(desc)
    });

    apiFetch(`http://localhost:5196/reports?${params}`)
      .then(res => res.json())
      .then(data => {
        const items = data?.data?.items ?? data?.data ?? [];
        setReport(Array.isArray(items) ? items : []);
        setPagination({
          totalPages: data?.data?.totalPages ?? 0,
          hasNextPage: data?.data?.hasNextPage ?? false,
          hasPreviousPage: data?.data?.hasPreviousPage ?? false
        });
      })
      .catch(err => console.error(err));
  };

  useEffect(() => {
    loadReports();
  }, [page, debouncedSearch, sortBy, desc]);

  const handleSort = (field) => {
    if (sortBy === field) setDesc(!desc);
    else { setSortBy(field); setDesc(false); }
    setPage(1);
  };

  async function downloadReport(reportId) {
    try {
      const res = await apiFetch(`http://localhost:5196/reports/${reportId}/download`);
      if (!res.ok) throw new Error('Ошибка скачивания');

      const contentDisposition = res.headers.get('Content-Disposition');
      let fileName = `report_${reportId}.xlsx`;
      if (contentDisposition) {
        const match = contentDisposition.match(/filename="?([^";]+)"?/);
        if (match) fileName = match[1];
      }

      const blob = await res.blob();
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      alert(err.message);
    }
  }

  async function generateReport(planId) {
    try {
      const res = await apiFetch(`http://localhost:5196/reports/${planId}/generate`, {
        method: 'GET'
      });
      if (!res.ok) throw new Error('Ошибка генерации');
      
      setIsMenuOpen(false);
      loadReports();
    } catch (err) {
      alert(err.message);
    }
  }

  return (
    <div>
      <div className={styles.header}>
        <h1>Отчеты</h1>
        
        <div style={{ display: 'flex', gap: '10px', alignItems: 'center' }}>
          <input 
            type="text" 
            placeholder="Поиск по названию..." 
            value={search} 
            onChange={(e) => { setSearch(e.target.value); setPage(1); }} 
          />

          <div className={styles.menuWrapper}>
            <button 
              className={styles.menuButton}
              onClick={() => setIsMenuOpen(!isMenuOpen)}
            >
              Сгенерировать отчет
            </button>
            
            {isMenuOpen && (
              <div className={styles.dropdownMenu}>
                {plan.length === 0 ? (
                  <p className={styles.empty}>Нет планов</p>
                ) : (
                  plan.map(p => (
                    <button
                      key={p.id}
                      className={styles.menuItem}
                      onClick={() => generateReport(p.id)}
                    >
                      {p.name}
                    </button>
                  ))
                )}
              </div>
            )}
          </div>
        </div>
      </div>

      {report.length === 0 ? (
        <h1>Отчетов пока нет</h1>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th onClick={() => handleSort('name')} style={{cursor:'pointer'}}>
                  Название {sortBy === 'name' && (desc ? '▼' : '▲')}
                </th>
                <th onClick={() => handleSort('periodstart')} style={{cursor:'pointer'}}>
                  Период {sortBy === 'periodstart' && (desc ? '▼' : '▲')}
                </th>
                <th>Действие</th>
              </tr>
            </thead>
            <tbody>
              {report.map(element => (
                <tr key={element.id}>
                  <td>{element.name}</td>
                  <td>{element.periodStart} — {element.periodEnd}</td>
                  <td>
                    <button onClick={() => downloadReport(element.id)} className={styles.button}>
                      Скачать
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          <Pagination 
            page={page} 
            totalPages={pagination.totalPages} 
            hasNextPage={pagination.hasNextPage} 
            hasPreviousPage={pagination.hasPreviousPage} 
            onPageChange={setPage} 
          />
        </>
      )}
    </div>
  );
}

export default ReportContent;