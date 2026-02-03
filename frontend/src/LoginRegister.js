import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiFetch } from './utils/api';
import { toast } from 'react-toastify';
import { FiMail, FiLock } from 'react-icons/fi';

function LoginRegister({ onLogin }) {
  const navigate = useNavigate();
  const [isRegister, setIsRegister] = useState(false);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [passwordStrength, setPasswordStrength] = useState(null);

  const evaluatePasswordStrength = (password) => {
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
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');

    if (isRegister && password !== confirmPassword) {
      setError('A jelszavak nem egyeznek.');
      return;
    }

    const endpoint = isRegister ? '/api/auth/register' : '/api/auth/login';
  
    try {
      const data = await apiFetch(endpoint, {
        method: 'POST',
        body: JSON.stringify({ email, password })
      });

      if (isRegister) {
        toast.success('Sikeres regisztráció!');
        handleModeToggle();
        return;
      }
  
      if (!data || !data.token) {
        setError('Hibás bejelentkezés.');
        return;
      }
  
      onLogin({
        token: data.token,
        email: data.user?.email || email,
        role: data.user?.role || 'User',
        isAdmin: data.user?.role === 'Admin'
      });

      localStorage.setItem(
        "user",
        JSON.stringify({
          token: data.token,
          email: data.user?.email || email,
          role: data.user?.role || 'User',
          isAdmin: data.user?.role === 'Admin'
        })
      );
  
      navigate('/translate');
    } catch (err) {
      setError(err.message || 'Hiba történt a kérés során.');
    }
  };

  const handleModeToggle = () => {
    setIsRegister(!isRegister);
    setError('');
    setEmail('');
    setPassword('');
    setConfirmPassword('');
    setPasswordStrength(null);
  };

  const inputStyle = 'w-full pl-10 pr-3 py-3 border border-gray-300 rounded-md placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-blue-400';

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <form
        onSubmit={handleSubmit}
        className="bg-white p-8 rounded-2xl shadow-xl w-full max-w-sm flex flex-col items-center"
      >
        <h2 className="text-3xl font-bold mb-6 text-center text-gray-800">
          {isRegister ? 'Regisztráció' : 'Bejelentkezés'}
        </h2>

        {error && <p className="text-red-500 text-sm mb-4 text-center">{error}</p>}

        <div className="w-full">
          <div className="relative mb-4">
            <FiMail className="absolute top-1/2 left-3 -translate-y-1/2 text-gray-400 text-lg" />
            <input
              type="email"
              placeholder="Email"
              className={inputStyle}
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div className="relative mb-4">
            <FiLock className="absolute top-1/2 left-3 -translate-y-1/2 text-gray-400 text-lg" />
            <input
              type={showPassword ? 'text' : 'password'}
              placeholder="Jelszó"
              className={inputStyle}
              value={password}
              onChange={(e) => {
                setPassword(e.target.value);
                if (isRegister) {
                  setPasswordStrength(evaluatePasswordStrength(e.target.value));
                }
              }}
              required
            />
          </div>

          {isRegister && (
            <>
              <div className="relative mb-4">
                <FiLock className="absolute top-1/2 left-3 -translate-y-1/2 text-gray-400 text-lg" />
                <input
                  type={showPassword ? 'text' : 'password'}
                  placeholder="Jelszó megerősítése"
                  className={inputStyle}
                  value={confirmPassword}
                  onChange={(e) => setConfirmPassword(e.target.value)}
                  required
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
                  <p className="text-sm mt-1 mb-2 text-gray-600 text-center">
                    Erősség: <span className="font-semibold">{passwordStrength.label}</span>
                  </p>
                </>
              )}
            </>
          )}

          <label className="text-sm text-gray-600 flex items-center mb-4">
            <input
              type="checkbox"
              checked={showPassword}
              onChange={() => setShowPassword(!showPassword)}
              className="mr-2"
            />
            Jelszó megjelenítése
          </label>

          <button
            type="submit"
            className="w-full bg-blue-600 text-white py-2 rounded-md hover:bg-blue-700 transition transform hover:scale-105 duration-200"
          >
            {isRegister ? 'Regisztrálok' : 'Bejelentkezem'}
          </button>

          <p className="text-sm mt-4 text-center text-gray-700">
            {isRegister ? 'Van már fiókod?' : 'Nincs még fiókod?'}{' '}
            <button
              type="button"
              onClick={handleModeToggle}
              className="text-blue-600 hover:underline font-medium"
            >
              {isRegister ? 'Bejelentkezés' : 'Regisztráció'}
            </button>
          </p>
        </div>
      </form>
    </div>
  );
}

export default LoginRegister;