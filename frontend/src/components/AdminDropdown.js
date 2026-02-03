import { useState } from 'react';
import { Link } from 'react-router-dom';

function AdminDropdown() {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <div
        className="relative inline-block"
        onMouseEnter={() => setIsOpen(true)}
        onMouseLeave={() => setIsOpen(false)}
        >
        <div className="bg-blue-100 hover:bg-blue-200 text-blue-800 font-medium px-4 py-2 rounded-xl shadow transition">
            Admin
        </div>
        {isOpen && (
            <div className="absolute left-0 top-full w-48 bg-white dark:bg-gray-800 shadow-lg rounded-md z-50">
            <Link to="/admin/translations" className="block px-4 py-2 hover:bg-gray-100 dark:hover:bg-gray-700">
                Összes fordítás
            </Link>
            <Link to="/admin/feedbacks" className="block px-4 py-2 hover:bg-gray-100 dark:hover:bg-gray-700">
                Összes értékelés
            </Link>
            <Link to="/admin/analyses" className="block px-4 py-2 hover:bg-gray-100 dark:hover:bg-gray-700">
                Összes elemzés
            </Link>
    </div>
  )}
</div>

  );
}

export default AdminDropdown;