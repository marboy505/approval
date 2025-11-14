# Vue 3 + Vuetify Frontend - Complete Implementation Guide

## 📦 Part 1: Setup & Configuration

### 1. Environment Configuration

Create `.env` file in frontend root:

```env
VITE_API_BASE_URL=http://localhost:5177/api
VITE_WS_HUB_URL=http://localhost:5177/hubs/notifications
```

### 2. Vuetify Plugin Setup

**src/plugins/vuetify.js**

```javascript
import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import '@mdi/font/css/materialdesignicons.css'

const vuetify = createVuetify({
  components,
  directives,
  theme: {
    defaultTheme: 'light',
    themes: {
      light: {
        colors: {
          primary: '#1976D2',
          secondary: '#424242',
          accent: '#82B1FF',
          error: '#FF5252',
          info: '#2196F3',
          success: '#4CAF50',
          warning: '#FFC107',
        },
      },
      dark: {
        colors: {
          primary: '#2196F3',
          secondary: '#424242',
          accent: '#FF4081',
        },
      },
    },
  },
})

export default vuetify
```

### 3. Main.js Configuration

**src/main.js**

```javascript
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import vuetify from './plugins/vuetify'

const app = createApp(App)

app.use(createPinia())
app.use(router)
app.use(vuetify)

app.mount('#app')
```

---

## 🔧 Part 2: Services Layer

### API Service

**src/services/api.js**

```javascript
import axios from 'axios'
import { useAuthStore } from '@/stores/auth'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request interceptor - Add JWT token
api.interceptors.request.use(
  (config) => {
    const authStore = useAuthStore()
    if (authStore.token) {
      config.headers.Authorization = `Bearer ${authStore.token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Response interceptor - Handle errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      const authStore = useAuthStore()
      authStore.logout()
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default api
```

### Auth Service

**src/services/authService.js**

```javascript
import api from './api'

export const authService = {
  async login(username, password) {
    const response = await api.post('/User/login', { username, password })
    return response.data
  },

  async register(userData) {
    const response = await api.post('/User/register', userData)
    return response.data
  },

  async getCurrentUser() {
    const response = await api.get('/User/me')
    return response.data
  },
}
```

### Task Service

**src/services/taskService.js**

```javascript
import api from './api'

export const taskService = {
  async getMyTasks(userId) {
    const response = await api.get(`/Task/my-tasks?userId=${userId}`)
    return response.data
  },

  async submitDecision(stepId, userId, action, comment) {
    const response = await api.post(`/Bpm/submit-decision/${stepId}`, {
      userId,
      action,
      comment,
    })
    return response.data
  },

  async getApprovalHistory(requestId) {
    const response = await api.get(`/Bpm/approval-history/${requestId}`)
    return response.data
  },

  async getMyRequests(userId) {
    const response = await api.get(`/Approval/user/${userId}`)
    return response.data
  },
}
```

### Notification Service

**src/services/notificationService.js**

```javascript
import api from './api'

export const notificationService = {
  async getUnreadNotifications(userId) {
    const response = await api.get(`/Notification/user/${userId}/unread`)
    return response.data
  },

  async getAllNotifications(userId, skip = 0, take = 20) {
    const response = await api.get(`/Notification/user/${userId}?skip=${skip}&take=${take}`)
    return response.data
  },

  async markAsRead(notificationId, userId) {
    const response = await api.patch(`/Notification/${notificationId}/read`, { userId })
    return response.data
  },

  async markAllAsRead(userId) {
    const response = await api.post(`/Notification/user/${userId}/read-all`)
    return response.data
  },

  async getUnreadCount(userId) {
    const response = await api.get(`/Notification/user/${userId}/unread-count`)
    return response.data
  },
}
```

### WebSocket Service

**src/services/websocketService.js**

```javascript
import * as signalR from '@microsoft/signalr'

class WebSocketService {
  constructor() {
    this.connection = null
    this.isConnected = false
  }

  async connect(userId) {
    if (this.isConnected) return

    const hubUrl = `${import.meta.env.VITE_WS_HUB_URL}?userId=${userId}`

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl)
      .withAutomaticReconnect()
      .build()

    try {
      await this.connection.start()
      this.isConnected = true
      console.log('✅ WebSocket connected')
    } catch (err) {
      console.error('❌ WebSocket connection error:', err)
      this.isConnected = false
    }
  }

  async disconnect() {
    if (this.connection) {
      await this.connection.stop()
      this.isConnected = false
      console.log('WebSocket disconnected')
    }
  }

  onNotification(callback) {
    if (this.connection) {
      this.connection.on('ReceiveNotification', callback)
    }
  }

  offNotification() {
    if (this.connection) {
      this.connection.off('ReceiveNotification')
    }
  }
}

