import { useEffect, useState } from 'react';
import { apiFetch } from '../../utils/api';

function AdminTranslationsPage({ user }) {
  const [translations, setTranslations] = useState([]);

  useEffect(() => {
    const fetchData = async () => {
      if (!user || !user.token) return;
      try {
        const data = await apiFetch('/api/translate/all', {
          headers: {
            Authorization: `Bearer ${user.token}`
          }
        });
        setTranslations(data);
      } catch (err) {
        console.error('Hiba a fordítások lekérésekor:', err);
      }
    };
    fetchData();
  }, [user]);

  return (
    <div className="max-w-5xl mx-auto p-6">
      <h2 className="text-2xl font-bold mb-4">Összes fordítás</h2>
      {translations.length === 0 ? (
        <p className="text-gray-500">Nincsenek elérhető fordítások.</p>
      ) : (
        translations.map((t, i) => (
          <div key={i} className="bg-white dark:bg-gray-800 rounded p-4 mb-4 shadow">
            <p><strong>Fordítás ID:</strong> {t.id}</p>
            <p><strong>Felhasználó:</strong> {t.userEmail} (ID: {t.userId})</p>
            <p><strong>Eredeti szöveg:</strong> {t.originalText}</p>
            <p><strong>Nyelvpár:</strong> {t.sourceLanguage} → {t.targetLanguage}</p>
            <p><strong>Dátum:</strong> {new Date(t.createdAt).toLocaleString()}</p>
            <div className="mt-2">
              {t.chatGptTranslation && <p><strong>ChatGPT:</strong> {t.chatGptTranslation}</p>}
              {t.googleTranslation && <p><strong>Google Translate:</strong> {t.googleTranslation}</p>}
              {t.deepLTranslation && <p><strong>DeepL:</strong> {t.deepLTranslation}</p>}
              {t.microsoftTranslation && <p><strong>Microsoft Translator:</strong> {t.microsoftTranslation}</p>}
            </div>
          </div>
        ))
      )}
    </div>
  );
}

export default AdminTranslationsPage;