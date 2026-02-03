import { Navigate } from 'react-router-dom';

export function RequireAuth({ user, children }) {
    return user ? children : <Navigate to="/login" />;
}
  
export function RequireAdmin({ user, children }) {
    return user?.isAdmin ? children : <Navigate to="/" />;
}
  