export default new WebSocketService()
```

---

## 📦 Part 3: Pinia Stores

### Auth Store

**src/stores/auth.js**

```javascript
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authService } from '@/services/authService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null)
  const user = ref(JSON.parse(localStorage.getItem('user') || 'null'))

  const isAuthenticated = computed(() => !!token.value)
  const userFullName = computed(() => user.value?.fullName || '')
  const userId = computed(() => user.value?.id || null)

  async function login(username, password) {
    try {
      const response = await authService.login(username, password)

      if (response.success) {
        token.value = response.data.token
        user.value = response.data.user

        localStorage.setItem('token', response.data.token)
        localStorage.setItem('user', JSON.stringify(response.data.user))

        return { success: true }
      } else {
        return { success: false, message: response.message }
      }
    } catch (error) {
      return { success: false, message: error.response?.data?.message || 'Login failed' }
    }
  }

  function logout() {
    token.value = null
    user.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }

  return {
    token,
    user,
    isAuthenticated,
    userFullName,
    userId,
    login,
    logout,
  }
})
```

### Notification Store

**src/stores/notification.js**

```javascript
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { notificationService } from '@/services/notificationService'
import websocketService from '@/services/websocketService'
import { useAuthStore } from './auth'

export const useNotificationStore = defineStore('notification', () => {
  const notifications = ref([])
  const unreadCount = ref(0)

  const hasUnread = computed(() => unreadCount.value > 0)

  async function fetchNotifications() {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    try {
      const response = await notificationService.getAllNotifications(authStore.userId)
      if (response.success) {
        notifications.value = response.data
      }
    } catch (error) {
      console.error('Error fetching notifications:', error)
    }
  }

  async function fetchUnreadCount() {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    try {
      const response = await notificationService.getUnreadCount(authStore.userId)
      if (response.success) {
        unreadCount.value = response.data.count
      }
    } catch (error) {
      console.error('Error fetching unread count:', error)
    }
  }

  async function markAsRead(notificationId) {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    try {
      await notificationService.markAsRead(notificationId, authStore.userId)
      await fetchUnreadCount()
      await fetchNotifications()
    } catch (error) {
      console.error('Error marking notification as read:', error)
    }
  }

  async function markAllAsRead() {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    try {
      await notificationService.markAllAsRead(authStore.userId)
      unreadCount.value = 0
      await fetchNotifications()
    } catch (error) {
      console.error('Error marking all as read:', error)
    }
  }

  function setupWebSocket() {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    websocketService.connect(authStore.userId)

    websocketService.onNotification((notification) => {
      console.log('📩 New notification received:', notification)

      // Add to notifications array
      notifications.value.unshift(notification)

      // Increment unread count
      unreadCount.value++

      // Show browser notification
      if (Notification.permission === 'granted') {
        new Notification(notification.title, {
          body: notification.message,
          icon: '/logo.png',
        })
      }
    })
  }

  function disconnectWebSocket() {
    websocketService.disconnect()
  }

  return {
    notifications,
    unreadCount,
    hasUnread,
    fetchNotifications,
    fetchUnreadCount,
    markAsRead,
    markAllAsRead,
    setupWebSocket,
    disconnectWebSocket,
  }
})
```

### Tasks Store

**src/stores/tasks.js**

```javascript
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { taskService } from '@/services/taskService'
import { useAuthStore } from './auth'

export const useTasksStore = defineStore('tasks', () => {
  const tasks = ref([])
  const loading = ref(false)

  const taskCount = computed(() => tasks.value.length)
  const hasTasks = computed(() => taskCount.value > 0)

  async function fetchMyTasks() {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    loading.value = true
    try {
      const response = await taskService.getMyTasks(authStore.userId)
      if (response.success) {
        tasks.value = response.data
      }
    } catch (error) {
      console.error('Error fetching tasks:', error)
    } finally {
      loading.value = false
    }
  }

  async function submitDecision(stepId, action, comment) {
    const authStore = useAuthStore()
    if (!authStore.userId) return

    try {
      const response = await taskService.submitDecision(stepId, authStore.userId, action, comment)

      if (response) {
        // Refresh tasks after submission
        await fetchMyTasks()
        return { success: true }
      }
    } catch (error) {
      console.error('Error submitting decision:', error)
      return { success: false, message: error.message }
    }
  }

  return {
    tasks,
    loading,
    taskCount,
    hasTasks,
    fetchMyTasks,
    submitDecision,
  }
})
```

---

## 🎨 Part 4: Components

### Layout Components

#### AppBar.vue

**src/components/layout/AppBar.vue**

```vue
<template>
  <v-app-bar app color="primary" dark elevation="2">
    <v-app-bar-nav-icon @click="toggleDrawer"></v-app-bar-nav-icon>

    <v-toolbar-title>
      <v-icon class="mr-2">mdi-sitemap</v-icon>
      Matrix Authority BPM
    </v-toolbar-title>

    <v-spacer></v-spacer>

    <!-- Notification Bell -->
    <NotificationBell />

    <!-- User Menu -->
    <v-menu>
      <template v-slot:activator="{ props }">
        <v-btn icon v-bind="props">
          <v-avatar color="secondary" size="40">
            <span class="text-h6">{{ userInitials }}</span>
          </v-avatar>
        </v-btn>
      </template>

      <v-list>
        <v-list-item>
          <v-list-item-title class="font-weight-bold">{{ authStore.userFullName }}</v-list-item-title>
          <v-list-item-subtitle>{{ authStore.user?.email }}</v-list-item-subtitle>
        </v-list-item>

        <v-divider></v-divider>

        <v-list-item @click="handleLogout">
          <template v-slot:prepend>
            <v-icon>mdi-logout</v-icon>
          </template>
          <v-list-item-title>Logout</v-list-item-title>
        </v-list-item>
      </v-list>
    </v-menu>
  </v-app-bar>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import NotificationBell from './NotificationBell.vue'

