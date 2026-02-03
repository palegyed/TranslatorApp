import { NavLink } from 'react-router-dom';

export default function NavBox({ to, label }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) =>
        isActive
          ? "bg-blue-600 text-white font-medium px-4 py-2 rounded-xl shadow transition"
          : "bg-blue-100 hover:bg-blue-200 text-blue-800 font-medium px-4 py-2 rounded-xl shadow transition"
      }
    >
      {label}
    </NavLink>
  );
}
