# 🔐 Authentication & Login Implementation - Matrix Authority

## ✅ Yang Sudah Diimplementasikan

### 1. **Login Page** (`LoginView.vue`)
Halaman login yang lengkap dengan fitur:
- ✅ Form login (username & password)
- ✅ Show/hide password toggle
- ✅ Remember me checkbox
- ✅ Loading state saat login
- ✅ Error handling dengan pesan yang user-friendly
- ✅ Success message sebelum redirect
- ✅ Responsive design (mobile & desktop)
- ✅ Auto-redirect jika sudah login
- ✅ Branding Matrix Authority

**Lokasi**: `/frontend/src/views/LoginView.vue`

**Route**: `/login`

### 2. **Route Protection (Navigation Guard)**
Implementasi di `router/index.js`:
- ✅ Semua route (kecuali login) membutuhkan authentication
- ✅ Auto-redirect ke `/login` jika belum login
- ✅ Auto-redirect ke `/` (dashboard) jika sudah login dan mengakses `/login`
- ✅ Preserve redirect URL (bisa kembali ke halaman yang dituju setelah login)

**Cara Kerja**:
```javascript
router.beforeEach((to, from, next) => {
  const isAuthenticated = !!localStorage.getItem('token')
  const requiresAuth = to.matched.some(record => record.meta.requiresAuth !== false)

  if (requiresAuth && !isAuthenticated) {
    // Redirect ke login dengan query redirect
    next({ name: 'login', query: { redirect: to.fullPath } })
  } else if (to.name === 'login' && isAuthenticated) {
    // Sudah login, redirect ke dashboard
    next({ name: 'dashboard' })
  } else {
    next()
  }
})
```

### 3. **Authentication State Management**
Menggunakan **localStorage** untuk menyimpan:
- `token` - JWT token dari backend
- `user` - Data user (JSON string)
- `rememberMe` - Flag remember me

**Auto-logout dari tab lain**:
Aplikasi mendeteksi jika token dihapus dari tab lain dan otomatis logout.

### 4. **App.vue Update**
- ✅ Header/Navigation hanya muncul jika sudah login
- ✅ User menu dengan nama user dan avatar initial
- ✅ Logout functionality
- ✅ Dropdown menu (Profile, Settings, Sign out)
- ✅ Responsive layout yang berbeda untuk login page
- ✅ Auto-reload user data saat route change

**Menu Navigasi**:
- Dashboard
- My Tasks (halaman approval pending)
- History (audit trail)
- Templates
- Users
- Applications

### 5. **API Integration**
Endpoint login sudah terintegrasi via `api.loginUser()`:

```javascript
// POST /api/user/login
{
  "username": "admin",
  "password": "admin123"
}

// Response:
{
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@company.com",
    "fullName": "Administrator",
    "position": "System Admin",
    "department": "IT"
  },
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

## 📁 File-file yang Dibuat/Dimodifikasi

### File Baru:
1. `/frontend/src/views/LoginView.vue` - Halaman login

### File yang Dimodifikasi:
1. `/frontend/src/router/index.js` - Tambah route login & navigation guard
2. `/frontend/src/App.vue` - Update layout dengan authentication state
3. `/frontend/src/services/api.js` - Sudah ada endpoint `loginUser()`

## 🎯 Flow Authentication

### Login Flow:
```
1. User buka aplikasi → Redirect ke /login (jika belum login)
2. User input username & password
3. Submit form → Call API /api/user/login
4. API response dengan { user, token }
5. Simpan token & user ke localStorage
6. Redirect ke dashboard (atau halaman sebelumnya jika ada redirect query)
7. Header & navigation muncul
```

### Logout Flow:
```
1. User klik dropdown menu → Sign out
2. Clear localStorage (token, user, rememberMe)
3. Redirect ke /login
4. Header & navigation hilang
```

### Protected Route Access:
```
1. User akses /users (tanpa login)
2. Router guard cek token di localStorage → Tidak ada
3. Redirect ke /login?redirect=/users
4. Setelah login sukses → Redirect ke /users
```

## 🔒 Security Features

### 1. **Token-based Authentication**
- JWT token disimpan di localStorage
- Token dikirim via header `Authorization: Bearer <token>` di setiap API call
- Interceptor di `api.js` otomatis menambahkan token

### 2. **Auto-logout on 401**
Response interceptor di `api.js`:
```javascript
apiClient.interceptors.response.use(
  response => response,
  error => {
    if (error.response && error.response.status === 401) {
      localStorage.removeItem('token')
      // Redirect to login
    }
    return Promise.reject(error)
  }
)
```

### 3. **Route Protection**
Semua route kecuali `/login` membutuhkan authentication via meta `requiresAuth: true`

### 4. **Cross-tab Logout**
Jika logout dari satu tab, tab lain juga otomatis logout via storage event listener

## 🧪 Testing Authentication

### Test Login:
```bash
# 1. Build frontend
cd frontend
npm run build

# 2. Serve frontend
npx serve -s dist -l 3000

# 3. Akses browser
http://localhost:3000
# Akan auto-redirect ke http://localhost:3000/login