const emit = defineEmits(['toggle-drawer'])
const router = useRouter()
const authStore = useAuthStore()

const userInitials = computed(() => {
  const name = authStore.userFullName
  if (!name) return '?'
  const parts = name.split(' ')
  return parts.length > 1
    ? `${parts[0][0]}${parts[1][0]}`.toUpperCase()
    : name.slice(0, 2).toUpperCase()
})

function toggleDrawer() {
  emit('toggle-drawer')
}

function handleLogout() {
  authStore.logout()
  router.push('/login')
}
</script>
```

#### NotificationBell.vue

**src/components/layout/NotificationBell.vue**

```vue
<template>
  <v-menu offset-y max-width="400">
    <template v-slot:activator="{ props }">
      <v-btn icon v-bind="props">
        <v-badge
          :content="notificationStore.unreadCount"
          :model-value="notificationStore.hasUnread"
          color="error"
        >
          <v-icon>mdi-bell</v-icon>
        </v-badge>
      </v-btn>
    </template>

    <v-card max-height="500">
      <v-card-title class="d-flex justify-space-between align-center">
        <span>Notifications</span>
        <v-btn
          v-if="notificationStore.hasUnread"
          variant="text"
          size="small"
          @click="markAllAsRead"
        >
          Mark all read
        </v-btn>
      </v-card-title>

      <v-divider></v-divider>

      <v-list v-if="notificationStore.notifications.length > 0" lines="three">
        <v-list-item
          v-for="notification in notificationStore.notifications.slice(0, 10)"
          :key="notification.id"
          :class="{ 'bg-blue-lighten-5': !notification.isRead }"
          @click="markAsRead(notification.id)"
        >
          <template v-slot:prepend>
            <v-avatar :color="getNotificationColor(notification.type)">
              <v-icon>{{ getNotificationIcon(notification.type) }}</v-icon>
            </v-avatar>
          </template>

          <v-list-item-title>{{ notification.title }}</v-list-item-title>
          <v-list-item-subtitle>{{ notification.message }}</v-list-item-subtitle>

          <template v-slot:append>
            <v-list-item-subtitle class="text-caption">
              {{ formatDate(notification.createdAt) }}
            </v-list-item-subtitle>
          </template>
        </v-list-item>
      </v-list>

      <v-card-text v-else class="text-center text-grey">
        No notifications
      </v-card-text>

      <v-divider></v-divider>

      <v-card-actions>
        <v-btn block variant="text" @click="$router.push('/notifications')">
          View all notifications
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-menu>
</template>

<script setup>
import { onMounted, onUnmounted } from 'vue'
import { useNotificationStore } from '@/stores/notification'
import { formatDistanceToNow } from 'date-fns'

const notificationStore = useNotificationStore()

onMounted(() => {
  notificationStore.fetchNotifications()
  notificationStore.fetchUnreadCount()
  notificationStore.setupWebSocket()

  // Request browser notification permission
  if (Notification.permission === 'default') {
    Notification.requestPermission()
  }
})

onUnmounted(() => {
  notificationStore.disconnectWebSocket()
})

function markAsRead(notificationId) {
  notificationStore.markAsRead(notificationId)
}

function markAllAsRead() {
  notificationStore.markAllAsRead()
}

function getNotificationColor(type) {
  const colors = {
    task_assigned: 'info',
    request_approved: 'success',
    request_rejected: 'error',
    request_cancelled: 'warning',
  }
  return colors[type] || 'grey'
}

function getNotificationIcon(type) {
  const icons = {
    task_assigned: 'mdi-clipboard-check',
    request_approved: 'mdi-check-circle',
    request_rejected: 'mdi-close-circle',
    request_cancelled: 'mdi-cancel',
  }
  return icons[type] || 'mdi-information'
}

function formatDate(date) {
  return formatDistanceToNow(new Date(date), { addSuffix: true })
}
</script>
```

Continue to Part 5 for Views implementation...

