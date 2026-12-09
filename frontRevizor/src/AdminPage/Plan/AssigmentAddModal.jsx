import { useEffect, useState } from 'react';
import styles from '../Role/RoleEdit.module.css';
import { apiFetch } from '../../api';

function AssignmentAddModal({ planId, onSave, onClose }) {
    const [facilities, setFacilities] = useState([]);
    const [users, setUsers] = useState([]);
    
    // Стейт для списка назначений (каждое — это объект с полями)
    const [assignments, setAssignments] = useState([
        { facilityId: '', passAt: '', passById: '', responsiblePersonId: '' }
    ]);

    const authHeaders = () => ({ 'Authorization': `Bearer ${localStorage.getItem('token')}` });

    useEffect(() => {
        // Загружаем объекты и пользователей (используем ?pageSize=1000, чтобы взять всё)
        apiFetch('http://localhost:5196/facility?pageSize=1000', { headers: authHeaders() })
            .then(res => res.json())
            .then(data => {
                const items = data?.data?.items ?? data?.data ?? [];
                setFacilities(Array.isArray(items) ? items : []);
            });

        apiFetch('http://localhost:5196/users?pageSize=1000', { headers: authHeaders() })
            .then(res => res.json())
            .then(data => {
                const items = data?.data?.items ?? data?.data ?? [];
                setUsers(Array.isArray(items) ? items : []);
            });
    }, []);

    // Обработчик изменения поля в конкретной строке
    const handleChange = (index, field, value) => {
        const newAssignments = [...assignments];
        newAssignments[index][field] = value;
        setAssignments(newAssignments);
    };

    // Добавить новую пустую строку
    const addRow = () => {
        setAssignments([...assignments, { facilityId: '', passAt: '', passById: '', responsiblePersonId: '' }]);
    };

    // Удалить строку по индексу
    const removeRow = (index) => {
        if (assignments.length === 1) return; // Хотя бы одна строка должна остаться
        const newAssignments = assignments.filter((_, i) => i !== index);
        setAssignments(newAssignments);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        // Валидация: проверяем, что все строки заполнены
        const isValid = assignments.every(a => a.facilityId && a.passAt && a.passById);
        if (!isValid) {
            alert('Заполните объект, время и ревизора для всех строк');
            return;
        }

        // Формируем массив для отправки на бэкенд
        const payload = assignments.map(a => ({
            facilityId: a.facilityId,
            passAt: new Date(a.passAt).toISOString(),
            passById: a.passById,
            responsiblePersonId: a.responsiblePersonId || null
        }));

        const res = await apiFetch(`http://localhost:5196/plan-assigment/${planId}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', ...authHeaders() },
            body: JSON.stringify(payload) // Отправляем МАССИВ
        });

        if (res.ok) {
            onSave();
            onClose();
        } else {
            const err = await res.json().catch(() => null);
            alert(err?.message || 'Ошибка сохранения');
        }
    };

    return (
        <div className={styles.overlay} onClick={onClose}>
            <div className={styles.modal} onClick={(e) => e.stopPropagation()} style={{ minWidth: '800px', maxHeight: '90vh', overflowY: 'auto' }}>
                <h3>Добавить назначения</h3>
                <form onSubmit={handleSubmit}>
                    <table style={{ width: '100%', borderCollapse: 'collapse', marginBottom: '20px' }}>
                        <thead>
                            <tr>
                                <th>Объект</th>
                                <th>Дата и время</th>
                                <th>Ревизор</th>
                                <th>Ответственный</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            {assignments.map((assignment, index) => (
                                <tr key={index}>
                                    <td style={{ padding: '5px' }}>
                                        <select 
                                            value={assignment.facilityId} 
                                            onChange={(e) => handleChange(index, 'facilityId', e.target.value)}
                                            required
                                            style={{ width: '100%', margin: 0 }}
                                        >
                                            <option value="">— выберите —</option>
                                            {facilities.map(f => (
                                                <option key={f.id} value={f.id}>{f.title}</option>
                                            ))}
                                        </select>
                                    </td>
                                    <td style={{ padding: '5px' }}>
                                        <input
                                            type="datetime-local"
                                            value={assignment.passAt}
                                            onChange={(e) => handleChange(index, 'passAt', e.target.value)}
                                            required
                                            style={{ width: '100%', margin: 0 }}
                                        />
                                    </td>
                                    <td style={{ padding: '5px' }}>
                                        <select 
                                            value={assignment.passById} 
                                            onChange={(e) => handleChange(index, 'passById', e.target.value)}
                                            required
                                            style={{ width: '100%', margin: 0 }}
                                        >
                                            <option value="">— выберите —</option>
                                            {users.map(u => (
                                                <option key={u.id} value={u.id}>{u.fullName}</option>
                                            ))}
                                        </select>
                                    </td>
                                    <td style={{ padding: '5px' }}>
                                        <select 
                                            value={assignment.responsiblePersonId} 
                                            onChange={(e) => handleChange(index, 'responsiblePersonId', e.target.value)}
                                            style={{ width: '100%', margin: 0 }}
                                        >
                                            <option value="">— не назначено —</option>
                                            {users.map(u => (
                                                <option key={u.id} value={u.id}>{u.fullName}</option>
                                            ))}
                                        </select>
                                    </td>
                                    <td style={{ padding: '5px' }}>
                                        <button 
                                            type="button" 
                                            onClick={() => removeRow(index)}
                                            style={{ color: 'red', background: 'transparent', border: 'none', cursor: 'pointer' }}
                                            disabled={assignments.length === 1}
                                        >
                                            ✖
                                        </button>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
                        <button type="button" onClick={addRow} style={{ padding: '8px 16px', cursor: 'pointer', borderRadius: '8px', border: '1px dashed var(--accent)', background: 'transparent', color: 'var(--accent)' }}>
                            + Добавить строку
                        </button>
                    </div>

                    <div className={styles.buttons}>
                        <button type="button" onClick={onClose}>Отмена</button>
                        <button type="submit">Сохранить все</button>
                    </div>
                </form>
            </div>
        </div>
    );
}

export default AssignmentAddModal;