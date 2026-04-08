// Home page — shown after successful login/signup.
// Receives the current user object and a logout function from App.js.
export default function Home({ user, onLogout }) {
  // Extract user's initials for the avatar (e.g. "John Doe" → "JD")
  const initials = user.name
    .split(' ')       // ["John", "Doe"]
    .map((n) => n[0]) // ["J", "D"]
    .join('')          // "JD"
    .toUpperCase()
    .slice(0, 2);      // Max 2 characters

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-blue-50 via-white to-purple-50 px-4">
      <div className="w-full max-w-md">
        <div className="bg-white rounded-2xl shadow-xl shadow-gray-200/50 border border-gray-100 p-8 text-center">
          {/* Avatar */}
          <div className="inline-flex items-center justify-center w-20 h-20 bg-gradient-to-br from-blue-500 to-purple-600 rounded-full mb-5 shadow-lg shadow-purple-600/20">
            <span className="text-2xl font-bold text-white">{initials}</span>
          </div>

          <h2 className="text-2xl font-bold text-gray-900">Welcome back, {user.name}!</h2>
          <p className="text-gray-500 mt-1">{user.email}</p>

          <div className="mt-6 pt-6 border-t border-gray-100">
            <div className="flex items-center justify-center gap-2 text-sm text-green-600 bg-green-50 rounded-xl py-2 mb-6">
              <svg className="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clipRule="evenodd" />
              </svg>
              Logged in successfully
            </div>

            <button
              onClick={onLogout}
              className="w-full bg-gray-900 text-white py-3 rounded-xl font-semibold hover:bg-gray-800 focus:outline-none focus:ring-2 focus:ring-gray-500 focus:ring-offset-2 transition-all active:scale-[0.98]"
            >
              Sign out
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
