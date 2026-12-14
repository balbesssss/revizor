import { useEffect, useState } from "react";
import styles from '../Role/RolePage.module.css';
import { apiFetch } from "../../api";
import UserAddModal from './UserAddModal';
import { useDebounce } from '../../hooks/useDebounce';
import Pagination from '../../components/Pagination';

function UserContent() {
    const [users, setUsers] = useState([]);
    const [roles, setRoles] = useState([]);
    const [loading, setLoading] = useState(true);
    const [selectedUser, setSelectedUser] = useState(null);
    const [modalOpen, setModalOpen] = useState(false);
    const [editingUser, setEditingUser] = useState(null);

    const [page, setPage] = useState(1);
    const [pageSize] = useState(10);
    const [search, setSearch] = useState('');
    const [sortBy, setSortBy] = useState('createdat');
    const [desc, setDesc] = useState(true);
    const [pagination, setPagination] = useState({ totalPages: 0, hasNextPage: false, hasPreviousPage: false });

    const debouncedSearch = useDebounce(search, 500);
    const authHeaders = () => ({ 'Authorization': `Bearer ${localStorage.getItem('token')}` });

    const loadUsers = () => {
        setLoading(true);
        const params = new URLSearchParams({
            page: String(page),
            pageSize: String(pageSize),
            ...(debouncedSearch && { search: debouncedSearch }),
            sortBy,
            desc: String(desc)
        });

        apiFetch(`http://localhost:5196/users?${params}`, { headers: authHeaders() })
            .then(res => res.json())
            .then(data => {
                setUsers(data.data.items || []);
                setPagination({
                    totalPages: data.data.totalPages,
                    hasNextPage: data.data.hasNextPage,
                    hasPreviousPage: data.data.hasPreviousPage
                });
                setLoading(false);
            })
            .catch(() => setLoading(false));
    };

    const loadRoles = () => {
        apiFetch("http://localhost:5196/roles", { headers: authHeaders() })
            .then(res => res.json())
            .then(data => setRoles(data.data ?? data));
    };

    useEffect(() => { loadUsers(); }, [page, debouncedSearch, sortBy, desc]);
    useEffect(() => { loadRoles(); }, []);

    const handleSort = (field) => {
        if (sortBy === field) setDesc(!desc);
        else { setSortBy(field); setDesc(false); }
        setPage(1);
    };

    const handleDelete = async (id) => {
        if (!window.confirm('Удалить пользователя?')) return;
        const res = await apiFetch(`http://localhost:5196/users/${id}`, { method: 'DELETE', headers: authHeaders() });
        if (res.ok) { setSelectedUser(null); loadUsers(); }
    };

    const handleArchive = async (user) => {
        if (!window.confirm(`Архивировать пользователя «${user.fullName}»?`)) return;
        const res = await apiFetch(`http://localhost:5196/users/${user.id}/archive`, {
            method: 'POST',
            headers: authHeaders()
        });
        if (res.ok) {
            setSelectedUser(null);
            loadUsers();
        } else {
            alert('Ошибка архивирования');
        }
    };

    const handleUnarchive = async (user) => {
        if (!window.confirm(`Разархивировать пользователя «${user.fullName}»?`)) return;
        const res = await apiFetch(`http://localhost:5196/users/${user.id}/unarchive`, {
            method: 'POST',
            headers: authHeaders()
        });
        if (res.ok) {
            setSelectedUser(null);
            loadUsers();
        } else {
            alert('Ошибка разархивирования');
        }
    };

    if (loading) return <h1>Загрузка...</h1>;

    return (
        <div>
            <div className={styles.header}>
                <h2>Пользователи</h2>
                <input
                    type="text"
                    placeholder="Поиск по ФИО..."
                    value={search}
                    onChange={(e) => { setSearch(e.target.value); setPage(1); }}
                />
                <button onClick={() => { setEditingUser(null); setModalOpen(true); }}>+ Добавить</button>
            </div>

            {selectedUser && (
                <div className={styles.actions}>
                    <span>Выбрано: {selectedUser.fullName}</span>
                    <button onClick={() => { setEditingUser(selectedUser); setModalOpen(true); }}>Изменить</button>

                    {selectedUser.isActive ? (
                        <button onClick={() => handleArchive(selectedUser)}>Архивировать</button>
                    ) : (
                        <button onClick={() => handleUnarchive(selectedUser)}>Разархивировать</button>
                    )}

                    <button onClick={() => handleDelete(selectedUser.id)}>Удалить</button>
                    <button onClick={() => setSelectedUser(null)}>Отмена</button>
                </div>
            )}

            <table className={styles.table}>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th onClick={() => handleSort('name')} style={{ cursor: 'pointer' }}>
                            ФИО {sortBy === 'name' && (desc ? '▼' : '▲')}
                        </th>
                        <th onClick={() => handleSort('role')} style={{ cursor: 'pointer' }}>
                            Роль {sortBy === 'role' && (desc ? '▼' : '▲')}
                        </th>
                        <th onClick={() => handleSort('createdat')} style={{ cursor: 'pointer' }}>
                            Дата создания {sortBy === 'createdat' && (desc ? '▼' : '▲')}
                        </th>
                        <th>Статус</th>
                    </tr>
                </thead>
                <tbody>
                    {users.map(u => (
                        <tr
                            key={u.id}
                            onClick={() => setSelectedUser(u)}
                            className={selectedUser?.id === u.id ? styles.selected : ''}
                        >
                            <td>{u.id}</td>
                            <td>{u.fullName}</td>
                            <td>{u.role}</td>
                            <td>{new Date(u.createdAt).toLocaleString('ru-RU')}</td>
                            <td>{u.isActive ? 'Активен' : 'Архивный'}</td>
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
                <UserAddModal
                    user={editingUser}
                    roles={roles}
                    onSave={loadUsers}
                    onClose={() => { setModalOpen(false); setEditingUser(null); }}
                />
            )}
        </div>
    );
}
export default UserContent;