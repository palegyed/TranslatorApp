import { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import ScrollToTopButton from '../components/ScrollToTopButton';
import { apiFetch } from '../utils/api';

function TranslatorDetailPage({ user }) {
  const { id } = useParams();
  const navigate = useNavigate();
  const [translator, setTranslator] = useState(null);
  const [loading, setLoading] = useState(true);
  const [selectedRating, setSelectedRating] = useState(null);
  const [feedbacks, setFeedbacks] = useState([]);
  const [sortOption, setSortOption] = useState('latest');
  const [showAllFeedbacks, setShowAllFeedbacks] = useState(false);

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon,
  };

  const translatorDescriptions = {
    "ChatGpt": "Mesterséges intelligencián alapuló általános fordító.",
    "Google Translate": "Gyors, széles nyelvi választékot kínáló online fordító.",
    "DeepL": "Kiváló minőségű, kontextusérzékeny fordításokra specializálódott.",
    "Microsoft Translator": "Több platformon elérhető, megbízható gépi fordító szolgáltatás."
  };

  useEffect(() => {
    const fetchTranslator = async () => {
      try {
        const data = await apiFetch(`/api/translators/${id}/rating-distribution`, {
          headers: { Authorization: `Bearer ${user.token}` },
        });
        setTranslator(data);
      } catch (error) {
        console.error('Hiba a fordító adatainak lekérésénél: ', error.message);
      } finally {
        setLoading(false);
      }
    };

    const fetchFeedbacks = async () => {
      try {
        const data = await apiFetch(`/api/translators/${id}/feedbacks`, {
          headers: { Authorization: `Bearer ${user.token}` },
        });
        setFeedbacks(data.feedbacks || []);
      } catch (error) {
        console.error('Hiba az értékelések lekérésénél: ', error.message);
      }
    };

    fetchTranslator();
    fetchFeedbacks();
  }, [id, user]);

  const filteredFeedbacks = selectedRating 
    ? feedbacks.filter(f => f.rating === selectedRating) 
    : feedbacks;

  const sortedFeedbacks = [...filteredFeedbacks].sort((a, b) => {
    if (sortOption === 'latest') {
      return new Date(b.createdAt) - new Date(a.createdAt);
    } else if (sortOption === 'highest') {
      return b.rating - a.rating;
    } else if (sortOption === 'lowest') {
      return a.rating - b.rating;
    }
    return 0;
  });

  if (loading) return (
    <div className="flex justify-center items-center mt-10">
      <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin"></div>
    </div>
  );
  
  if (!translator) return <p className="text-center mt-10 text-red-500">A fordító nem található.</p>;

  const displayedFeedbacks = showAllFeedbacks ? sortedFeedbacks : sortedFeedbacks.slice(0, 10);

  return (
    <div className="max-w-3xl mx-auto py-8 px-4 relative">

      <button
        onClick={() => navigate('/translators')}
        className="absolute left-4 top-4 flex items-center gap-2 text-blue-600 hover:underline"
      >
        <span className="text-2xl">←</span>
        <span className="text-sm">Vissza</span>
      </button>

      <div className="flex items-center justify-center gap-2 mb-4 mt-6">
        {translatorIcons[translator.translatorName] && (
          <img
            src={translatorIcons[translator.translatorName]}
            alt={translator.translatorName}
            className="w-8 h-8 object-contain"
          />
        )}
        <h1 className="text-3xl font-bold">{translator.translatorName}</h1>
      </div>

      {translatorDescriptions[translator.translatorName] && (
        <p className="text-center text-gray-600 mb-6">
          {translatorDescriptions[translator.translatorName]}
        </p>
      )}

      <div className="flex items-center justify-center gap-2 mb-6">
        <div className="flex gap-1.5">
            {Array.from({ length: 5 }).map((_, idx) => {
                const fullStars = Math.floor(translator.averageRating);
                const decimal = translator.averageRating - fullStars;
                let starFill = 0;

                if (idx < fullStars) {
                    starFill = 100;
                } else if (idx === fullStars) {
                    if (decimal >= 0.75) starFill = 43;
                    else if (decimal > 0.5 && decimal < 75) starFill = 38;
                    else if (decimal === 0.5) starFill = 32;
                    else if (decimal >= 0.25 && decimal < 50) starFill = 25;
                    else starFill = 0;
                }

                return (
                <div key={idx} className="relative w-8 h-8">
                    <div className="absolute inset-0 text-gray-300 text-2xl">★</div>
                    <div
                    className="absolute inset-0 overflow-hidden text-yellow-400 text-2xl"
                    style={{ width: `${starFill}%`, transition: 'width 0.3s ease' }}
                    >
                    ★
                    </div>
                </div>
                );
            })}
        </div>
        <span className="text-xl font-medium">{translator.averageRating.toFixed(2)} / 5</span>
        <span className="text-sm text-gray-500">({translator.total} értékelés)</span>
      </div>

      <div className="space-y-3 mb-8">
        {Object.entries(translator.distribution)
          .sort((a, b) => b[0] - a[0])
          .map(([rating, count]) => (
            <div 
              key={rating}
              onClick={() => setSelectedRating(selectedRating === parseInt(rating) ? null : parseInt(rating))}
              className={`flex items-center gap-2 cursor-pointer transition-all duration-200 ${
                selectedRating === parseInt(rating) ? 'scale-105 bg-blue-100 p-2 rounded-md' : ''
              }`}
            >
              <span className="w-8">{rating}★</span>
              <div className="w-full bg-gray-200 rounded h-3 relative">
                <div
                  className="h-3 bg-yellow-400 rounded transition-all duration-300"
                  style={{ width: `${translator.total ? (count / translator.total) * 100 : 0}%` }}
                  title={`${count} db`}
                />
              </div>
              <span className="w-10 text-sm text-gray-600">{translator.total ? ((count / translator.total) * 100).toFixed(0) : 0}%</span>
            </div>
          ))}
      </div>

      <div className="flex justify-end mb-4">
        <select
          className="border rounded px-3 py-1 bg-white text-gray-800"
          value={sortOption}
          onChange={(e) => setSortOption(e.target.value)}
        >
          <option value="latest">Legújabb</option>
          <option value="highest">Legmagasabb értékelés</option>
          <option value="lowest">Legalacsonyabb értékelés</option>
        </select>
      </div>

      <div className="space-y-4 mb-8">
        {displayedFeedbacks.length === 0 ? (
          <p className="text-center text-gray-500">Nincs ilyen értékelés.</p>
        ) : (
          displayedFeedbacks.map(f => (
            <div key={f.feedbackId} className="border rounded-lg p-4 bg-gray-50">
              <div className="flex justify-between mb-2">
                <span className="font-medium">{f.userEmail}</span>
                <span className="text-sm text-gray-600">{new Date(f.createdAt).toLocaleDateString()}</span>
              </div>
              <div className="flex items-center gap-2">
                <span className="font-bold text-yellow-500">{f.rating}★</span>
                <p className="text-sm text-gray-700">{f.comment}</p>
              </div>
            </div>
          ))
        )}
      </div>

      {!showAllFeedbacks && sortedFeedbacks.length > 10 && (
        <div className="flex justify-center mb-10">
          <button
            onClick={() => setShowAllFeedbacks(true)}
            className="px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white rounded-md shadow"
          >
            Összes vélemény megjelenítése
          </button>
        </div>
      )}

      <ScrollToTopButton />
    </div>
  );
}

export default TranslatorDetailPage;