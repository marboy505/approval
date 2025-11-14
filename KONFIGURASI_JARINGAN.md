# 🌐 Konfigurasi Jaringan Matrix Authority BPM System

## 📋 Arsitektur Deployment

```
┌─────────────────────────────────────────────────────────────┐
│                    LOCALHOST (Development)                   │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────────┐         ┌──────────────────┐          │
│  │   Frontend Vue   │  HTTP   │  Backend .NET    │          │
│  │  localhost:3000  │ ──────> │  localhost:8080  │          │
│  │  atau :8081      │         │   (Kestrel)      │          │
│  └──────────────────┘         └──────────────────┘          │
│                                        │                      │
│                                        │ MySQL Connection    │
└────────────────────────────────────────┼─────────────────────┘
                                         │
                                         ↓
                          ┌──────────────────────────┐
                          │  DATABASE SERVER         │
                          │  MySQL Server            │
                          │  (Remote/LAN/Cloud)      │
                          └──────────────────────────┘
                                         ↑
                                         │ Webhook Calls
                          ┌──────────────┴──────────────┐
                          │                             │
                    ┌─────────────┐           ┌─────────────┐
                    │ CRM System  │           │ Manufac.    │
                    │ (Server)    │           │ System      │
                    └─────────────┘           └─────────────┘
```

## 🔧 Konfigurasi Saat Ini

### 1. Frontend Vue.js
**Lokasi**: Berjalan di **localhost** (development mode)
- Port: `3000` atau `8081`
- File konfigurasi: `/frontend/.env`
```env
VUE_APP_API_URL=http://localhost:8080/api
VUE_APP_TITLE=Matrix Authority
```

**API Service**: `/frontend/src/services/api.js`
- Menggunakan environment variable `VUE_APP_API_URL`
- Default fallback: `http://localhost:5000/api`
- Semua API calls menggunakan service ini (tidak hardcoded)

### 2. Backend .NET API
**Lokasi**: Berjalan di **localhost**
- Port: `8080`
- File konfigurasi: `/backend/MatrixAuthority.API/appsettings.json`
```json
{
  "Urls": "http://localhost:8080",
  "ConnectionStrings": {
    "DefaultConnection": "Server=IP_SERVER;Port=3306;Database=db_matrix;User=gspe;Password=xxx;"
  }
}
```

**Database Connection**:
- Mengarah ke **MySQL Server di remote server** (bukan localhost)
- Format: `Server=IP_SERVER;Port=3306;Database=db_matrix`

### 3. Webhook ke Aplikasi Eksternal
**URL Webhook**: Disimpan di tabel `Applications.WebhookUrl`

Contoh:
```sql
-- CRM System di server
WebhookUrl = 'http://192.168.1.50:5000/api/webhook/approval'

-- Manufacturing System di server
WebhookUrl = 'http://manufacturing.company.com/api/approval-callback'
```

**Cara Kerja Webhook**:
1. User approve/reject di Matrix Authority (localhost)
2. Backend Matrix Authority (localhost) kirim HTTP POST ke webhook URL
3. Webhook URL mengarah ke **aplikasi eksternal di server**
4. Aplikasi eksternal menerima notifikasi status approval

## ✅ Yang Sudah Diperbaiki

### File yang Diupdate:

1. **MyTasksView.vue** ✅
   - ❌ Sebelum: `axios.get('http://localhost:8080/api/bpm/tasks?userId=${userId}')`
   - ✅ Sekarang: `api.getMyTasks(userId)`

2. **ApprovalHistoryView.vue** ✅
   - ❌ Sebelum: `axios.get('http://localhost:8080/api/bpm/requests/${id}/history')`
   - ✅ Sekarang: `api.getApprovalHistory(requestId)`

3. **ApplicationsView.vue** ✅
   - Menggunakan `api.getApplications()`, `api.createApplication()`, dll

4. **UsersView.vue** ✅
   - Menggunakan `api.getUsers()`, `api.createUser()`, dll

5. **TemplatesView.vue** ✅
   - Menggunakan `api.getTemplates()`, `api.createTemplate()`, dll

## 🚀 Cara Mengubah Konfigurasi

### Skenario 1: Deploy Backend ke Server
Jika backend dipindah ke server (misal `192.168.1.100:8080`):

**Update `/frontend/.env`:**
```env
VUE_APP_API_URL=http://192.168.1.100:8080/api
VUE_APP_TITLE=Matrix Authority
```

**Rebuild frontend:**
```bash
cd frontend
npm run build
```

### Skenario 2: Deploy ke Production dengan Domain
Jika menggunakan domain (misal `api.company.com`):

**Update `/frontend/.env`:**
```env
VUE_APP_API_URL=https://api.company.com/api
VUE_APP_TITLE=Matrix Authority
```

### Skenario 3: Multi-Environment (Dev, Staging, Production)
Buat file terpisah:

**`.env.development`** (untuk `npm run serve`):
```env
VUE_APP_API_URL=http://localhost:8080/api
```

**`.env.staging`**:
```env
VUE_APP_API_URL=http://staging.company.com/api
```

**`.env.production`** (untuk `npm run build`):
```env
VUE_APP_API_URL=https://api.company.com/api
```

## 📝 Checklist Sebelum Deploy

### Frontend:
- [ ] Update `VUE_APP_API_URL` di `.env`
- [ ] Jalankan `npm run build`
- [ ] Deploy folder `dist/` ke web server
- [ ] Pastikan CORS di backend sudah allow origin frontend

### Backend:
- [ ] Update `Urls` di `appsettings.json`
- [ ] Update `ConnectionStrings` untuk database server
- [ ] Pastikan firewall allow port backend
- [ ] Jalankan `dotnet publish -c Release`
- [ ] Deploy ke server dengan systemd/IIS

### Database:
- [ ] Pastikan MySQL Server accessible dari backend server
- [ ] Buat user database dengan privileges yang tepat
- [ ] Jalankan migration: `dotnet ef database update`

### Webhook/External Apps:
- [ ] Update `WebhookUrl` di tabel `Applications`
- [ ] Pastikan aplikasi eksternal bisa dijangkau dari backend
- [ ] Test webhook dengan approval dummy

## 🔒 Security Notes

1. **HTTPS**: Gunakan HTTPS untuk production
2. **API Key**: Tambahkan authentication untuk webhook
3. **Firewall**: Hanya allow IP tertentu ke backend API
4. **Database**: Gunakan user database dengan privileges minimal
5. **Environment Variables**: Jangan commit `.env` ke git

## 🧪 Testing Koneksi

### Test Backend API dari Frontend:
```bash
curl http://localhost:8080/api/applications
```

### Test Database Connection:
```bash
mysql -h IP_SERVER -u gspe -p db_matrix -e "SHOW TABLES;"
```

### Test Webhook ke External App:
```bash
curl -X POST http://external-app.com/api/webhook \
  -H "Content-Type: application/json" \
  -d '{"status":"approved","requestId":"123"}'
```

---

**Dibuat**: 2025-11-07
**Developer**: Claude + gspe-boy
**Stack**: .NET 8.0 + Vue.js 3 + MySQL + Vuetify 3
