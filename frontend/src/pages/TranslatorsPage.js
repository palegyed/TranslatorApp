import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';
import ScrollToTopButton from '../components/ScrollToTopButton';
import { apiFetch } from '../utils/api';

function TranslatorsPage({ user }) {
  const [translators, setTranslators] = useState([]);
  const [loading, setLoading] = useState(true);
  const [sortOption, setSortOption] = useState('name');

  const translatorIcons = {
    'ChatGpt': ChatGptIcon,
    'Google Translate': GoogleTranslateIcon,
    'Microsoft Translator': MicrosoftTranslatorIcon,
    'DeepL': DeepLIcon,
  };

  useEffect(() => {
    const fetchTranslators = async () => {
      try {
        const data = await apiFetch('/api/translators/statistics', {
          headers: { Authorization: `Bearer ${user.token}` },
        });
        setTranslators(data);
      } catch (err) {
        console.error('Hiba a fordítók lekérésekor:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchTranslators();
  }, [user]);

  const sortedTranslators = [...translators].sort((a, b) => {
    if (sortOption === 'rating') {
      return b.averageRating - a.averageRating;
    } else if (sortOption === 'feedbacks') {
      return b.totalFeedbacks - a.totalFeedbacks;
    } else {
      return a.translatorName.localeCompare(b.translatorName);
    }
  });

  if (loading) return (
    <div className="flex justify-center items-center mt-10">
      <div className="w-8 h-8 border-4 border-blue-500 border-t-transparent rounded-full animate-spin"></div>
    </div>
  );

  return (
    <div className="max-w-5xl mx-auto py-8">
      <h1 className="text-3xl font-bold mb-6 text-center">Fordítók és értékelések</h1>

      <div className="flex justify-end mb-6">
        <select
          className="border rounded px-3 py-2 bg-white text-gray-800 shadow-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
          value={sortOption}
          onChange={(e) => setSortOption(e.target.value)}
        >
          <option value="name">Név szerint</option>
          <option value="rating">Átlag értékelés szerint</option>
          <option value="feedbacks">Értékelések száma szerint</option>
        </select>
      </div>

      <div className="grid gap-6">
        {sortedTranslators.map((t) => (
          <Link
            key={t.translatorId}
            to={`/translators/${t.translatorId}`}
            className="block bg-white p-6 rounded-xl shadow hover:shadow-lg transition transform hover:scale-105 border"
          >
            <div className="flex justify-between items-center">
              <div className="flex items-center gap-2">
                {translatorIcons[t.translatorName] && (
                  <img
                    src={translatorIcons[t.translatorName]}
                    alt={`${t.translatorName} ikon`}
                    className="w-6 h-6"
                  />
                )}
                <h2 className="text-xl font-semibold text-blue-600">{t.translatorName}</h2>
              </div>
              <span className="text-sm text-gray-500 flex items-center gap-1">
                🕒 Utolsó értékelés: {t.lastFeedbackDate ? new Date(t.lastFeedbackDate).toLocaleDateString('hu-HU') : 'Nincs értékelés'}
              </span>
            </div>
            <div className="flex items-center gap-2 mt-2">
              <div className="flex gap-1">
                {Array.from({ length: 5 }).map((_, idx) => {
                    const fullStars = Math.floor(t.averageRating);
                    const decimal = t.averageRating - fullStars;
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
              <p className="text-sm text-gray-700">
                {t.averageRating.toFixed(2)} ({t.totalFeedbacks} értékelés)
              </p>
            </div>
          </Link>
        ))}
      </div>

      <ScrollToTopButton />
    </div>
  );
}

export default TranslatorsPage;