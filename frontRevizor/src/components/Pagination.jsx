function Pagination({ page, totalPages, hasNextPage, hasPreviousPage, onPageChange }) {
  if (totalPages <= 1) return null;

  return (
    <div style={{ display: 'flex', gap: '10px', alignItems: 'center', marginTop: '20px' }}>
      <button 
        disabled={!hasPreviousPage} 
        onClick={() => onPageChange(page - 1)}
      >
        Назад
      </button>
      
      <span>Страница {page} из {totalPages}</span>
      
      <button 
        disabled={!hasNextPage} 
        onClick={() => onPageChange(page + 1)}
      >
        Вперёд
      </button>
    </div>
  );
}

export default Pagination;
