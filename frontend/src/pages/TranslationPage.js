import { useState, useEffect, useCallback } from 'react';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import { apiFetch } from '../utils/api';

function TranslationPage({ user })
{
  const [text, setText] = useState('');
  const [sourceLang, setSourceLang] = useState('hu');
  const [targetLang, setTargetLang] = useState('en');
  const [useChatGpt, setUseChatGpt] = useState(true);
  const [useGoogle, setUseGoogle] = useState(true);
  const [useMicrosoft, setUseMicrosoft] = useState(true);
  const [useDeepL, setUseDeepL] = useState(true);
  const [result, setResult] = useState(undefined);
  const [loading, setLoading] = useState(false);
  const [activeRatingForm, setActiveRatingForm] = useState(undefined);
  const [rating, setRating] = useState(0);
  const [comment, setComment] = useState('');
  const [successTranslator, setSuccessTranslator] = useState(undefined);
  const [ratingError, setRatingError] = useState(false);
  const [selectedReference, setSelectedReference] = useState(undefined);
  const [analysisResult, setAnalysisResult] = useState(undefined);
  const [existingEvaluations, setExistingEvaluations] = useState([]);
  const [showSuccessMessage, setShowSuccessMessage] = useState(false);

  const MIN_CHARACTERS = 4;
  const MAX_CHARACTERS = 1000;

  const languages = [
    { code: 'en', label: 'Angol' },
    { code: 'hu', label: 'Magyar' },
    { code: 'de', label: 'Német' },
    { code: 'fr', label: 'Francia' },
    { code: 'es', label: 'Spanyol' }
  ];

  const translatorColors = {
    'ChatGpt': 'text-green-600',
    'Google Translate': 'text-purple-600',
    'Microsoft Translator': 'text-red-600',
    'DeepL': 'text-pink-600',
  };

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon,
  };

  const fetchEvaluationsForCurrentTranslation = useCallback(async () => {
    if (!result?.id) return;
    try {
      const data = await apiFetch('/api/evaluation/mine', {
        headers: {
          Authorization: `Bearer ${user.token}`,
        },
      });
      setExistingEvaluations(data.filter(ev => ev.translationId === result.id));
    } catch (err) {
      console.error("Nem sikerült lekérni az értékeléseket:", err);
    }
  }, [result?.id, user.token]);

  useEffect(() => {
    if (result?.id) {
      fetchEvaluationsForCurrentTranslation();
    }
  }, [result?.id, fetchEvaluationsForCurrentTranslation]);

  useEffect(() => {
    if (!result) {
      setSelectedReference("-- Kérem válasszon --");
    }
  }, [result]);

  const getEvaluationByTranslator = (translatorName) => {
    return existingEvaluations.find(ev => ev.translatorName === translatorName);
  };

  const handleSubmitEvaluation = async (translatorName) => {
    if (!rating || rating < 1 || rating > 5) 
    {
      setRatingError(true);
      return;
    }
  
    const existing = getEvaluationByTranslator(translatorName);

    try
    {
      await apiFetch(existing ? `/api/evaluation/${existing.id}` : '/api/evaluation/evaluate',
      {
        method: existing ? 'PUT' : 'POST',
        headers: {
          Authorization: `Bearer ${user.token}`,
        },
        body: JSON.stringify({
          translationId: result.id,
          translatorName,
          rating,
          comment,
        }),
      });

      setSuccessTranslator(translatorName);
      setShowSuccessMessage(true);
      setActiveRatingForm(null);
      setRating(0);
      setComment('');
      setRatingError(false);
      fetchEvaluationsForCurrentTranslation();

      setTimeout(() => { setShowSuccessMessage(false); }, 3000);
    }
    catch (err)
    {
      console.error('Hálózati vagy API hiba:', err);
    }
  };

  const handleOpenEvaluationForm = (translatorName) => {
    const existing = getEvaluationByTranslator(translatorName);
    setActiveRatingForm(translatorName);
    setRating(existing?.rating || 0);
    setComment(existing?.comment || '');
    setRatingError(false);
  };

  const hasTranslation = (value) =>
    typeof value === "string" && value.trim().toLowerCase() !== "(nem futtatva)";

  const countActiveTranslations = () => {
    let count = 0;
    if (hasTranslation(result?.chatGptTranslation)) count++;
    if (hasTranslation(result?.googleTranslation)) count++;
    if (hasTranslation(result?.microsoftTranslation)) count++;
    if (hasTranslation(result?.deepLTranslation)) count++;
    return count;
  };

  const handleTranslate = async () => {
    setLoading(true);
    setAnalysisResult(null);
    setSelectedReference("-- Kérem válasszon --");
    try
    {
      const data = await apiFetch('/api/translate/translate',
      {
        method: 'POST',
        headers:
        {
          Authorization: `Bearer ${user.token}`
        },
        body: JSON.stringify({
          text,
          sourceLanguage: sourceLang,
          targetLanguage: targetLang,
          useChatGpt,
          useGoogle,
          useMicrosoft,
          useDeepL
        })
      });

      setResult(data);
    }
    catch (err)
    {
      console.error('Fordítási hiba:', err);
      setResult(null);
    }
    finally
    {
      setLoading(false);
    }
  };

  const renderStarSelector = (selected, onSelect) => (
    <div className="flex gap-1 mb-2">
      {[1, 2, 3, 4, 5].map((num) => (
        <span
          key={num}
          className={`cursor-pointer text-2xl ${
            num <= selected ? 'text-yellow-400' : 'text-gray-300'
          }`}
          onClick={() => onSelect(num)}
        >
          ★
        </span>
      ))}
    </div>
  );

  const handleAnalyze = async () => {
    if (!selectedReference)
    {
      alert('Kérlek válassz referenciát a fordításhoz!');
      return;
    }

    if (!result || !result.id)
    {
      alert('Nincs elérhető fordítás az elemzéshez!');
      return;
    }

    try
    {
      const analysisData = await apiFetch('/api/analyze',
      {
        method: 'POST',
        headers:
        {
          Authorization: `Bearer ${user.token}`,
        },
        body: JSON.stringify({
          TranslationIds: [result.id],
          ReferenceTranslatorName: selectedReference,
        }),
      });
  
      if (Array.isArray(analysisData))
      {
        if (analysisData.length > 0)
        {
          setAnalysisResult(analysisData);
          console.log('Elemzés sikeres:', analysisData);
        }
        else
        {
          console.log('Üres eredmény: Nem található elemzés.');
        }
      }
      else
      {
        console.error('Hibás adat: A válasz nem tömb.', analysisData);
      }
    }
    catch (err)
    {
      console.error('Hálózati hiba:', err);
    }
  };

  function getColor(label, value) {
    if (label === 'Length Ratio' || label === 'Word Ratio') {
      if (value >= 0.9 && value <= 1.1) return 'bg-green-500';
      if (value <= 1.3) return 'bg-yellow-400';
      return 'bg-red-500';
    } else {
      if (value >= 0.7) return 'bg-green-500';
      if (value >= 0.4) return 'bg-yellow-400';
      return 'bg-red-500';
    }
  }

  return (
    <div className="min-h-screen bg-gray-100 dark:bg-gray-900 py-8 px-4 text-gray-900 dark:text-white max-w-screen-xl mx-auto">
      <div className="w-full bg-white dark:bg-gray-800 rounded-lg shadow-lg p-6">
        <h1 className="text-3xl font-bold text-center mb-2 text-gray-900 dark:text-white">
          CompareMyTranslation
        </h1>
        <p className="text-center text-gray-600 dark:text-gray-400 text-sm mb-6">
          Compare translations across multiple engines with ease
        </p>
        <div className="flex flex-col lg:flex-row gap-6 mb-6">
          {/* Szöveg doboz */}
          <div className="w-full lg:w-2/3">
            <textarea
              rows="5"
              placeholder="Írd ide a fordítandó szöveget..."
              value={text}
              onChange={(e) => setText(e.target.value)}
              maxLength={MAX_CHARACTERS}
              className="w-full border border-gray-300 dark:border-gray-600 rounded p-3 resize-none bg-white dark:bg-gray-800 text-gray-900 dark:text-white"
              spellCheck={false}
            />
            <div className="flex justify-between items-center mt-2 text-sm">
              {text.trim().length > 0 && text.trim().length < MIN_CHARACTERS ? (
                <p className="text-red-500">Legalább {MIN_CHARACTERS} karakter szükséges a fordításhoz.</p>
              ) : (
                <div />
              )}
              <p className={`${text.length >= MAX_CHARACTERS ? 'text-red-500 font-semibold' : 'text-gray-500'}`}>
                {text.length} / {MAX_CHARACTERS} karakter
              </p>
            </div>
          </div>

          {/* Nyelvválasztó + fordítók */}
          <div className="w-full lg:w-1/3 flex flex-col justify-between">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4 mb-4">
              <div>
                <label className="text-sm font-medium text-gray-800 dark:text-white">Forrásnyelv</label>
                <select
                  value={sourceLang}
                  onChange={(e) => setSourceLang(e.target.value)}
                  className="w-full border border-gray-300 rounded p-2 bg-white dark:bg-gray-800 dark:text-white dark:border-gray-600"
                >
                  {languages.map((lang) => (
                    <option key={lang.code} value={lang.code}>{lang.label}</option>
                  ))}
                </select>
              </div>
              <div>
                <label className="text-sm font-medium text-gray-800 dark:text-white">Cél nyelv</label>
                <select
                  value={targetLang}
                  onChange={(e) => setTargetLang(e.target.value)}
                  className="w-full border border-gray-300 rounded p-2 bg-white dark:bg-gray-800 dark:text-white dark:border-gray-600"
                >
                  {languages.map((lang) => (
                    <option key={lang.code} value={lang.code}>{lang.label}</option>
                  ))}
                </select>
              </div>
            </div>
            <label className="text-sm font-medium text-gray-800 dark:text-white">
              Fordítók:
            </label>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-2 text-sm">
              {[
                { enabled: useChatGpt, toggle: setUseChatGpt, icon: ChatGptIcon, name: "ChatGPT" },
                { enabled: useGoogle, toggle: setUseGoogle, icon: GoogleTranslateIcon, name: "Google Translate" },
                { enabled: useMicrosoft, toggle: setUseMicrosoft, icon: MicrosoftTranslatorIcon, name: "Microsoft Translator" },
                { enabled: useDeepL, toggle: setUseDeepL, icon: DeepLIcon, name: "DeepL" },
              ].map(({ enabled, toggle, icon, name }) => (
                <label
                  key={name}
                  className={`grid grid-cols-[auto_1fr] items-center gap-3 p-2 rounded-lg cursor-pointer hover:bg-blue-50 transition duration-200 ${
                    enabled ? 'font-bold' : ''
                  }`}
                >
                  <input
                    type="checkbox"
                    checked={enabled}
                    onChange={() => toggle(!enabled)}
                    className="toggle"
                  />
                  <div className="flex items-center gap-2">
                    <img src={icon} alt={`${name} ikon`} className="w-5 h-5" />
                    <span className="text-gray-800 dark:text-white leading-tight">{name}</span>
                  </div>
                </label>
              ))}
            </div>
          </div>
        </div>

        <div className="flex gap-4 mt-4">
          <button
            onClick={handleTranslate}
            disabled={
              loading ||
              text.trim().length < MIN_CHARACTERS ||
              text.length > MAX_CHARACTERS ||
              (!useChatGpt && !useGoogle && !useMicrosoft && !useDeepL)
            }
            className={`flex-1 font-semibold py-2 rounded ${
              loading ||
              text.trim().length < MIN_CHARACTERS ||
              text.length > MAX_CHARACTERS ||
              (!useChatGpt && !useGoogle && !useMicrosoft && !useDeepL)
                ? 'bg-gray-400 cursor-not-allowed text-white'
                : 'bg-blue-600 hover:bg-blue-700 text-white'
            }`}
          >
            {loading ? 'Fordítás folyamatban...' : 'Fordítás'}
          </button>
          <button
            onClick={() => {
              setText('');
              setResult(null);
              setAnalysisResult(null);
              setSelectedReference("-- Kérem válasszon --");
            }}
            className="flex-1 bg-gray-300 hover:bg-gray-400 text-gray-800 font-semibold py-2 rounded"
          >
            Törlés
          </button>
        </div>

        {result && (
          <div className="mt-10 space-y-6">
            <div className="bg-white dark:bg-gray-700 rounded-lg shadow p-4 border">
              <h3 className="text-lg font-semibold text-blue-600 mb-2">Eredeti szöveg</h3>
              <p className="text-gray-800 dark:text-gray-100 whitespace-pre-wrap">{result.originalText}</p>
            </div>

            {hasTranslation(result.chatGptTranslation) && (
              <div className="bg-white dark:bg-gray-700 rounded-lg shadow p-4 border">
                <h3 className="text-lg font-semibold text-green-600 mb-2 flex items-center gap-2">
                  <img src={ChatGptIcon} alt="ChatGPT ikon" className="w-5 h-5 align-middle" />
                  ChatGPT fordítás
                </h3>
                <p className="text-gray-800 dark:text-gray-100 whitespace-pre-wrap">{result.chatGptTranslation}</p>

                {successTranslator === 'ChatGpt' && showSuccessMessage && (
                  <p className="text-sm text-green-600 mt-2">✅ Sikeres értékelés</p>
                )}

                {getEvaluationByTranslator('ChatGpt') ? (
                  <button
                    className="mt-4 bg-green-500 hover:bg-green-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('ChatGpt');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('ChatGpt');
                    }}
                  >
                    ✅ Értékelve – szerkesztés
                  </button>
                ) : (
                  <button
                    className="mt-4 bg-yellow-500 hover:bg-yellow-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('ChatGpt');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('ChatGpt');
                    }}
                  >
                    ⭐ Értékelés
                  </button>
                )}

                {activeRatingForm === 'ChatGpt' && (
                  <div className="mt-4">
                    {ratingError && (
                      <div className="mb-3 px-4 py-2 bg-red-100 border border-red-300 text-red-700 rounded">
                        ⚠️ Kérlek, válassz egy értékelést 1 és 5 csillag között!
                      </div>
                    )}
                    {renderStarSelector(rating, setRating)}
                    <textarea
                      value={comment}
                      onChange={(e) => setComment(e.target.value)}
                      placeholder="Megjegyzés (opcionális)"
                      className="w-full border border-gray-300 rounded p-2 text-sm mb-2 bg-white dark:bg-gray-800 dark:text-white"
                    />
                    <div className="flex gap-2">
                      <button
                        onClick={() => handleSubmitEvaluation('ChatGpt')}
                        className="bg-yellow-500 hover:bg-yellow-600 text-white px-3 py-1 rounded text-sm"
                      >
                        Küldés
                      </button>
                      <button
                        onClick={() => {
                          setActiveRatingForm(null);
                          setRating(0);
                          setComment('');
                          setRatingError(false);
                        }}
                        className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 rounded text-sm"
                      >
                        Mégse
                      </button>
                    </div>
                  </div>
                )}
              </div>
            )}

            {hasTranslation(result.googleTranslation) && (
              <div className="bg-white dark:bg-gray-700 rounded-lg shadow p-4 border">
                <h3 className="text-lg font-semibold text-purple-600 mb-2 flex items-center gap-2">
                  <img src={GoogleTranslateIcon} alt="Google Translate ikon" className="w-5 h-5 align-middle" />
                  Google Translate fordítás
                </h3>
                <p className="text-gray-800 dark:text-gray-100 whitespace-pre-wrap">{result.googleTranslation}</p>

                {successTranslator === 'Google Translate' && showSuccessMessage && (
                  <p className="text-sm text-green-600 mt-2">✅ Sikeres értékelés</p>
                )}

                {getEvaluationByTranslator('Google Translate') ? (
                  <button
                    className="mt-4 bg-green-500 hover:bg-green-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('Google Translate');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('Google Translate');
                    }}
                  >
                    ✅ Értékelve – szerkesztés
                  </button>
                ) : (
                  <button
                    className="mt-4 bg-yellow-500 hover:bg-yellow-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('Google Translate');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('Google Translate');
                    }}
                  >
                    ⭐ Értékelés
                  </button>
                )}

                {activeRatingForm === 'Google Translate' && (
                  <div className="mt-4">
                    {ratingError && (
                      <div className="mb-3 px-4 py-2 bg-red-100 border border-red-300 text-red-700 rounded">
                        ⚠️ Kérlek, válassz egy értékelést 1 és 5 csillag között!
                      </div>
                    )}
                    {renderStarSelector(rating, setRating)}
                    <textarea
                      value={comment}
                      onChange={(e) => setComment(e.target.value)}
                      placeholder="Megjegyzés (opcionális)"
                      className="w-full border border-gray-300 rounded p-2 text-sm mb-2 bg-white dark:bg-gray-800 dark:text-white"
                    />
                    <div className="flex gap-2">
                      <button
                        onClick={() => handleSubmitEvaluation('Google Translate')}
                        className="bg-yellow-500 hover:bg-yellow-600 text-white px-3 py-1 rounded text-sm"
                      >
                        Küldés
                      </button>
                      <button
                        onClick={() => {
                          setActiveRatingForm(null);
                          setRating(0);
                          setComment('');
                          setRatingError(false);
                        }}
                        className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 rounded text-sm"
                      >
                        Mégse
                      </button>
                    </div>
                  </div>
                )}
              </div>
            )}

            {hasTranslation(result.deepLTranslation) && (
              <div className="bg-white dark:bg-gray-700 rounded-lg shadow p-4 border">
                <h3 className="text-lg font-semibold text-pink-600 mb-2 flex items-center gap-2">
                  <img src={DeepLIcon} alt="DeepL ikon" className="w-5 h-5 align-middle" />
                  DeepL fordítás
                </h3>
                <p className="text-gray-800 dark:text-gray-100 whitespace-pre-wrap">{result.deepLTranslation}</p>

                {successTranslator === 'DeepL' && showSuccessMessage && (
                  <p className="text-sm text-green-600 mt-2">✅ Sikeres értékelés</p>
                )}

                {getEvaluationByTranslator('DeepL') ? (
                  <button
                    className="mt-4 bg-green-500 hover:bg-green-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('DeepL');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('DeepL');
                    }}
                  >
                    ✅ Értékelve – szerkesztés
                  </button>
                ) : (
                  <button
                    className="mt-4 bg-yellow-500 hover:bg-yellow-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('DeepL');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('DeepL');
                    }}
                  >
                    ⭐ Értékelés
                  </button>
                )}

                {activeRatingForm === 'DeepL' && (
                  <div className="mt-4">
                    {ratingError && (
                      <div className="mb-3 px-4 py-2 bg-red-100 border border-red-300 text-red-700 rounded">
                        ⚠️ Kérlek, válassz egy értékelést 1 és 5 csillag között!
                      </div>
                    )}
                    {renderStarSelector(rating, setRating)}
                    <textarea
                      value={comment}
                      onChange={(e) => setComment(e.target.value)}
                      placeholder="Megjegyzés (opcionális)"
                      className="w-full border border-gray-300 rounded p-2 text-sm mb-2 bg-white dark:bg-gray-800 dark:text-white"
                    />
                    <div className="flex gap-2">
                      <button
                        onClick={() => handleSubmitEvaluation('DeepL')}
                        className="bg-yellow-500 hover:bg-yellow-600 text-white px-3 py-1 rounded text-sm"
                      >
                        Küldés
                      </button>
                      <button
                        onClick={() => {
                          setActiveRatingForm(null);
                          setRating(0);
                          setComment('');
                          setRatingError(false);
                        }}
                        className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 rounded text-sm"
                      >
                        Mégse
                      </button>
                    </div>
                  </div>
                )}
              </div>
            )}

            {hasTranslation(result.microsoftTranslation) && (
              <div className="bg-white dark:bg-gray-700 rounded-lg shadow p-4 border">
                <h3 className="text-lg font-semibold text-red-600 mb-2 flex items-center gap-2">
                  <img src={MicrosoftTranslatorIcon} alt="Microsoft Translator ikon" className="w-5 h-5 align-middle" />
                  Microsoft Translator fordítás
                </h3>
                <p className="text-gray-800 dark:text-gray-100 whitespace-pre-wrap">{result.microsoftTranslation}</p>

                {successTranslator === 'Microsoft Translator' && showSuccessMessage && (
                  <p className="text-sm text-green-600 mt-2">✅ Sikeres értékelés</p>
                )}

                {getEvaluationByTranslator('Microsoft Translator') ? (
                  <button
                    className="mt-4 bg-green-500 hover:bg-green-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('Microsoft Translator');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('Microsoft Translator');
                    }}
                  >
                    ✅ Értékelve – szerkesztés
                  </button>
                ) : (
                  <button
                    className="mt-4 bg-yellow-500 hover:bg-yellow-600 text-white px-4 py-2 rounded text-sm"
                    onClick={() => {
                      setActiveRatingForm('Microsoft Translator');
                      setSuccessTranslator(null);
                      handleOpenEvaluationForm('Microsoft Translator');
                    }}
                  >
                    ⭐ Értékelés
                  </button>
                )}

                {activeRatingForm === 'Microsoft Translator' && (
                  <div className="mt-4">
                    {ratingError && (
                      <div className="mb-3 px-4 py-2 bg-red-100 border border-red-300 text-red-700 rounded">
                        ⚠️ Kérlek, válassz egy értékelést 1 és 5 csillag között!
                      </div>
                    )}
                    {renderStarSelector(rating, setRating)}
                    <textarea
                      value={comment}
                      onChange={(e) => setComment(e.target.value)}
                      placeholder="Megjegyzés (opcionális)"
                      className="w-full border border-gray-300 rounded p-2 text-sm mb-2 bg-white dark:bg-gray-800 dark:text-white"
                    />
                    <div className="flex gap-2">
                      <button
                        onClick={() => handleSubmitEvaluation('Microsoft Translator')}
                        className="bg-yellow-500 hover:bg-yellow-600 text-white px-3 py-1 rounded text-sm"
                      >
                        Küldés
                      </button>
                      <button
                        onClick={() => {
                          setActiveRatingForm(null);
                          setRating(0);
                          setComment('');
                          setRatingError(false);
                        }}
                        className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 rounded text-sm"
                      >
                        Mégse
                      </button>
                    </div>
                  </div>
                )}
              </div>
            )}
          </div>
        )}

        {/* Elemzés gomb */}
        <div className="mt-6">
          <h3 className="text-lg font-semibold text-gray-900 dark:text-white">Válassz referenciát az elemzéshez:</h3>
          <select
            value={selectedReference}
            onChange={(e) => setSelectedReference(e.target.value)}
            className="w-full border border-gray-300 rounded p-2 mt-2 bg-white dark:bg-gray-800 dark:text-white dark:border-gray-600"
          >
            <option value="">-- Kérem válasszon --</option>
            {hasTranslation(result?.chatGptTranslation) && (
              <option value="ChatGpt">ChatGpt</option>
            )}
            {hasTranslation(result?.googleTranslation) && (
              <option value="Google Translate">Google Translate</option>
            )}
            {hasTranslation(result?.microsoftTranslation) && (
              <option value="Microsoft Translator">Microsoft Translator</option>
            )}
            {hasTranslation(result?.deepLTranslation) && (
              <option value="DeepL">DeepL</option>
            )}
          </select>
          {countActiveTranslations() < 2 && selectedReference !== "" && selectedReference !== "-- Kérem válasszon --" && (
            <p className="text-red-500 text-sm mt-2">⚠️ Legalább két fordítót kell használnod az elemzéshez!</p>
          )}
          <button
            onClick={handleAnalyze}
            disabled={ selectedReference === "-- Kérem válasszon --" || selectedReference === "" || countActiveTranslations() < 2}
            className={`mt-4 px-4 py-2 rounded text-sm ${
              selectedReference === "-- Kérem válasszon --"  || selectedReference === "" || countActiveTranslations() < 2
                ? "bg-gray-400 text-white cursor-not-allowed"
                : "bg-blue-600 hover:bg-blue-700 text-white cursor-pointer"
            }`}
          >
            Elemzés indítása
          </button>
        </div>

        {/* Elemzés eredménye */}
        {analysisResult && (
          <div className="mt-6 bg-white dark:bg-gray-700 p-4 rounded-lg shadow">
            <h4 className="text-lg font-semibold text-blue-600 mb-4">Elemzés eredménye</h4>

            {analysisResult.some(a => a.sourceTranslatorName === a.referenceTranslatorName) && (
              <div className="border rounded p-3 mb-6 bg-gray-50 dark:bg-gray-800 flex items-center gap-2">
                {analysisResult
                  .filter(a => a.sourceTranslatorName === a.referenceTranslatorName)
                  .slice(0, 1)
                  .map((ref, idx) => (
                    <div key={`ref-${idx}`} className="flex items-center gap-2 text-sm">
                      <img
                        src={translatorIcons[ref.sourceTranslatorName]}
                        alt={`${ref.sourceTranslatorName} ikon`}
                        className="w-4 h-4"
                      />
                      <strong className={`${translatorColors[ref.sourceTranslatorName]}`}>
                        {ref.sourceTranslatorName} fordítása:
                      </strong>
                      <span className="text-gray-900 dark:text-gray-100">{ref.translatedText}</span>
                    </div>
                  ))}
              </div>
            )}

            <div className="space-y-4">
              {analysisResult
                .filter(
                  a =>
                    a.translatedText?.trim().toLowerCase() !== "(nem futtatva)" &&
                    a.sourceTranslatorName !== a.referenceTranslatorName
                )
                .map((analysis, index) => (
                  <div className="rounded-lg border shadow-sm overflow-hidden bg-white dark:bg-gray-800">
                    <div className="bg-gray-100 dark:bg-gray-700 px-4 py-2 text-sm text-gray-800 dark:text-white flex items-center gap-1">
                      <div className="flex items-center gap-1 text-sm">
                        <img src={translatorIcons[analysis.sourceTranslatorName]} alt="ikon" className="w-5 h-5" />
                        <span className={`${translatorColors[analysis.sourceTranslatorName]} font-semibold`}>
                          {analysis.sourceTranslatorName} fordítása:
                        </span>
                        <span className="ml-1 text-gray-900 dark:text-gray-100">{analysis.translatedText}</span>
                      </div>
                    </div>
                    <div className="p-4 space-y-2 text-sm">
                      <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
                        <div className="mt-2">
                          <p className="text-xs text-gray-500">BLEU</p>
                          <div className="w-full bg-gray-200 rounded h-2 mt-1">
                            <div
                              className={`h-full rounded ${getColor('BLEU', analysis.bleuScoreToReference)}`}
                              style={{ width: `${Math.min(analysis.bleuScoreToReference, 1) * 100}%` }}
                            ></div>
                          </div>
                          <p className="text-sm mt-1 font-medium">{analysis.bleuScoreToReference.toFixed(2)}</p>
                        </div>
                        <div className="mt-2">
                          <p className="text-xs text-gray-500">Similarity</p>
                          <div className="w-full bg-gray-200 rounded h-2 mt-1">
                            <div
                              className={`h-full rounded ${getColor('Similarity', analysis.similarityToReference)}`}
                              style={{ width: `${Math.min(analysis.similarityToReference, 1) * 100}%` }}
                            ></div>
                          </div>
                          <p className="text-sm mt-1 font-medium">{analysis.similarityToReference.toFixed(2)}</p>
                        </div>
                        <div className="mt-2">
                          <p className="text-xs text-gray-500">Length Ratio</p>
                          <div className="w-full bg-gray-200 rounded h-2 mt-1">
                            <div
                              className={`h-full rounded ${getColor('Length Ratio', analysis.lengthRatioToReference)}`}
                              style={{ width: `${Math.min(analysis.lengthRatioToReference, 1) * 100}%` }}
                            ></div>
                          </div>
                          <p className="text-sm mt-1 font-medium">{analysis.lengthRatioToReference.toFixed(2)}</p>
                        </div>
                        <div className="mt-2">
                          <p className="text-xs text-gray-500">Word Ratio</p>
                          <div className="w-full bg-gray-200 rounded h-2 mt-1">
                            <div
                              className={`h-full rounded ${getColor('Word Ratio', analysis.wordRatioToReference)}`}
                              style={{ width: `${Math.min(analysis.wordRatioToReference, 1) * 100}%` }}
                            ></div>
                          </div>
                          <p className="text-sm mt-1 font-medium">{analysis.wordRatioToReference.toFixed(2)}</p>
                        </div>
                      </div>
                    </div>
                  </div>
                ))}
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default TranslationPage;