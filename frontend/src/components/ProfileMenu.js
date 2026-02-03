import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { UserCircle } from 'lucide-react';

function ProfileMenu({ user, onLogout }) {
  const [open, setOpen] = useState(false);
  const navigate = useNavigate();

  if (!user) return null;

  return (
    <div className="relative">
      <button
        onClick={() => setOpen(!open)}
        className="flex items-center gap-2 text-blue-800 hover:text-blue-600 transition"
        title="Profil"
      >
        <span className="text-sm text-gray-600 dark:text-gray-300">{user.email}</span>
        <UserCircle size={32} />
      </button>

      {open && (
        <div className="absolute right-0 mt-2 bg-white dark:bg-gray-800 border border-gray-200 dark:border-gray-700 rounded shadow z-50 w-48">
          <button
            onClick={() => {
              setOpen(false);
              navigate('/profile');
            }}
            className="w-full text-left px-4 py-2 hover:bg-gray-100 dark:hover:bg-gray-700"
          >
            Saját profil
          </button>
          <button
            onClick={() => {
              setOpen(false);
              localStorage.removeItem("user");
              onLogout();
            }}
            className="w-full text-left px-4 py-2 text-red-600 hover:bg-red-100 dark:hover:bg-red-800"
          >
            Kijelentkezés
          </button>
        </div>
      )}
    </div>
  );
}

export default ProfileMenu;