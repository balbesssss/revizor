import { useState } from 'react';
import styles from '../Role/RoleEdit.module.css';
import { apiFetch } from '../../api';

function FacilityModal({ facility, onSave, onClose }) {
  const isEdit = Boolean(facility);
  const [title, setTitle] = useState(facility?.title || '');
  const [location, setLocation] = useState(facility?.location || '');

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (title.trim() === '' || location.trim() === '') {
      alert('Объект не может быть пустым');
      return;
    }

    const url = isEdit 
      ? `http://localhost:5196/facility/${facility.id}` 
      : `http://localhost:5196/facility/`;
    const method = isEdit ? 'PATCH' : 'POST';

    const res = await apiFetch(url, {
      method,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ title, location })
    });

    if (res.ok) {
      onSave(isEdit ? { ...facility, title, location } : { title, location });
      onClose();
    } else {
      alert('Ошибка сохранения');
    }
  };

  return (
    <div className={styles.overlay} onClick={onClose}>
      <div className={styles.modal} onClick={(e) => e.stopPropagation()}>
        <h3>{isEdit ? 'Изменить объект' : 'Создать объект'}</h3>
        <form onSubmit={handleSubmit}>
          <label>
            Название:
            <input
              type="text"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              autoFocus
              required
            />
          </label>
          <label>
            Адрес:
            <input
              type="text"
              value={location}
              onChange={(e) => setLocation(e.target.value)}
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

export default FacilityModal;