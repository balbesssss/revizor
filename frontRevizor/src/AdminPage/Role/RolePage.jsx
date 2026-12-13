import { useState, useEffect } from 'react';
import styles from './RolePage.module.css';
import { apiFetch } from '../../api';
import RoleModal from './RoleModal';

function RolePage() {
  const [roles, setRoles] = useState([]);
  const [selectedRole, setSelectedRole] = useState(null);
  const [modalOpen, setModalOpen] = useState(false);

  const authHeaders = () => ({ 'Authorization': `Bearer ${localStorage.getItem('token')}` });

  const loadRoles = () => {
    apiFetch('/roles', { headers: authHeaders() })
      .then(res => res.json())
      .then(data => setRoles(data.data));
  };

  useEffect(() => {
    loadRoles();
  }, []);

  const handleDelete = async (id) => {
    if (!confirm('Удалить роль?')) { setSelectedRole(null); return; }
    const res = await apiFetch(`http://localhost:5196/roles/${id}`, { 
      method: 'DELETE',
      headers: authHeaders()
    });
    if (res.status !== 204) {
      alert('Нельзя удалить запись');
      return;
    }
    setRoles(roles.filter(r => r.id !== id));
    setSelectedRole(null);
  };

  const handleSave = () => {
    setModalOpen(false);
    setSelectedRole(null);
    loadRoles();
  };

  return (
    <div>
      <div className={styles.header}>
        <h2>Роли</h2>
        <button onClick={() => { setSelectedRole(null); setModalOpen(true); }}>+ Добавить</button>
      </div>

      {selectedRole && (
        <div className={styles.actions}>
          <span>Выбрано: {selectedRole.name}</span>
          <button onClick={() => { setModalOpen(true); }}>Изменить</button>
          <button onClick={() => handleDelete(selectedRole.id)}>Удалить</button>
          <button onClick={() => setSelectedRole(null)}>Отмена</button>
        </div>
      )}

      <table className={styles.table}>
        <thead>
          <tr>
            <th>ID</th>
            <th>Название</th>
          </tr>
        </thead>
        <tbody>
          {roles.map(role => (
            <tr
              key={role.id}
              onClick={() => setSelectedRole(role)}
              className={selectedRole?.id === role.id ? styles.selected : ''}
            >
              <td>{role.id}</td>
              <td>{role.name}</td>
            </tr>
          ))}
        </tbody>
      </table>

      {modalOpen && (
        <RoleModal 
          role={selectedRole}
          onSave={handleSave}
          onClose={() => { setModalOpen(false); setSelectedRole(null); }}
        />
      )}
    </div>
  );
}

export default RolePage;