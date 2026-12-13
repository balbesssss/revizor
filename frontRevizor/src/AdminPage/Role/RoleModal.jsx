import { useState } from 'react';
import styles from './RoleEdit.module.css';
import { apiFetch } from '../../api';

function RoleModal({ role, onSave, onClose }) {
  const isEdit = Boolean(role);
  const [name, setName] = useState(role?.name || '');

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (name.trim() === '') {
      alert('Роль не может быть пустой');
      return;
    }

    const url = isEdit 
      ? `http://localhost:5196/roles/${role.id}` 
      : 'http://localhost:5196/roles';
    const method = isEdit ? 'PATCH' : 'POST';

    const res = await apiFetch(url, {
      method,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name })
    });

    if (res.ok) {
      onSave();
      onClose();
    } else {
      alert('Ошибка сохранения');
    }
  };

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <h3>{isEdit ? 'Изменить роль' : 'Создать роль'}</h3>
        <form onSubmit={handleSubmit}>
          <label>
            Название:
            <input
              type="text"
              value={name}
              onChange={(e) => setName(e.target.value)}
              autoFocus
              required
            />
          </label>
          <div className={styles.buttons}>
            <button type="button" onClick={onClose}>Отмена</button>
            <button type="submit">Сохранить</button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default RoleModal;