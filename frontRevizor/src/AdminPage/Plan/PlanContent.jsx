import { useEffect, useState } from "react";
import styles from '../Role/RolePage.module.css';
import { apiFetch } from "../../api";
import PlanModal from "./PlanModal";
import AssignmentAddModal from "./AssigmentAddModal";
import { useDebounce } from '../../hooks/useDebounce';
import Pagination from '../../components/Pagination';

function PlanContent() {
    const [plan, setPlan] = useState([]);
    const [selectedPlan, setSelectedPlan] = useState(null);
    const [isSelect, setIsSelect] = useState(false);
    const [dataSelectedPlan, setDataSelectedPlan] = useState([]);
    const [planModalOpen, setPlanModalOpen] = useState(false);
    const [isAddAssignmentOpen, setIsAddAssignmentOpen] = useState(false);

    const [page, setPage] = useState(1);
    const [pageSize] = useState(10);
    const [search, setSearch] = useState('');
    const [sortBy, setSortBy] = useState('createdat');
    const [desc, setDesc] = useState(true);
    const [pagination, setPagination] = useState({ totalPages: 0, hasNextPage: false, hasPreviousPage: false });

    const debouncedSearch = useDebounce(search, 500);
    const authHeaders = () => ({ 'Authorization': `Bearer ${localStorage.getItem('token')}` });

    useEffect(() => {
        if (!selectedPlan) return;
        apiFetch(`http://localhost:5196/plan-assigment/${selectedPlan.id}`, { headers: authHeaders() })
            .then(res => res.json())
            .then(data => setDataSelectedPlan(data.data.items || []));
    }, [selectedPlan]);

    const loadPlans = () => {
        const params = new URLSearchParams({
            page: String(page),
            pageSize: String(pageSize),
            ...(debouncedSearch && { search: debouncedSearch }),
            sortBy,
            desc: String(desc)
        });
        apiFetch(`http://localhost:5196/plan?${params}`, { headers: authHeaders() })
            .then(res => res.json())
            .then(data => {
                setPlan(data.data.items || []);
                setPagination({
                    totalPages: data.data.totalPages,
                    hasNextPage: data.data.hasNextPage,
                    hasPreviousPage: data.data.hasPreviousPage
                });
            });
    };

    useEffect(() => {
        if (!isSelect) loadPlans(); 
    }, [page, debouncedSearch, sortBy, desc, isSelect]);

    const handleSort = (field) => {
        if (sortBy === field) setDesc(!desc);
        else { setSortBy(field); setDesc(false); }
        setPage(1);
    };

    const handlePlanSaved = () => {
        setPlanModalOpen(false);
        setSelectedPlan(null);
        loadPlans();
    };

    const handleAssignmentAdded = async () => {
        setIsAddAssignmentOpen(false);
        if (!selectedPlan) return;
        const res = await apiFetch(`http://localhost:5196/plan-assigment/${selectedPlan.id}`, { headers: authHeaders() });
        const data = await res.json();
        setDataSelectedPlan(data.data.items || []);
    };

    const handleArchive = async () => {
        if (!confirm(`Архивировать план «${selectedPlan.name}»?`)) return;
        const res = await apiFetch('http://localhost:5196/plan/archived', {
            method: 'POST',
            headers: authHeaders()
        });
        if (res.ok) {
            setSelectedPlan(prev => prev ? { ...prev, isArchived: true } : null);
            loadPlans();
        } else {
            alert('Ошибка архивирования');
        }
    };

    if (isSelect && selectedPlan) {
        return (
            <div>
                <button onClick={() => { setIsSelect(false); setSelectedPlan(null); }}>← Назад к списку</button>
                <div className={styles.header}>
                    <h1>{selectedPlan.name} {selectedPlan.isArchived && '(архивный)'}</h1>
                    <div>
                        <button onClick={() => setPlanModalOpen(true)}>Изменить план</button>
                        <button onClick={() => setIsAddAssignmentOpen(true)}>+ Добавить назначение</button>
                        {!selectedPlan.isArchived && <button onClick={handleArchive}>Архивировать</button>}
                    </div>
                </div>

                {dataSelectedPlan.length === 0 ? (
                    <h2>Назначений пока нет</h2>
                ) : (
                    <table className={styles.table}>
                        <thead>
                            <tr><th>Объект</th><th>Начало обхода</th><th>Ревизоры</th><th>Ответственный</th></tr>
                        </thead>
                        <tbody>
                            {dataSelectedPlan.map(dp => (
                                <tr key={dp.facilityId || dp.id}>
                                    <td>{dp.facility}</td>
                                    <td>{new Date(dp.passAt).toLocaleString('ru-RU')}</td>
                                    <td><ul>{dp.revizors?.map(rev => <li key={rev.id}>{rev.fullName}</li>)}</ul></td>
                                    <td>{dp.responsiblePerson?.fullName || 'Не назначен'}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}

                {planModalOpen && (
                    <PlanModal 
                        plan={selectedPlan}
                        onSave={handlePlanSaved} 
                        onClose={() => setPlanModalOpen(false)} 
                    />
                )}
                {isAddAssignmentOpen && (
                    <AssignmentAddModal planId={selectedPlan.id} onSave={handleAssignmentAdded} onClose={() => setIsAddAssignmentOpen(false)} />
                )}
            </div>
        );
    }

    return (
        <div>
            <div className={styles.header}>
                <h2>Планы</h2>
                <input 
                    type="text" 
                    placeholder="Поиск по названию..." 
                    value={search} 
                    onChange={(e) => { setSearch(e.target.value); setPage(1); }} 
                />
                <button onClick={() => { setSelectedPlan(null); setPlanModalOpen(true); }}>+ Добавить</button>
            </div>

            <table className={styles.table}>
                <thead>
                    <tr>
                        <th onClick={() => handleSort('name')} style={{cursor:'pointer'}}>
                            Название {sortBy === 'name' && (desc ? '▼' : '▲')}
                        </th>
                        <th onClick={() => handleSort('createdat')} style={{cursor:'pointer'}}>
                            Дата создания {sortBy === 'createdat' && (desc ? '▼' : '▲')}
                        </th>
                        <th onClick={() => handleSort('periodstart')} style={{cursor:'pointer'}}>
                            Начало {sortBy === 'periodstart' && (desc ? '▼' : '▲')}
                        </th>
                        <th>Конец</th>
                        <th>Архивный</th>
                    </tr>
                </thead>
                <tbody>
                    {plan.map(p => (
                        <tr key={p.id} onClick={() => { setIsSelect(true); setSelectedPlan(p); }}>
                            <td>{p.name}</td>
                            <td>{new Date(p.createdAt).toLocaleDateString('ru-RU')}</td>
                            <td>{p.periodStart}</td>
                            <td>{p.periodEnd}</td>
                            <td>{p.isArchived ? 'да' : 'нет'}</td>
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

            {planModalOpen && (
                <PlanModal 
                    plan={null}
                    onSave={handlePlanSaved} 
                    onClose={() => setPlanModalOpen(false)} 
                />
            )}
        </div>
    );
}

export default PlanContent;