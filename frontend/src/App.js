import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate} from 'react-router-dom';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

import { RequireAuth, RequireAdmin } from './components/AuthGuards';
import NavBox from './components/NavBox';
import ProfileMenu from './components/ProfileMenu';
import AdminDropdown from './components/AdminDropdown';

import HomePage from './pages/HomePage';
import TranslationPage from './pages/TranslationPage';
import HistoryPage from './pages/HistoryPage';
import EvaluationsPage from './pages/EvaluationsPage';
import AnalyzePage from './pages/AnalyzePage';
import TranslatorsPage from './pages/TranslatorsPage';
import TranslatorDetailPage from './pages/TranslatorDetailPage';
import ProfilePage from './pages/ProfilePage';

import AdminTranslationsPage from './pages/Admin/AdminTranslationsPage';
import AdminFeedbacksPage from './pages/Admin/AdminFeedbacksPage';
import AdminAnalysesPage from './pages/Admin/AdminAnalysesPage';

import LoginRegister from './LoginRegister';
import { useAuth } from './utils/useAuth';

function App() {
  const { user, login, logout } = useAuth();
  return (
    <Router>
      <div className="min-h-screen bg-gray-100 dark:bg-gray-900 text-gray-900 dark:text-white">
        {/* Navigation */}
        <nav className="bg-transparent p-4 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between">
          <div className="flex items-center">
            <img src="/logo-transparent.png" alt="Logo" className="h-12 w-auto bg-transparent" />
          </div>
          <div className={`${user ? 'flex' : 'flex mx-auto'} items-center gap-6`}>
            {user ? (
              <>
                <NavBox to="/translate" label="Fordítás" />
                <NavBox to="/history" label="Fordítási előzmények" />
                <NavBox to="/evaluations" label="Értékeléseim" />
                <NavBox to="/analyze" label="Elemzéseim" />
                <NavBox to="/translators" label="Fordítók" />
                {user.isAdmin && <AdminDropdown />}
              </>
            ) : (
              <>
                <NavBox to="/" label="Kezdőlap" />
                <NavBox to="/login" label="Bejelentkezés" />
              </>
            )}
          </div>

          {user && (
            <div className="ml-4 flex items-center gap-2">
              <ProfileMenu user={user} onLogout={logout} />
            </div>
          )}
        </nav>

        {/* Route-ok */}
        <Routes>
          <Route path="/" element={user ? <Navigate to="/translate" /> : <HomePage />}/>
          <Route path="/translate" element={<RequireAuth user={user}><TranslationPage user={user} /></RequireAuth>}/>
          <Route path="/history" element={<RequireAuth user={user}><HistoryPage user={user} /></RequireAuth>} />
          <Route path="/evaluations" element={<RequireAuth user={user}><EvaluationsPage user={user} /></RequireAuth>} />
          <Route path="/analyze" element={<RequireAuth user={user}><AnalyzePage user={user} /></RequireAuth>}/>
          <Route path="/translators" element={<RequireAuth user={user}><TranslatorsPage user={user} /></RequireAuth>} />
          <Route path="/translators/:id" element={<RequireAuth user={user}><TranslatorDetailPage user={user} /></RequireAuth>} />
          <Route path="/admin/translations" element={<RequireAdmin user={user}><AdminTranslationsPage user={user} /></RequireAdmin>}/>
          <Route path="/admin/feedbacks" element={<RequireAdmin user={user}><AdminFeedbacksPage user={user} /></RequireAdmin>} />
          <Route path="/admin/analyses" element={<RequireAdmin user={user}><AdminAnalysesPage user={user} /></RequireAdmin>} />
          <Route path="/login" element={user ? <Navigate to="/translate" /> : <LoginRegister onLogin={login} />}/>
          <Route path="/profile" element={<RequireAuth user={user}><ProfilePage user={user} /></RequireAuth>} />
          <Route path="*" element={<Navigate to="/" />} />
        </Routes>
      </div>
      <ToastContainer position="bottom-left" autoClose={3000} hideProgressBar={false} newestOnTop closeOnClick pauseOnFocusLoss draggable pauseOnHover />
    </Router>
  );
}

export default App;