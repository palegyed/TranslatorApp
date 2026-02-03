import React, { useEffect, useState } from 'react';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import { useNavigate } from 'react-router-dom';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import ScrollToTopButton from '../components/ScrollToTopButton';
import { apiFetch } from '../utils/api';

function HistoryPage({ user }) {
  const [history, setHistory] = useState([]);
  //Evaluation
  const [evaluations, setEvaluations] = useState([]);
  const [activeForm, setActiveForm] = useState(null);
  const [ratings, setRatings] = useState({});
  const [comments, setComments] = useState({});
  const [errors, setErrors] = useState({});
  const [activeFormKey, setActiveFormKey] = useState(null);
  //Analysis
  const [analysisModalOpen, setAnalysisModalOpen] = useState(false);
  const [analysisOptions, setAnalysisOptions] = useState({ translationId: null, translators: [] });
  const [selectedReference, setSelectedReference] = useState('');
  //Delete
  const [confirmDeleteModalOpen, setConfirmDeleteModalOpen] = useState(false);
  const [translationToDelete, setTranslationToDelete] = useState(null);
  //Filters
  const [selectedSourceLang, setSelectedSourceLang] = useState('');
  const [selectedTargetLang, setSelectedTargetLang] = useState('');
  const translatorOptions = ['ChatGpt', 'Google Translate', 'Microsoft Translator', 'DeepL'];
  const [selectedTranslators, setSelectedTranslators] = useState(translatorOptions);
  //Order
  const [sortOrder, setSortOrder] = useState('desc');
  const sortedByDateAsc = [...history].sort((a, b) => new Date(a.createdAt) - new Date(b.createdAt));

  const navigate = useNavigate();

  const translatorKeyMap = {
    "ChatGpt": "chatGptTranslation",
    "Google Translate": "googleTranslation",
    "Microsoft Translator": "microsoftTranslation",
    "DeepL": "deepLTranslation"
  };

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon
  };
  
  useEffect(() => {
    const fetchData = async () => {
      try {
        const [historyData, evaluationsData] = await Promise.all([
          apiFetch('/api/translate/history', {
            headers: { Authorization: `Bearer ${user.token}` }
          }),
          apiFetch('/api/evaluation/mine', {
            headers: { Authorization: `Bearer ${user.token}` }
          })
        ]);
  
        setHistory(historyData.reverse());
        setEvaluations(evaluationsData);
      } catch (err) {
        console.error('Hiba az adatok lekérdezésekor:', err);
      }
    };
  
    fetchData();
  }, [user]);

  const hasTranslation = (value) =>
    !!value && 
    typeof value === "string" &&
    value.trim().length > 0 && 
    value.trim().toLowerCase() !== "(nem futtatva)";

  const filteredHistory = [...history]
  .filter(item =>
    (selectedSourceLang === '' || item.sourceLanguage === selectedSourceLang) &&
    (selectedTargetLang === '' || item.targetLanguage === selectedTargetLang) &&
    selectedTranslators.some(translator =>
      translatorKeyMap[translator] && hasTranslation(item[translatorKeyMap[translator]])
    )
  )
  .sort((a, b) => sortOrder === 'asc'
    ? new Date(a.createdAt) - new Date(b.createdAt)
    : new Date(b.createdAt) - new Date(a.createdAt)
  );

  const handleRatingChange = (translatorKey, value) => {
    setRatings((prev) => ({ ...prev, [translatorKey]: value }));
  };

  const handleCommentChange = (translatorKey, value) => {
    setComments((prev) => ({ ...prev, [translatorKey]: value }));
  };

  const handleSubmit = async (translatorKey, evaluationId) => {
    const rating = ratings[translatorKey];
    const comment = comments[translatorKey] || '';

    if (!rating || rating < 1 || rating > 5) {
      setErrors((prev) => ({ ...prev, [translatorKey]: 'Adj meg egy 1 és 5 közötti értékelést!' }));
      return;
    }

    const method = evaluationId ? 'PUT' : 'POST';
    const endpoint = evaluationId
      ? `/api/evaluation/${evaluationId}`
      : `/api/evaluation/evaluate`;

    const payload = evaluationId
      ? { rating, comment }
      : {
          translatorName: translatorKey,
          translationId: activeForm?.translationId,
          rating,
          comment,
        };

    try {
      const updatedEvaluation = await apiFetch(endpoint, {
        method,
        headers: {
          Authorization: `Bearer ${user.token}`,
        },
        body: JSON.stringify(payload),
      });

      const evaluationWithTranslatorName = {
        ...updatedEvaluation,
        translatorName: translatorKey
      };

      setEvaluations((prev) => {
        const exists = prev.find(ev => ev.id === evaluationWithTranslatorName.id);
        if (exists) {
          return prev.map(ev => ev.id === evaluationWithTranslatorName.id ? evaluationWithTranslatorName : ev);
        } else {
          return [...prev, evaluationWithTranslatorName];
        }
      });

      toast.success('Értékelés elmentve!');
      setActiveForm(null);
      setActiveFormKey(null);
      setRatings({});
      setComments({});
      setErrors({});
    } catch (err) {
      console.error('Hiba értékelés mentéskor:', err);
      toast.error('Nem sikerült elmenteni az értékelést.');
    }
  };

  const renderEvaluationForm = (translatorKey, evaluationId) => (
    <div className="mt-2 space-y-2">
      <div className="flex gap-1">
        {[1, 2, 3, 4, 5].map((val) => (
          <span
            key={val}
            className={`cursor-pointer text-xl ${val <= (ratings[translatorKey] || 0) ? 'text-yellow-400' : 'text-gray-300'}`}
            onClick={() => handleRatingChange(translatorKey, val)}
          >
            ★
          </span>
        ))}
      </div>
      <textarea
        placeholder="Megjegyzés (opcionális)"
        value={comments[translatorKey] || ''}
        onChange={(e) => handleCommentChange(translatorKey, e.target.value)}
        className="w-full p-2 border rounded text-sm"
      />
      {errors[translatorKey] && <p className="text-red-500 text-sm">{errors[translatorKey]}</p>}
      <div className="flex gap-2">
        <button
          className="bg-yellow-500 hover:bg-yellow-600 text-white px-3 py-1 rounded text-sm"
          onClick={() => handleSubmit(translatorKey, evaluationId)}
        >
          Mentés
        </button>
        <button
          className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 rounded text-sm"
          onClick={() => {
            setActiveFormKey(null);
            setRatings((prev) => ({ ...prev, [translatorKey]: undefined }));
            setComments((prev) => ({ ...prev, [translatorKey]: '' }));
            setErrors((prev) => ({ ...prev, [translatorKey]: undefined }));
          }}
        >
          Mégse
        </button>
      </div>
    </div>
  );

  const openAnalysisModal = (translationId, translators) => {
    setAnalysisOptions({ translationId, translators });
    setSelectedReference('');
    setAnalysisModalOpen(true);
  };

  const handleDeleteTranslation = async (translationId) => {
    try {
      await apiFetch(`/api/translate/${translationId}`, {
        method: 'DELETE',
        headers: {
          Authorization: `Bearer ${user.token}`,
        },
      });

      setHistory((prev) => prev.filter((t) => t.id !== translationId));
      toast.success('Fordítás sikeresen törölve!');
    } catch (err) {
      console.error(err);
      toast.error('Hiba történt a törlés során.');
    } finally {
      setConfirmDeleteModalOpen(false);
      setTranslationToDelete(null);
    }
  };

  return (
    <div className="max-w-7xl mx-auto p-6">
      <h1 className="text-2xl font-bold mb-4 text-center">Fordítási előzmények</h1>
      <div className="flex gap-6">
        <div className="w-64 bg-white p-4 rounded shadow h-fit sticky top-4">
          <h2 className="text-lg font-semibold mb-4">Rendezés</h2>
          <label className="block text-sm font-medium text-gray-700 dark:text-gray-200 mb-1">
            Dátum szerint
          </label>
          <select
            className="w-full p-2 rounded border text-sm mb-6"
            value={sortOrder}
            onChange={(e) => setSortOrder(e.target.value)}
          >
            <option value="asc">Legrégebbi elöl</option>
            <option value="desc">Legújabb elöl</option>
          </select>

          <h2 className="text-lg font-semibold mb-4">Szűrés</h2>
          <label className="block text-sm font-medium text-gray-700 dark:text-gray-200 mb-1">
            Forrásnyelv
          </label>
          <select
            className="w-full p-2 rounded border text-sm mb-4"
            value={selectedSourceLang}
            onChange={(e) => setSelectedSourceLang(e.target.value)}
          >
            <option value="">Összes</option>
            {[...new Set(history.map(h => h.sourceLanguage))].map((lang, idx) => (
              <option key={idx} value={lang}>{lang}</option>
            ))}
          </select>

          <label className="block text-sm font-medium text-gray-700 dark:text-gray-200 mb-1">
            Célnyelv
          </label>
          <select
            className="w-full p-2 rounded border text-sm"
            value={selectedTargetLang}
            onChange={(e) => setSelectedTargetLang(e.target.value)}
          >
            <option value="">Összes</option>
            {[...new Set(history.map(h => h.targetLanguage))].map((lang, idx) => (
              <option key={idx} value={lang}>{lang}</option>
            ))}
          </select>

          <label className="block text-sm font-medium text-gray-700 dark:text-gray-200 mb-2 mt-4">
            Fordítók
          </label>
          <div className="space-y-1">
            <label className="flex items-center gap-2">
              <input
                type="checkbox"
                checked={selectedTranslators.length === translatorOptions.length}
                onChange={() => {
                  if (selectedTranslators.length === translatorOptions.length) {
                    setSelectedTranslators([]);
                  } else {
                    setSelectedTranslators(translatorOptions);
                  }
                }}
              />
              <span>Összes</span>
            </label>

            {translatorOptions.map(name => (
              <label key={name} className="flex items-center gap-2">
                <input
                  type="checkbox"
                  value={name}
                  checked={selectedTranslators.includes(name)}
                  onChange={() => {
                    if (selectedTranslators.includes(name)) {
                      setSelectedTranslators(prev => prev.filter(t => t !== name));
                    } else {
                      setSelectedTranslators(prev => [...prev, name]);
                    }
                  }}
                />
                <span>{name}</span>
              </label>
            ))}
          </div>
        </div>

        <div className="flex-1 space-y-6">
          {filteredHistory.length === 0 ? (
            <p className="text-center text-gray-600">Nincs találat a szűrő feltételek szerint.</p>
          ) : (
            filteredHistory.map((item) => {
              const globalIndex = sortedByDateAsc.findIndex(h => h.id === item.id);
              return (
                <div key={item.id} className="bg-white hover:shadow-lg transition-shadow duration-300 p-4 rounded-xl border border-gray-100 hover:border-gray-300 mb-4">
                  <p className="text-sm text-gray-500 dark:text-gray-400 mb-2">#{globalIndex + 1}</p>
                  <p className="mb-2"><strong className="text-blue-600">Eredeti szöveg:</strong> {item.originalText}</p>

                  {[
                    { translatorKey: 'ChatGpt', key: 'chatGptTranslation', label: 'ChatGPT', color: 'green-600'},
                    { translatorKey: 'Google Translate', key: 'googleTranslation', label: 'Google Translate', color: 'purple-600'},
                    { translatorKey: 'Microsoft Translator', key: 'microsoftTranslation', label: 'Microsoft Translator', color: 'red-600'},
                    { translatorKey: 'DeepL', key: 'deepLTranslation', label: 'DeepL', color: 'pink-600'},
                  ]
                  .filter(({ translatorKey }) => selectedTranslators.length === 0 || selectedTranslators.includes(translatorKey))
                  .map(({ translatorKey, key, label, color }) => {
                    const formKey = `${item.id}-${translatorKey}`;
                    const normalize = str => str?.toLowerCase().replace(/\s+/g, '');
                    const evaluation = evaluations.find(
                      ev =>
                        ev.translationId === item.id &&
                        normalize(ev.translatorName) === normalize(translatorKey)
                    );

                    return hasTranslation(item[key]) && (
                      <div key={key} className="mb-2">
                        <p>
                          {translatorIcons[translatorKey] && (
                            <img
                              src={translatorIcons[translatorKey]}
                              alt={translatorKey}
                              className="inline-block w-5 h-5 mr-1 object-contain align-text-bottom"
                            />
                          )}
                          <strong className={`text-${color} mr-1`}>{label} fordítása:</strong>
                          {item[key]}
                        </p>
                        {evaluation && (
                          <p className="text-sm text-gray-500 ml-2">⭐ {evaluation.rating} | {evaluation.comment}</p>
                        )}
                        {activeFormKey === formKey
                          ? renderEvaluationForm(translatorKey, evaluation?.id)
                          : (
                              <button
                                onClick={() => {
                                  setActiveForm({ translationId: item.id });
                                  setActiveFormKey(formKey);
                                  if (evaluation) {
                                    setRatings((prev) => ({ ...prev, [translatorKey]: evaluation.rating }));
                                    setComments((prev) => ({ ...prev, [translatorKey]: evaluation.comment || '' }));
                                  } else {
                                    setRatings((prev) => ({ ...prev, [translatorKey]: 0 }));
                                    setComments((prev) => ({ ...prev, [translatorKey]: '' }));
                                  }
                                }}
                                className="text-sm text-blue-500 hover:underline mt-1 mb-2"
                              >
                                {evaluation ? 'Értékelés szerkesztése' : 'Értékelés hozzáadása'}
                              </button>
                            )
                        }
                      </div>
                    );
                  })}

                  {(() => {
                    const availableTranslators = [
                      { name: 'ChatGpt', key: 'chatGptTranslation' },
                      { name: 'Google Translate', key: 'googleTranslation' },
                      { name: 'Microsoft Translator', key: 'microsoftTranslation' },
                      { name: 'DeepL', key: 'deepLTranslation' },
                    ].filter(({ key }) => hasTranslation(item[key]));

                    return (
                      <div className="mt-4 flex justify-end gap-2">
                      {availableTranslators.length >= 2 && (
                        <button
                          onClick={() => openAnalysisModal(item.id, availableTranslators.map(t => t.name))}
                          className="bg-blue-600 hover:bg-blue-700 text-white px-3 py-1 text-sm rounded"
                        >
                          Elemzés indítása
                        </button>
                      )}
                      
                      <button
                        onClick={() => {
                          setTranslationToDelete(item.id);
                          setConfirmDeleteModalOpen(true);
                        }}
                        className="bg-red-500 hover:bg-red-600 text-white px-3 py-1 text-sm rounded"
                      >
                        Törlés
                      </button>
                    </div>
                    );
                  })()}
                </div>
              );
            })
          )}
        </div>
      </div>

      {analysisModalOpen && (
        <div className="fixed inset-0 flex items-center justify-center bg-black bg-opacity-50 z-50">
          <div className="bg-white p-4 rounded shadow max-w-sm w-full">
            <h2 className="text-lg font-semibold mb-2">Referencia kiválasztása</h2>
            <p className="text-sm text-gray-600 mb-2">Válassz egy referencia fordítót az elemzéshez:</p>
            <select
              value={selectedReference}
              onChange={(e) => setSelectedReference(e.target.value)}
              className="w-full mb-4 border p-2 rounded text-sm"
            >
              <option value="">-- Válassz --</option>
              {analysisOptions.translators.map((name) => (
                <option key={name} value={name}>{name}</option>
              ))}
            </select>
            <div className="flex justify-end gap-2">
              <button
                onClick={() => setAnalysisModalOpen(false)}
                className="px-3 py-1 text-sm bg-gray-300 hover:bg-gray-400 rounded"
              >
                Mégse
              </button>
              <button
                onClick={async () => {
                  if (!selectedReference) {
                    toast.error("Kérlek válassz referencia fordítót.");
                    return;
                  }

                  try {
                    await apiFetch('/api/analyze', {
                      method: 'POST',
                      headers: {
                        Authorization: `Bearer ${user.token}`,
                      },
                      body: JSON.stringify({
                        TranslationIds: [analysisOptions.translationId],
                        ReferenceTranslatorName: selectedReference
                      }),
                    });

                    toast.success("Elemzés elindítva!");
                    setAnalysisModalOpen(false);
                    navigate('/analyze');
                  } catch (error) {
                    console.error(error);
                    toast.error("Nem sikerült az elemzés indítása.");
                  }
                }}
                className="px-3 py-1 text-sm bg-blue-600 hover:bg-blue-700 text-white rounded"
              >
                Indítás
              </button>
            </div>
          </div>
        </div>
      )}

      {confirmDeleteModalOpen && (
        <div className="fixed inset-0 bg-black bg-opacity-30 flex items-center justify-center z-50">
          <div className="bg-white rounded shadow p-6 w-full max-w-sm">
            <h2 className="text-lg font-semibold mb-4">Biztosan törlöd?</h2>
            <p className="mb-4">Ez a fordítás véglegesen törlésre kerül.</p>
            <div className="flex justify-end gap-2">
              <button
                onClick={() => setConfirmDeleteModalOpen(false)}
                className="bg-gray-300 hover:bg-gray-400 text-black px-4 py-1 rounded"
              >
                Mégse
              </button>
              <button
                onClick={() => handleDeleteTranslation(translationToDelete)}
                className="bg-red-500 hover:bg-red-600 text-white px-4 py-1 rounded"
              >
                Törlés
              </button>
            </div>
          </div>
        </div>
      )}
      <ToastContainer position="bottom-left" autoClose={3000} hideProgressBar={false} newestOnTop={true} closeOnClick pauseOnFocusLoss draggable pauseOnHover />
      <ScrollToTopButton />
    </div>
  );
}

export default HistoryPage;