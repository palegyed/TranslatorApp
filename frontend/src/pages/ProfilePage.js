import { useEffect, useState } from 'react';
import { UserCircle } from 'lucide-react';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import ChangePasswordModal from '../components/ChangePasswordModal';
import { apiFetch } from '../utils/api';

function ProfilePage({ user }) {
  const [stats, setStats] = useState(null);
  const [translationStats, setTranslationStats] = useState(null);
  const [analysisStats, setAnalysisStats] = useState(null);
  const [activeTab, setActiveTab] = useState('translations');
  const [tabTransition, setTabTransition] = useState(false);
  const [showModal, setShowModal] = useState(false);

  const languages = [
    { code: 'en', label: 'Angol' },
    { code: 'hu', label: 'Magyar' },
    { code: 'de', label: 'Német' },
    { code: 'fr', label: 'Francia' },
    { code: 'es', label: 'Spanyol' }
  ];

  function getLanguageLabel(code) {
    const language = languages.find(l => l.code === code);
    return language ? language.label : code;
  }

  useEffect(() => {
    const fetchData = async () => {
      try {
        const headers = { Authorization: `Bearer ${user.token}` };

        const [feedbackData, translationData, analysisData] = await Promise.all([
          apiFetch('/api/users/me/feedbacks/statistics', { headers }),
          apiFetch('/api/users/me/translations/statistics', { headers }),
          apiFetch('/api/users/me/analyses/statistics', { headers }),
        ]);

        setStats(feedbackData);
        setTranslationStats(translationData);
        setAnalysisStats(analysisData);
      } catch (err) {
        console.error(err);
      }
    };

    fetchData();
  }, [user]);

  const renderTranslationStats = () => (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Összes fordítás</h3>
        <p className="text-2xl">{translationStats?.totalTranslations}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Átlag karakterhossz</h3>
        <p className="text-2xl">{translationStats?.averageCharacters}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">ChatGPT használatok</h3>
        <p className="text-2xl">{translationStats?.chatGptUses}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Google Translate használatok</h3>
        <p className="text-2xl">{translationStats?.googleUses}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">DeepL használatok</h3>
        <p className="text-2xl">{translationStats?.deepLUses}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Microsoft Translator használatok</h3>
        <p className="text-2xl">{translationStats?.microsoftUses}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Leggyakoribb forrásnyelv</h3>
        <p className="text-2xl">{getLanguageLabel(translationStats?.mostCommonSourceLanguage)}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Leggyakoribb célnyelv</h3>
        <p className="text-2xl">{getLanguageLabel(translationStats?.mostCommonTargetLanguage)}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Utolsó fordítás</h3>
        <p className="text-2xl">
          {translationStats?.lastTranslationAt ? new Date(translationStats.lastTranslationAt).toLocaleDateString('hu-HU') : 'Nincs adat'}
        </p>
      </div>
    </div>
  );

  const renderFeedbackStats = () => (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Összes értékelés</h3>
        <p className="text-2xl">{stats?.totalFeedbacks}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Értékelt fordítók</h3>
        <p className="text-2xl">{stats?.ratedTranslators}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Átlagos értékelés</h3>
        <p className="text-2xl">{stats?.averageRating.toFixed(2)}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Utolsó értékelés</h3>
        <p className="text-2xl">
          {stats?.lastFeedbackAt ? new Date(stats.lastFeedbackAt).toLocaleDateString('hu-HU') : 'Nincs adat'}
        </p>
      </div>
    </div>
  );

  const renderAnalysisStats = () => (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Összes elemzés</h3>
        <p className="text-2xl">{analysisStats?.totalAnalyses}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Átlag karakterhossz</h3>
        <p className="text-2xl">{analysisStats?.averageCharacters}</p>
      </div>
      <div className="p-4 bg-white rounded-xl shadow">
        <h3 className="text-lg font-semibold">Utolsó elemzés</h3>
        <p className="text-2xl">
          {analysisStats?.lastAnalysisAt ? new Date(analysisStats.lastAnalysisAt).toLocaleDateString('hu-HU') : 'Nincs adat'}
        </p>
      </div>
      {analysisStats?.referenceUsage?.length > 0 && (
        <div className="p-4 bg-white rounded-xl shadow col-span-2">
          <h3 className="text-lg font-semibold mb-2">Referencia fordítók használata</h3>
          <ul className="list-decimal list-inside">
            {analysisStats.referenceUsage.map((ref, idx) => (
              <li key={idx}>{ref.translatorName} - {ref.usageCount}x</li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );

  const handleTabChange = (tab) => {
    setTabTransition(true);
    setTimeout(() => {
      setActiveTab(tab);
      setTabTransition(false);
    }, 200);
  };  

  return (
    <div className="p-10">
      <div className="flex items-center space-x-4 p-6 bg-white rounded-xl shadow mb-8">
        <UserCircle size={64} />
        <div>
            <h1 className="text-2xl font-bold mb-2">Saját profil</h1>
            <p><strong>Email:</strong> {user.email}</p>
            <p><strong>Szerepkör:</strong> {user.role === 'Admin' ? 'Adminisztrátor' : 'Felhasználó'}</p>
            <button
              onClick={() => setShowModal(true)}
              className="mt-4 bg-blue-500 text-white px-4 py-2 rounded hover:bg-blue-600"
            >
              Jelszó megváltoztatása
            </button>

            <ChangePasswordModal
              isOpen={showModal}
              onClose={() => setShowModal(false)}
              user={user}
            />
        </div>
      </div>
      <div className="flex space-x-4 mt-8 mb-6">
        <button
          className={`px-4 py-2 rounded ${activeTab === 'translations' ? 'bg-blue-500 text-white' : 'bg-gray-200'}`}
          onClick={() => handleTabChange('translations')}
        >
          Fordítások
        </button>
        <button
          className={`px-4 py-2 rounded ${activeTab === 'feedbacks' ? 'bg-blue-500 text-white' : 'bg-gray-200'}`}
          onClick={() => handleTabChange('feedbacks')}
        >
          Értékelések
        </button>
        <button
          className={`px-4 py-2 rounded ${activeTab === 'analyses' ? 'bg-blue-500 text-white' : 'bg-gray-200'}`}
          onClick={() => handleTabChange('analyses')}
        >
          Elemzések
        </button>
      </div>

      <div className={`transition-opacity duration-500 ${tabTransition ? 'opacity-0' : 'opacity-100'}`}>
        {activeTab === 'translations' && translationStats && renderTranslationStats()}
        {activeTab === 'feedbacks' && stats && renderFeedbackStats()}
        {activeTab === 'analyses' && analysisStats && renderAnalysisStats()}
      </div>
      <ToastContainer position="bottom-left" autoClose={3000} hideProgressBar={false} newestOnTop={true} closeOnClick pauseOnFocusLoss draggable pauseOnHover />
    </div>
  );
}

export default ProfilePage;