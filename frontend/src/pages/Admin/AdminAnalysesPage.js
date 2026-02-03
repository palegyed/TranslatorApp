import { useEffect, useState } from 'react';
import { apiFetch } from '../../utils/api';

function AdminAnalysesPage({ user }) {
  const [analyses, setAnalyses] = useState([]);

  useEffect(() => {
    const fetchData = async () => {
      if (!user || !user.token) return;
      try {
        const data = await apiFetch('/api/analyze/all', {
          headers: {
            Authorization: `Bearer ${user.token}`
          }
        });
        setAnalyses(data);
      } catch (err) {
        console.error('Hiba az elemzések lekérésekor:', err);
      }
    };
    fetchData();
  }, [user]);

  return (
    <div className="max-w-5xl mx-auto p-6">
      <h2 className="text-2xl font-bold mb-4">Összes elemzés</h2>
      {analyses.map((analysis, i) => (
        <div key={i} className="bg-white dark:bg-gray-800 rounded p-4 mb-4 shadow">
            <p><strong>Elemzés ID:</strong> {analysis.analysisId}</p>
            <p><strong>Felhasználó:</strong> {analysis.userEmail} (ID: {analysis.userId})</p>
            <p><strong>Fordítás ID:</strong> {analysis.translationId}</p>
            <p><strong>Eredeti szöveg:</strong> {analysis.originalText}</p>
            <p><strong>Fordított szöveg:</strong> {analysis.translatedText}</p>
            <p><strong>Nyelvpár:</strong> {analysis.sourceLanguage} → {analysis.targetLanguage}</p>
            <p><strong>Fordító:</strong> {analysis.sourceTranslatorName}</p>
            <p><strong>Referencia fordító:</strong> {analysis.referenceTranslatorName}</p>
            <p><strong>BLEU:</strong> {analysis.bleuScoreToReference.toFixed(2)}</p>
            <p><strong>Similarity:</strong> {analysis.similarityToReference.toFixed(2)}</p>
            <p><strong>Length Ratio:</strong> {analysis.lengthRatioToReference.toFixed(2)}</p>
            <p><strong>Word Ratio:</strong> {analysis.wordRatioToReference.toFixed(2)}</p>
            <p><strong>Dátum:</strong> {new Date(analysis.createdAt).toLocaleString()}</p>
        </div>
        ))}
    </div>
  );
}

export default AdminAnalysesPage;