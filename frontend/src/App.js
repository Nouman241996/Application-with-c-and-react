import { useState } from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import Signup from './pages/Signup';
import Home from './pages/Home';
import './App.css';

// App is the root component — it controls routing and authentication state.
function App() {
  // ==================== AUTH STATE ====================
  // Check localStorage on first load to see if user is already logged in.
  // useState(() => ...) runs ONCE when the component mounts.
  // If localStorage has user data → user is logged in.
  // If not → user is null (not logged in).
  const [user, setUser] = useState(() => {
    const saved = localStorage.getItem('user');
    return saved ? JSON.parse(saved) : null;
  });

  // Called after successful login or signup.
  // Updates React state so the app re-renders and shows the Home page.
  const handleLogin = (data) => {
    setUser({ name: data.name, email: data.email });
  };

  // Called when user clicks "Sign out".
  // Clears token + user from localStorage and sets state to null.
  // This triggers a re-render → user gets redirected to /login.
  const handleLogout = () => {
    localStorage.removeItem('token');  // Remove JWT token
    localStorage.removeItem('user');   // Remove user info
    setUser(null);                     // Reset state → triggers redirect
  };

  // ==================== ROUTING ====================
  // BrowserRouter enables client-side routing (no page reloads).
  // Routes defines all the pages in our app.
  // Navigate is used to redirect users based on auth state.
  return (
    <BrowserRouter>
      <Routes>
        {/* Home page: only accessible if logged in, otherwise redirect to /login */}
        <Route
          path="/"
          element={user ? <Home user={user} onLogout={handleLogout} /> : <Navigate to="/login" />}
        />
        {/* Login page: only accessible if NOT logged in, otherwise redirect to / */}
        <Route
          path="/login"
          element={!user ? <Login onLogin={handleLogin} /> : <Navigate to="/" />}
        />
        {/* Signup page: only accessible if NOT logged in, otherwise redirect to / */}
        <Route
          path="/signup"
          element={!user ? <Signup onLogin={handleLogin} /> : <Navigate to="/" />}
        />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