# 4. Login dengan credentials (sesuai database)
Username: admin
Password: admin123  # (atau sesuai seed data)
```

### Test Protected Routes:
```bash
# Tanpa login, akses protected route
http://localhost:3000/users
# Akan redirect ke /login?redirect=/users

# Setelah login
# Akan redirect ke /users
```

### Test Logout:
```
1. Login terlebih dahulu
2. Klik avatar/nama user di top-right
3. Klik "Sign out"
4. Akan redirect ke /login
5. Coba akses /dashboard → Akan redirect lagi ke /login
```

## 📝 Default Credentials

Sesuai dengan database seed, credentials default:
```
Username: admin
Password: admin  (atau lihat di db-seed.sql)

Username: bu.dewi
Password: (lihat seed)

Username: bu.melvin
Password: (lihat seed)
```

## 🚨 IMPORTANT: API External untuk User Data

### Current Status:
✅ Login menggunakan API Matrix Authority sendiri (`/api/user/login`)
✅ User data dari database Matrix Authority

### Yang Perlu Dijelaskan User:
❓ **Apakah user data harus diambil dari API eksternal?**

Jika YA, maka perlu implementasi tambahan:

#### Opsi 1: SSO (Single Sign-On)
```javascript
// Login redirect ke SSO provider
window.location.href = 'https://sso.company.com/login?callback=...'

// Setelah SSO sukses, terima token
// Kemudian exchange token dengan Matrix Authority
```

#### Opsi 2: LDAP/Active Directory
```javascript
// Backend validate credentials ke LDAP
// Jika valid, buat session di Matrix Authority
```

#### Opsi 3: API External untuk Validate User
```javascript
// 1. User login di Matrix Authority
// 2. Backend call API external untuk validate
// 3. Jika valid dari external API, allow login
```

**Contoh struktur jika perlu external API**:
```javascript
// api.js - tambah method
async validateUserExternal(username, password) {
  // Call ke API HR/ERP untuk validate
  const response = await axios.post('http://hr-system.com/api/auth', {
    username,
    password
  })
  return response.data
}

// LoginView.vue
async handleLogin() {
  // 1. Validate ke external API dulu
  const externalUser = await api.validateUserExternal(username, password)

  // 2. Jika valid, login ke Matrix Authority
  if (externalUser.valid) {
    const response = await api.loginUser({
      username,
      password: 'matrix-token-' + externalUser.token
    })
  }
}
```

## 🎨 UI/UX Features

### Login Page:
- ✅ Split layout (branding di kiri, form di kanan)
- ✅ Mobile responsive (full width form di mobile)
- ✅ Material Design style dengan Vuetify
- ✅ Primary color scheme (indigo)
- ✅ Icons untuk visual feedback
- ✅ Loading spinner saat submit
- ✅ Error alerts yang jelas

### Authenticated Layout:
- ✅ Persistent header dengan navigation
- ✅ User menu dengan avatar initial
- ✅ Dropdown menu smooth
- ✅ Active route highlighting
- ✅ Footer dengan copyright

## 🔄 Next Steps (Optional)

### Features yang Bisa Ditambahkan:
1. **Forgot Password** - Reset password via email
2. **Email Verification** - Verifikasi email saat register
3. **2FA (Two-Factor Authentication)** - Extra security layer
4. **Session Timeout** - Auto-logout setelah idle
5. **Password Strength Meter** - Saat register/change password
6. **Login History** - Track login activity
7. **Account Lockout** - Lock account setelah N failed attempts
8. **Remember Device** - Trust device untuk skip 2FA

### Integrasi External:
1. **Google OAuth** - Login dengan Google
2. **Microsoft Azure AD** - Corporate SSO
3. **LDAP Integration** - Active Directory
4. **SAML 2.0** - Enterprise SSO

## 📊 Current Implementation Summary

```
┌─────────────────────────────────────────────────────┐
│          Matrix Authority Authentication            │
├─────────────────────────────────────────────────────┤
│                                                      │
│  ┌──────────────┐         ┌──────────────┐         │
│  │ LoginView    │   API   │   Backend    │         │
│  │   (Vue)      │ ──────> │  UserController        │
│  │              │         │  /api/user/login        │
│  └──────────────┘         └──────────────┘         │
│         │                         │                  │
│         │ Store token             │ JWT Service     │
│         ↓                         ↓                  │
│  ┌──────────────┐         ┌──────────────┐         │
│  │ localStorage │         │   Database   │         │
│  │ - token      │         │   Users      │         │
│  │ - user       │         └──────────────┘         │
│  └──────────────┘                                    │
│         │                                            │
│         │ Router Guard                               │
│         ↓                                            │
│  ┌──────────────┐                                    │
│  │ Protected    │                                    │
│  │ Routes       │                                    │
│  │ (Dashboard)  │                                    │
│  └──────────────┘                                    │
│                                                      │
└─────────────────────────────────────────────────────┘
```

---

**Status**: ✅ **COMPLETED**
**Build Status**: ✅ **SUCCESS**
**Ready for Testing**: ✅ **YES**

**Catatan**:
- Backend API harus running di `localhost:8080`
- Database harus sudah di-seed dengan user data
- Frontend build tersimpan di `/frontend/dist`

---

**Created**: 2025-11-07
**Developer**: Claude + gspe-boy
**Framework**: Vue.js 3 + Vuetify 3
