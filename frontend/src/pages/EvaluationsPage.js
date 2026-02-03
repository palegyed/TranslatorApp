import { useEffect, useState } from 'react';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import ScrollToTopButton from '../components/ScrollToTopButton';
import { apiFetch } from '../utils/api';

function EvaluationsPage({ user }) {
  const [evaluations, setEvaluations] = useState([]);
  const [loading, setLoading] = useState(true);
  //Delete evaluation
  const [confirmDeleteModalOpen, setConfirmDeleteModalOpen] = useState(false);
  const [evaluationToDelete, setEvaluationToDelete] = useState(null);
  //Modify evaluation
  const [editingEvaluationId, setEditingEvaluationId] = useState(null);
  const [editedRating, setEditedRating] = useState(0);
  const [editedComment, setEditedComment] = useState('');
  //Order
  const [sortOrder, setSortOrder] = useState('desc');
  const [selectedTranslators, setSelectedTranslators] = useState(['ChatGpt', 'Google Translate', 'Microsoft Translator', 'DeepL']);
  //Filter
  const [ratingFilter, setRatingFilter] = useState(null);

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon,
  };  
  
  const translatorColors = {
    'ChatGpt': { text: 'text-green-600'},
    'Google Translate': { text: 'text-purple-600'},
    'Microsoft Translator': { text: 'text-red-600'},
    'DeepL': { text: 'text-pink-600'},
  }; 

  useEffect(() => {
    const fetchEvaluations = async () => {
      try {
        const data = await apiFetch('/api/evaluation/mine', {
          headers: {
            Authorization: `Bearer ${user.token}`,
          },
        });
        setEvaluations(data);
      } catch (err) {
        console.error('Hiba az elemzések lekérdezésekor:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchEvaluations();
  }, [user]); 

  if (loading) return (
    <div className="flex justify-center items-center mt-10">
      <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin"></div>
    </div>
  );

  const filteredEvaluations = evaluations
  .filter(ev =>
    selectedTranslators.includes(ev.translatorName) &&
    (ratingFilter === null || ev.rating === ratingFilter)
  )
  .sort((a, b) => sortOrder === 'asc'
    ? new Date(a.createdAt) - new Date(b.createdAt)
    : new Date(b.createdAt) - new Date(a.createdAt)
  );

  return (
    <div className="max-w-7xl mx-auto p-6">
      <h1 className="text-2xl font-bold mb-4 text-center">Leadott értékeléseim</h1>
        <div className="flex flex-col md:flex-row gap-6">
          <div className="w-64 bg-white p-4 rounded shadow h-fit sticky top-4">

            <h2 className="text-lg font-semibold mb-4">Rendezés</h2>
            <label className="block text-sm font-medium text-gray-700 mb-1">Dátum szerint</label>
            <select
              className="w-full p-2 rounded border text-sm mb-6"
              value={sortOrder}
              onChange={(e) => setSortOrder(e.target.value)}
            >
              <option value="desc">Legújabb elöl</option>
              <option value="asc">Legrégebbi elöl</option>
            </select>

            <h2 className="text-lg font-semibold mb-4">Szűrés</h2>
            <label className="block text-sm font-medium text-gray-700 mb-1">Fordítók</label>
            <div className="space-y-1 mb-6">
              <label className="flex items-center gap-2 mb-2">
                <input
                  type="checkbox"
                  checked={selectedTranslators.length === 4}
                  onChange={() => {
                    if (selectedTranslators.length === 4) {
                      setSelectedTranslators([]);
                    } else {
                      setSelectedTranslators(['ChatGpt', 'Google Translate', 'Microsoft Translator', 'DeepL']);
                    }
                  }}
                />
                <span>Összes</span>
              </label>

              {['ChatGpt', 'Google Translate', 'Microsoft Translator', 'DeepL'].map(name => (
                <label key={name} className="flex items-center gap-2">
                  <input
                    type="checkbox"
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

            <label className="block text-sm font-medium text-gray-700 mb-1">Értékelés</label>
            <div className="space-y-1">
              <label className="flex items-center gap-2">
                <input
                  type="radio"
                  checked={ratingFilter === null}
                  onChange={() => setRatingFilter(null)}
                />
                <span>Összes</span>
              </label>

              {[1, 2, 3, 4, 5].map(val => (
                <label key={val} className="flex items-center gap-2">
                  <input
                    type="radio"
                    checked={ratingFilter === val}
                    onChange={() => setRatingFilter(val)}
                  />
                  <span className="text-yellow-400 text-xl leading-none">
                    {[...Array(5)].map((_, i) => (
                      <span key={i} className="hover:text-yellow-500 transition">
                        {i < val ? '★' : '☆'}
                      </span>
                    ))}
                  </span>
                </label>
              ))}
            </div>
          </div>
          <div className="flex-1 space-y-4">
            {filteredEvaluations.length === 0 ? (
              <p className="text-center text-gray-600">Nincs találat a szűrő feltételek szerint.</p>
            ) : (
              filteredEvaluations.map((item, index) => (
                <div key={index} className="bg-white hover:shadow-lg transition-shadow duration-300 p-4 rounded-xl border border-gray-100 hover:border-gray-300 mb-4">
                  <p className="text-sm text-gray-500 dark:text-gray-400 mb-2">
                    {new Date(item.createdAt).toLocaleString()}
                  </p>

                  {item.originalText && (
                    <p className="mb-2"><strong className="text-blue-600">Eredeti szöveg:</strong> {item.originalText}</p>
                  )}
                  {item.translatedText && (
                    <p className="mb-2">
                      {translatorIcons[item.translatorName] && (
                        <img
                          src={translatorIcons[item.translatorName]}
                          alt={item.translatorName}
                          className="inline-block w-5 h-5 mr-1 object-contain align-text-bottom"
                        />
                      )}
                      <strong className={`${translatorColors[item.translatorName]?.text ?? ''} mr-1`}>
                        {item.translatorName} fordítása:
                      </strong>
                      {item.translatedText}
                    </p>
                  )}

                  {item.rating && (
                    <div className="flex items-center gap-2">
                      <strong>Értékelés:</strong>
                      <span className="text-yellow-400 text-xl leading-none">
                        {[...Array(5)].map((_, i) => (
                          <span key={i}>
                            {i < item.rating ? '★' : '☆'}
                          </span>
                        ))}
                        <span className="text-sm text-gray-700 font-medium ml-1">({item.rating} / 5)</span>
                      </span>
                    </div>                  
                  )}
                  {item.comment && (
                    <p><strong>Megjegyzés:</strong> {item.comment}</p>
                  )}

                  {editingEvaluationId === item.id && (
                    <div className="mt-4 space-y-2 border-t pt-4">
                      <div className="flex gap-1 items-center">
                        {[1, 2, 3, 4, 5].map((val) => (
                          <span
                            key={val}
                            className={`cursor-pointer text-xl ${val <= editedRating ? 'text-yellow-400' : 'text-gray-300'}`}
                            onClick={() => setEditedRating(val)}
                          >
                            ★
                          </span>
                        ))}
                      </div>
                      <textarea
                        value={editedComment}
                        onChange={(e) => setEditedComment(e.target.value)}
                        className="w-full p-2 border rounded text-sm"
                        placeholder="Megjegyzés..."
                      />
                      <div className="flex gap-2">
                        <button
                          onClick={async () => {
                            try {
                              const updated = await apiFetch(`/api/evaluation/${item.id}`, {
                                method: 'PUT',
                                headers: {
                                  Authorization: `Bearer ${user.token}`,
                                },
                                body: JSON.stringify({
                                  rating: editedRating,
                                  comment: editedComment,
                                }),
                              });

                              setEvaluations(prev =>
                                prev.map(ev => ev.id === item.id ? updated : ev)
                              );
                              setEditingEvaluationId(null);
                              toast.success("Értékelés frissítve!");
                            } catch (err) {
                              console.error("Hálózati hiba:", err);
                              toast.error("Nem sikerült frissíteni az értékelést.");
                            }
                          }}
                          className="bg-blue-600 hover:bg-blue-700 text-white px-3 py-1 text-sm rounded"
                        >
                          Mentés
                        </button>
                        <button
                          onClick={() => setEditingEvaluationId(null)}
                          className="bg-gray-300 hover:bg-gray-400 text-black px-3 py-1 text-sm rounded"
                        >
                          Mégse
                        </button>
                      </div>
                    </div>
                  )}
                  <div className="flex justify-end gap-2 mt-4">
                    {editingEvaluationId !== item.id && (
                      <button
                        onClick={() => {
                          setEditingEvaluationId(item.id);
                          setEditedRating(item.rating);
                          setEditedComment(item.comment || '');
                        }}
                        className="text-sm bg-yellow-500 hover:bg-yellow-600 text-white px-4 py-1 rounded"
                      >
                        Szerkesztés
                      </button>
                    )}
                    <button
                      onClick={() => {
                        setEvaluationToDelete(item);
                        setConfirmDeleteModalOpen(true);
                      }}
                      className="text-sm bg-red-500 hover:bg-red-600 text-white px-4 py-1 rounded"
                    >
                      Törlés
                    </button>
                  </div>
                </div>
              ))
            )}
          </div>
        </div>

      {confirmDeleteModalOpen && evaluationToDelete && (
        <div className="fixed inset-0 bg-black bg-opacity-30 flex items-center justify-center z-50">
          <div className="bg-white rounded shadow p-6 w-full max-w-sm">
            <h2 className="text-lg font-semibold mb-4">Biztosan törlöd?</h2>
            <p className="mb-4">Ez az értékelés véglegesen törlésre kerül.</p>
            <div className="flex justify-end gap-2">
              <button
                onClick={() => {
                  setConfirmDeleteModalOpen(false);
                  setEvaluationToDelete(null);
                }}
                className="bg-gray-300 hover:bg-gray-400 text-black px-4 py-1 rounded"
              >
                Mégse
              </button>
              <button
                onClick={async () => {
                  try {
                    await apiFetch(`/api/evaluation/${evaluationToDelete.id}`, {
                      method: 'DELETE',
                      headers: {
                        Authorization: `Bearer ${user.token}`,
                      },
                    });

                    setEvaluations(prev =>
                      prev.filter(ev => ev.id !== evaluationToDelete.id)
                    );
                    toast.success("Értékelés sikeresen törölve!");
                  } catch (err) {
                    console.error('Hiba törlés közben:', err);
                    toast.error("Hiba történt a törlés során.");
                  } finally {
                    setConfirmDeleteModalOpen(false);
                    setEvaluationToDelete(null);
                  }
                }}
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

export default EvaluationsPage;