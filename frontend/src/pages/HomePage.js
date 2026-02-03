import ChatGptIcon from '../assets/icons/openai.svg';
import GoogleTranslateIcon from '../assets/icons/googletranslate.svg';
import MicrosoftTranslatorIcon from '../assets/icons/microsoft_translator.svg';
import DeepLIcon from '../assets/icons/deepl.svg';

function HomePage() {
  return (
    <div className="min-h-screen bg-gray-50 px-4 py-12">
      <div className="text-center mb-12">
        <h1 className="text-5xl font-extrabold text-gray-800 mb-4">
          Üdvözöl a <span className="text-blue-600">CompareMyTranslation</span>!
        </h1>
        <p className="text-lg text-gray-600 max-w-2xl mx-auto">
          Többnyelvű fordítóplatform – fordítások összehasonlítása, statisztikák, visszajelzések. Mind egy helyen.
        </p>
      </div>

      <div className="max-w-5xl mx-auto grid md:grid-cols-2 lg:grid-cols-3 gap-6 text-left">
        <div className="bg-white p-6 rounded-xl shadow">
          <h3 className="text-xl font-semibold mb-2">Több fordító, egy felületen</h3>
          <p className="text-gray-600">DeepL, Google Translate, Microsoft, ChatGPT – mind használható és összevethető egymással.</p>
        </div>
        <div className="bg-white p-6 rounded-xl shadow">
          <h3 className="text-xl font-semibold mb-2">Fordítás statisztikák</h3>
          <p className="text-gray-600">Lásd hány karaktert fordítottál, milyen nyelveken és melyik motorral.</p>
        </div>
        <div className="bg-white p-6 rounded-xl shadow">
          <h3 className="text-xl font-semibold mb-2">Értékelések és elemzések</h3>
          <p className="text-gray-600">Adj visszajelzést, és elemezd a fordítókat a referenciafordító alapján.</p>
        </div>
      </div>

      <div className="text-center mt-16">
        <h3 className="text-xl font-bold text-gray-700 mb-4">Támogatott fordítómotorok</h3>
        <div className="flex justify-center gap-10 flex-wrap items-center">
          <img src={ChatGptIcon} alt="ChatGPT" className="h-10 w-auto" />
          <img src={GoogleTranslateIcon} alt="Google Translate" className="h-10 w-auto" />
          <img src={DeepLIcon} alt="DeepL" className="h-10 w-auto" />
          <img src={MicrosoftTranslatorIcon} alt="Microsoft Translator" className="h-10 w-auto" />
        </div>
      </div>

      <div className="mt-16 text-center text-sm text-gray-400">
        © {new Date().getFullYear()} CompareMyTranslation. Minden jog fenntartva.
      </div>
    </div>
  );
}

export default HomePage;