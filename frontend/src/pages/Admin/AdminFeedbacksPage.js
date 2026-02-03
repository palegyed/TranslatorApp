import { useEffect, useState } from 'react';
import { apiFetch } from '../../utils/api';

function AdminFeedbacksPage({ user }) {
  const [feedbacks, setFeedbacks] = useState([]);

  useEffect(() => {
    const fetchData = async () => {
      if (!user || !user.token) return;
      try {
        const data = await apiFetch('/api/evaluation/all', {
          headers: {
            Authorization: `Bearer ${user.token}`
          }
        });
        setFeedbacks(data);
      } catch (err) {
        console.error('Hiba az értékelések lekérésekor:', err);
      }
    };
    fetchData();
  }, [user]);

  return (
    <div className="max-w-5xl mx-auto p-6">
      <h2 className="text-2xl font-bold mb-4">Összes értékelés</h2>
      {feedbacks.length === 0 ? (
        <p className="text-gray-500">Nincs még értékelés.</p>
      ) : (
        feedbacks.map((fb, i) => (
          <div key={i} className="bg-white dark:bg-gray-800 rounded p-4 mb-4 shadow">
            <p><strong>Értékelés ID:</strong> {fb.evaluationId}</p>
            <p><strong>Felhasználó:</strong> {fb.userEmail} (ID: {fb.userId})</p>
            <p><strong>Fordítás ID:</strong> {fb.translationId}</p>
            <p><strong>Eredeti szöveg:</strong> {fb.originalText}</p>
            <p><strong>Fordított szöveg:</strong> {fb.translatedText}</p>
            <p><strong>Nyelvpár:</strong> {fb.sourceLanguage} → {fb.targetLanguage}</p>
            <p><strong>Fordító:</strong> {fb.translatorName}</p>
            <p><strong>Értékelés:</strong> {fb.rating} / 5</p>
            <p><strong>Megjegyzés:</strong> {fb.comment}</p>
            <p><strong>Dátum:</strong> {new Date(fb.createdAt).toLocaleString()}</p>
          </div>
        ))
      )}
    </div>
  );
}

export default AdminFeedbacksPage;