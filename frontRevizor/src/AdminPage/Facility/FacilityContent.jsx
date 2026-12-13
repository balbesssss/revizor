import { useEffect, useState } from "react";
import styles from '../Role/RolePage.module.css';
import { apiFetch } from "../../api";
import FacilityModal from "./FacilityModal"; 
import { useDebounce } from '../../hooks/useDebounce';
import Pagination from '../../components/Pagination';

function FacilityContent () {
    const [facility, setFacility] = useState([]);
    const [loading, setLoading] = useState(true);
    const [selectedFacility, setSelectedFacility] = useState(null);
    const [modalOpen, setModalOpen] = useState(false);

    const [page, setPage] = useState(1);
    const [pageSize] = useState(10);
    const [search, setSearch] = useState('');
    const [sortBy, setSortBy] = useState('title');
    const [desc, setDesc] = useState(false);
    const [pagination, setPagination] = useState({ totalPages: 0, hasNextPage: false, hasPreviousPage: false });

    const debouncedSearch = useDebounce(search, 500);

    const loadFacilities = () => {
        setLoading(true);
        const params = new URLSearchParams({
            page: String(page),
            pageSize: String(pageSize),
            ...(debouncedSearch && { search: debouncedSearch }),
            sortBy,
            desc: String(desc)
        });

        apiFetch(`http://localhost:5196/facility?${params}`, {
            headers: { 'Authorization': `Bearer ${localStorage.getItem('token')}` }
        })
        .then(res => res.json())
        .then(data => {
            setFacility(data.data.items || []);
            setPagination({
                totalPages: data.data.totalPages,
                hasNextPage: data.data.hasNextPage,
                hasPreviousPage: data.data.hasPreviousPage
            });
            setLoading(false);
        })
        .catch(() => setLoading(false));
    };

    useEffect(() => {
        loadFacilities();
    }, [page, debouncedSearch, sortBy, desc]);

    const handleSort = (field) => {
        if (sortBy === field) setDesc(!desc);
        else { setSortBy(field); setDesc(false); }
        setPage(1);
    };

    const handleDelete = async () => {
        if (!confirm('Удалить объект?')) { setSelectedFacility(null); return; }
        const res = await apiFetch(`http://localhost:5196/facility/${selectedFacility.id}`, {
            method: "DELETE"
        });
        if (res.ok) {
            setSelectedFacility(null);
            loadFacilities();
        } else {
            alert("Ошибка удаления");
        }
    }; 

    const handleSave = () => {
        setSelectedFacility(null);
        setModalOpen(false);
        loadFacilities();
    };

    if (loading) return <h1>Загрузка...</h1>;

    return (
        <div>
            <div className={styles.header}>
                <h2>Объекты</h2>
                <input 
                    type="text" 
                    placeholder="Поиск по названию или адресу..." 
                    value={search} 
                    onChange={(e) => { setSearch(e.target.value); setPage(1); }} 
                />
                <button onClick={() => { setSelectedFacility(null); setModalOpen(true); }}>+ Добавить</button>
            </div>

            {selectedFacility && (
                <div className={styles.actions}>
                    <span>Выбрано: {selectedFacility.title}</span>
                    <button onClick={() => { setModalOpen(true); }}>Изменить</button>
                    <button onClick={() => handleDelete()}>Удалить</button>
                    <button onClick={() => setSelectedFacility(null)}>Отмена</button>
                </div>
            )}

            <table className={styles.table}>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th onClick={() => handleSort('title')} style={{cursor:'pointer'}}>
                            Название {sortBy === 'title' && (desc ? '▼' : '▲')}
                        </th>
                        <th onClick={() => handleSort('location')} style={{cursor:'pointer'}}>
                            Адрес {sortBy === 'location' && (desc ? '▼' : '▲')}
                        </th>
                    </tr>
                </thead>
                <tbody>
                    {facility.map(f => (
                        <tr
                            key={f.id}
                            onClick={() => setSelectedFacility(f)}
                            className={selectedFacility?.id === f.id ? styles.selected : ''}
                        >
                            <td>{f.id}</td>
                            <td>{f.title}</td>
                            <td>{f.location}</td>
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

            {modalOpen && (
                <FacilityModal 
                    facility={selectedFacility}
                    onSave={handleSave}
                    onClose={() => { setModalOpen(false); setSelectedFacility(null); }}
                />
            )}
        </div>
    );
} 

export default FacilityContent;