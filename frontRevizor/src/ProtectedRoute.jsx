import { Navigate } from 'react-router-dom';
import { getUserFromCookie } from './LoginPage';

function ProtectedRoute({ children, role }) {
  const user = getUserFromCookie();
  
  if (!user) return <Navigate to="/login" replace />;

  if (role && user.Role.toLowerCase() !== role.toLowerCase()) {
    return <Navigate to="/login" replace />;
  }
  return children;
}

export default ProtectedRoute