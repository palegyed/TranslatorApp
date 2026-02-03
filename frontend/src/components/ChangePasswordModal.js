import { useState } from 'react';
import { toast } from 'react-toastify';
import { apiFetch } from '../utils/api';

function ChangePasswordModal({ isOpen, onClose, user }) {
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState(null);
  const [passwordStrength, setPasswordStrength] = useState(null);

  const resetForm = () => {
    setCurrentPassword('');
    setNewPassword('');
    setConfirmPassword('');
    setError(null);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError(null);

    if (newPassword !== confirmPassword) {
      setError('Az új jelszavak nem egyeznek.');
      return;
    }

    try {
      await apiFetch('/api/auth/change-password', {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${user.token}`,
        },
        body: JSON.stringify({
          currentPassword,
          newPassword,
        }),
      });

      toast.success('Jelszó sikeresen megváltoztatva!');
      resetForm();
      onClose();
    } catch (err) {
      setError(err.message);
    }
  };

  const handleClose = () => {
    resetForm();
    onClose();
  };

  if (!isOpen) return null;

  function evaluatePasswordStrength(password) {
    if (!password) return null;
    let score = 0;
    if (password.length >= 8) score++;
    if (/[A-Z]/.test(password)) score++;
    if (/[0-9]/.test(password)) score++;
    if (/[^A-Za-z0-9]/.test(password)) score++;
  
    switch (score) {
      case 0:
      case 1:
        return { label: 'Gyenge', color: 'bg-red-500' };
      case 2:
      case 3:
        return { label: 'Közepes', color: 'bg-yellow-500' };
      case 4:
        return { label: 'Erős', color: 'bg-green-500' };
      default:
        return { label: '', color: '' };
    }
  }

  return (
    <div className="fixed inset-0 bg-black bg-opacity-30 flex items-center justify-center z-50">
      <div className="bg-white rounded-xl p-6 w-full max-w-md shadow-lg relative">
        <button onClick={handleClose} className="absolute top-2 right-2 text-gray-600 hover:text-black text-xl">&times;</button>
        <h2 className="text-xl font-bold mb-4">Jelszó megváltoztatása</h2>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block font-semibold mb-1">Jelenlegi jelszó</label>
            <input
              type="password"
              className="w-full border px-3 py-2 rounded"
              value={currentPassword}
              onChange={(e) => setCurrentPassword(e.target.value)}
              required
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Új jelszó</label>
            <input
              type="password"
              className="w-full border px-3 py-2 rounded"
              value={newPassword}
              onChange={(e) => {
                const val = e.target.value;
                setNewPassword(val);
                setPasswordStrength(evaluatePasswordStrength(val));
              }}              
              required
              minLength={5}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1">Új jelszó megerősítése</label>
            <input
              type="password"
              className="w-full border px-3 py-2 rounded"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              required
              minLength={5}
            />
          </div>
          {passwordStrength && (
            <>
              <div className="mt-1 h-2 w-full bg-gray-200 rounded">
                <div
                  className={`h-full transition-all rounded ${passwordStrength.color}`}
                  style={{
                    width:
                      passwordStrength.label === 'Gyenge'
                        ? '33%'
                        : passwordStrength.label === 'Közepes'
                        ? '66%'
                        : '100%',
                  }}
                ></div>
              </div>
              <p className="text-sm mt-1 text-gray-600">
                Erősség: <span className="font-semibold">{passwordStrength.label}</span>
              </p>
            </>
          )}
          <button className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700 transition">
            Mentés
          </button>
        </form>
        {error && <p className="text-red-600 mt-3">{error}</p>}
      </div>
    </div>
  );
}

export default ChangePasswordModal;