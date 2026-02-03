import { useEffect, useState, useCallback } from 'react';
import { ChevronDown } from 'lucide-react';
import { Trash2 } from 'lucide-react';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import ScrollToTopButton from '../components/ScrollToTopButton';
import { apiFetch } from '../utils/api';

function AnalyzePage({ user }) {
  const [analyses, setAnalyses] = useState([]);
  const [loading, setLoading] = useState(true);
  const [expanded, setExpanded] = useState({});
  //Delete analysis by translationId and referenceTranslatorName
  const [confirmDeleteModalOpen, setConfirmDeleteModalOpen] = useState(false);
  const [selectedTranslationId, setSelectedTranslationId] = useState(null);
  const [selectedReferenceTranslator, setSelectedReferenceTranslator] = useState(null);
  const [groupedEntries, setGroupedEntries] = useState([]);
  //Filter
  const [referenceFilter, setReferenceFilter] = useState('');
  //Order
  const [sortOrder, setSortOrder] = useState('desc');

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon,
  };
  
  const translatorColors = {
    'ChatGpt': 'text-green-600',
    'Google Translate': 'text-purple-600',
    'Microsoft Translator': 'text-red-600',
    'DeepL': 'text-pink-600',
  };

  const formatDate = (dateStr) => new Date(dateStr).toLocaleString('hu-HU', {
    year: 'numeric', month: '2-digit', day: '2-digit',
    hour: '2-digit', minute: '2-digit', second: '2-digit'
  });

  const fetchAnalyses = useCallback(async () => {
    try {
      const data = await apiFetch('/api/analyze/mine', {
        headers: {
          Authorization: `Bearer ${user.token}`
        },
      });
      setAnalyses(data);
    } catch (err) {
      console.error('Hiba az elemzések lekérdezésekor:', err);
    } finally {
      setLoading(false);
    }
  }, [user.token]);

  useEffect(() => {
    fetchAnalyses();
  }, [fetchAnalyses]);

  useEffect(() => {
    const grouped = analyses
      .filter(item => !referenceFilter || item.referenceTranslatorName === referenceFilter)
      .reduce((acc, item) => {
        const { translationId, referenceTranslatorName } = item;
        if (!acc[translationId]) acc[translationId] = {};
        if (!acc[translationId][referenceTranslatorName]) acc[translationId][referenceTranslatorName] = [];
        acc[translationId][referenceTranslatorName].push(item);
        return acc;
      }, {});
  
    const sorted = Object.entries(grouped).sort(([, a], [, b]) =>
      sortOrder === 'asc'
        ? new Date(a[Object.keys(a)[0]][0].createdAt) - new Date(b[Object.keys(b)[0]][0].createdAt)
        : new Date(b[Object.keys(b)[0]][0].createdAt) - new Date(a[Object.keys(a)[0]][0].createdAt)
    );
    setGroupedEntries(sorted);
  }, [analyses, referenceFilter, sortOrder]);  
  
  const handleDelete = async () => {
    try {
      await apiFetch(`/api/analyze/by-translation/${selectedTranslationId}?referenceTranslator=${selectedReferenceTranslator}`, {
        method: 'DELETE',
        headers: { Authorization: `Bearer ${user.token}` },
      });

      toast.success("Elemzés sikeresen törölve.");
      await fetchAnalyses();
    } catch (err) {
      console.error("Hiba történt:", err);
      toast.error("Törlés nem sikerült.");
    } finally {
      setConfirmDeleteModalOpen(false);
      setSelectedTranslationId(null);
      setSelectedReferenceTranslator(null);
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

  if (loading) return (
    <div className="flex justify-center items-center mt-10">
      <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin"></div>
    </div>
  );

  return (
    <div className="max-w-7xl mx-auto p-6">
      <h1 className="text-2xl font-bold mb-4 text-center">Automatikus elemzéseim</h1>
      <div className="flex flex-col md:flex-row gap-6">
        <div className="w-64 bg-white p-4 rounded shadow h-fit sticky top-4">
          <h2 className="text-lg font-semibold mb-4">Rendezés</h2>
          <select className="w-full p-2 rounded border text-sm mb-6" value={sortOrder} onChange={(e) => setSortOrder(e.target.value)}>
            <option value="desc">Legújabb elöl</option>
            <option value="asc">Legrégebbi elöl</option>
          </select>
          <h2 className="text-lg font-semibold mb-4">Szűrés</h2>
          <select className="w-full p-2 rounded border text-sm" value={referenceFilter} onChange={(e) => setReferenceFilter(e.target.value)}>
            <option value="">Összes</option>
            {Object.keys(translatorIcons).map(name => (
              <option key={name} value={name}>{name}</option>
            ))}
          </select>
        </div>

        <div className="flex-1">
          {groupedEntries.length === 0 ? (
            <p className="text-center text-gray-600">Nincs találat a szűrő feltételek szerint.</p>
          ) : (
            groupedEntries.map(([translationId, referenceGroups]) => (
              <div key={translationId} className="bg-white hover:shadow-lg transition-shadow duration-300 p-4 rounded-xl border border-gray-100 hover:border-gray-300 mb-4">
                <p className="mb-4"><strong className="text-blue-600">Eredeti szöveg:</strong> {Object.values(referenceGroups)[0][0].originalText}</p>
                {Object.entries(referenceGroups).map(([refName, group]) => (
                  <div key={refName} className="bg-gray-100 rounded-xl mb-4">
                    <div className="flex justify-between items-center p-3 border-b">
                      <p className="font-semibold">Referencia: <span className={translatorColors[refName]}>{refName}</span></p>
                      <button onClick={() => setExpanded(prev => ({ ...prev, [`${translationId}-${refName}`]: !prev[`${translationId}-${refName}`] }))}>
                        <ChevronDown className={`w-5 h-5 transition-transform ${expanded[`${translationId}-${refName}`] ? 'rotate-180' : ''}`} />
                      </button>
                    </div>

                    {expanded[`${translationId}-${refName}`] && (
                      <div className="p-4">
                        {group.filter(i => i.sourceTranslatorName === refName).map(i => (
                          <div key={`ref-${i.id}`} className="mb-3">
                            <p className="text-sm text-gray-500 mb-2">{formatDate(i.createdAt)}</p>
                            <div className="flex items-start gap-2 text-sm mb-2">
                              <img
                                src={translatorIcons[i.sourceTranslatorName]}
                                alt={i.sourceTranslatorName}
                                className="inline-block w-5 h-5 mr-1 object-contain"
                              />
                              <p className="text-sm">
                                <strong className={`${translatorColors[i.sourceTranslatorName]} mr-1`}>
                                  {i.sourceTranslatorName}:
                                </strong>
                                {i.translatedText}
                              </p>
                            </div>
                          </div>
                        ))}

                        {group.filter(i => i.sourceTranslatorName !== refName).map(i => (
                          <div key={i.id} className="border p-3 rounded bg-white mb-2">
                            <div className="flex items-start gap-2 text-sm mb-2">
                              <img
                                src={translatorIcons[i.sourceTranslatorName]}
                                alt={i.sourceTranslatorName}
                                className="inline-block w-5 h-5 mr-1 object-contain" 
                              />
                              <p className="text-sm">
                                <strong className={`${translatorColors[i.sourceTranslatorName]} mr-1`}>
                                  {i.sourceTranslatorName}:
                                </strong>
                                {i.translatedText}
                              </p>
                            </div>
                            <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm mt-2 ml-6">
                              {[
                                { label: 'BLEU', value: i.bleuScoreToReference },
                                { label: 'Similarity', value: i.similarityToReference },
                                { label: 'Length Ratio', value: i.lengthRatioToReference },
                                { label: 'Word Ratio', value: i.wordRatioToReference },
                              ].map((metric, idx) => (
                                <div key={idx}>
                                  <p className="font-semibold mb-2">
                                    {metric.label}: <span className="text-gray-700">{metric.value.toFixed(2)}</span>
                                  </p>
                                  <div
                                    className="w-full h-2 bg-gray-200 rounded"
                                    title={`${(metric.value * 100).toFixed(0)}%`}
                                  >
                                    <div
                                      className={`h-full rounded ${getColor(metric.label, metric.value)}`}
                                      style={{ width: `${Math.min(metric.value * 100, 100)}%` }}
                                    />
                                  </div>
                                </div>
                              ))}
                            </div>
                          </div>
                        ))}

                        <div className="flex justify-end mt-4">
                          <button onClick={() => {
                            setSelectedTranslationId(translationId);
                            setSelectedReferenceTranslator(refName);
                            setConfirmDeleteModalOpen(true);
                          }} className="text-red-500 flex items-center gap-1 text-sm hover:text-red-700">
                            <Trash2 size={16} /> Törlés
                          </button>
                        </div>
                      </div>
                    )}
                  </div>
                ))}
              </div>
            ))
          )}
        </div>
      </div>

      {confirmDeleteModalOpen && (
        <div className="fixed inset-0 bg-black bg-opacity-30 flex items-center justify-center z-50">
          <div className="bg-white rounded shadow p-6 w-full max-w-sm">
            <h2 className="text-lg font-semibold mb-4">Biztosan törlöd?</h2>
            <div className="flex justify-end gap-2">
              <button onClick={() => setConfirmDeleteModalOpen(false)} className="bg-gray-300 hover:bg-gray-400 text-black px-4 py-1 rounded">Mégse</button>
              <button onClick={handleDelete} className="bg-red-500 hover:bg-red-600 text-white px-4 py-1 rounded">Törlés</button>
            </div>
          </div>
        </div>
      )}
      
      <ToastContainer position="bottom-left" autoClose={3000} hideProgressBar={false} newestOnTop closeOnClick pauseOnFocusLoss draggable pauseOnHover />
      <ScrollToTopButton />
    </div>
  );
}

export default AnalyzePage;