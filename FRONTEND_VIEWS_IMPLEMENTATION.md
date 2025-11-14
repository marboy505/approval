# Vue 3 + Vuetify Views - Complete Implementation

## 🔐 Part 5: Authentication Views

### Login.vue

**src/views/Login.vue**

```vue
<template>
  <v-container fluid class="fill-height bg-gradient">
    <v-row justify="center" align="center">
      <v-col cols="12" sm="8" md="5" lg="4">
        <v-card class="elevation-12">
          <v-toolbar color="primary" dark flat>
            <v-toolbar-title>
              <v-icon large class="mr-2">mdi-sitemap</v-icon>
              Matrix Authority BPM
            </v-toolbar-title>
          </v-toolbar>

          <v-card-text class="pa-6">
            <v-alert v-if="error" type="error" class="mb-4">
              {{ error }}
            </v-alert>

            <v-form @submit.prevent="handleLogin" ref="formRef">
              <v-text-field
                v-model="username"
                label="Username"
                prepend-icon="mdi-account"
                :rules="[rules.required]"
                required
              ></v-text-field>

              <v-text-field
                v-model="password"
                label="Password"
                prepend-icon="mdi-lock"
                :type="showPassword ? 'text' : 'password'"
                :append-icon="showPassword ? 'mdi-eye' : 'mdi-eye-off'"
                @click:append="showPassword = !showPassword"
                :rules="[rules.required]"
                required
              ></v-text-field>

              <v-btn
                block
                color="primary"
                size="large"
                type="submit"
                :loading="loading"
                class="mt-4"
              >
                Login
              </v-btn>
            </v-form>
          </v-card-text>

          <v-divider></v-divider>

          <v-card-text class="text-center">
            <p class="text-caption text-grey mb-2">Demo Credentials:</p>
            <p class="text-caption">
              <strong>Admin:</strong> admin / admin123<br />
              <strong>Manager:</strong> ops_manager / password123<br />
              <strong>Staff:</strong> ops_staff / password123
            </p>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const authStore = useAuthStore()

const username = ref('')
const password = ref('')
const showPassword = ref(false)
const loading = ref(false)
const error = ref('')
const formRef = ref(null)

const rules = {
  required: (value) => !!value || 'Field is required',
}

async function handleLogin() {
  const { valid } = await formRef.value.validate()
  if (!valid) return

  loading.value = true
  error.value = ''

  const result = await authStore.login(username.value, password.value)

  loading.value = false

  if (result.success) {
    router.push('/dashboard')
  } else {
    error.value = result.message || 'Login failed. Please try again.'
  }
}
</script>

<style scoped>
.bg-gradient {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
}
</style>
```

---

## 📊 Dashboard View

**src/views/Dashboard.vue**

```vue
<template>
  <v-container fluid>
    <v-row class="mb-4">
      <v-col>
        <h1 class="text-h4 font-weight-bold">Dashboard</h1>
        <p class="text-subtitle-1 text-grey">Welcome back, {{ authStore.userFullName }}</p>
      </v-col>
    </v-row>

    <!-- Statistics Cards -->
    <v-row>
      <v-col cols="12" sm="6" md="3">
        <v-card color="info" dark>
          <v-card-text>
            <div class="d-flex justify-space-between align-center">
              <div>
                <p class="text-caption mb-1">Pending Tasks</p>
                <p class="text-h4 font-weight-bold">{{ tasksStore.taskCount }}</p>
              </div>
              <v-icon size="48">mdi-clipboard-check-outline</v-icon>
            </div>
          </v-card-text>
          <v-card-actions>
            <v-btn variant="text" @click="$router.push('/tasks')">
              View Tasks
              <v-icon right>mdi-arrow-right</v-icon>
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>

      <v-col cols="12" sm="6" md="3">
        <v-card color="success" dark>
          <v-card-text>
            <div class="d-flex justify-space-between align-center">
              <div>
                <p class="text-caption mb-1">Approved Requests</p>
                <p class="text-h4 font-weight-bold">{{ stats.approvedCount }}</p>
              </div>
              <v-icon size="48">mdi-check-circle-outline</v-icon>
            </div>
          </v-card-text>
        </v-card>
      </v-col>

      <v-col cols="12" sm="6" md="3">
        <v-card color="warning" dark>
          <v-card-text>
            <div class="d-flex justify-space-between align-center">
              <div>
                <p class="text-caption mb-1">Pending Requests</p>
                <p class="text-h4 font-weight-bold">{{ stats.pendingCount }}</p>
              </div>
              <v-icon size="48">mdi-clock-outline</v-icon>
            </div>
          </v-card-text>
        </v-card>
      </v-col>

      <v-col cols="12" sm="6" md="3">
        <v-card color="error" dark>
          <v-card-text>
            <div class="d-flex justify-space-between align-center">
              <div>
                <p class="text-caption mb-1">Rejected Requests</p>
                <p class="text-h4 font-weight-bold">{{ stats.rejectedCount }}</p>
              </div>
              <v-icon size="48">mdi-close-circle-outline</v-icon>
            </div>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <!-- Charts -->
    <v-row>
      <v-col cols="12" md="6">
        <v-card>
          <v-card-title>Recent Approval Activity</v-card-title>
          <v-card-text>
            <p class="text-grey">Last 7 days approval trends</p>
            <!-- Add Chart.js chart here -->
          </v-card-text>
        </v-card>
      </v-col>

      <v-col cols="12" md="6">
        <v-card>
          <v-card-title>My Recent Tasks</v-card-title>
          <v-card-text>
            <v-list v-if="tasksStore.tasks.length > 0" lines="two">
              <v-list-item
                v-for="task in tasksStore.tasks.slice(0, 5)"
                :key="task.id"
                @click="$router.push(`/tasks/${task.id}`)"
              >
                <template v-slot:prepend>
                  <v-avatar color="primary">
                    <v-icon>mdi-file-document</v-icon>
                  </v-avatar>
                </template>

                <v-list-item-title>{{ task.request?.title }}</v-list-item-title>
                <v-list-item-subtitle>
                  From: {{ task.request?.requester?.fullName }}
                </v-list-item-subtitle>

                <template v-slot:append>
                  <v-chip size="small" color="warning">Pending</v-chip>
                </template>
              </v-list-item>
            </v-list>

            <div v-else class="text-center text-grey py-8">
              <v-icon size="64" color="grey-lighten-2">mdi-check-all</v-icon>
              <p class="mt-4">No pending tasks</p>
            </div>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useTasksStore } from '@/stores/tasks'
import api from '@/services/api'

const authStore = useAuthStore()
const tasksStore = useTasksStore()

const stats = ref({
  approvedCount: 0,
  pendingCount: 0,
  rejectedCount: 0,
})

onMounted(async () => {
  await tasksStore.fetchMyTasks()
  await fetchStats()
})

async function fetchStats() {
  try {
    const response = await api.get(`/Dashboard/statistics?userId=${authStore.userId}`)
    if (response.data.success) {
      stats.value = response.data.data
    }
  } catch (error) {
    console.error('Error fetching stats:', error)
  }
}
</script>
```

---

## ✅ My Tasks View

**src/views/MyTasks.vue**

```vue
<template>
  <v-container fluid>
    <v-row class="mb-4">
      <v-col>
        <h1 class="text-h4 font-weight-bold">My Tasks</h1>
        <p class="text-subtitle-1 text-grey">
          {{ tasksStore.taskCount }} pending approval{{ tasksStore.taskCount !== 1 ? 's' : '' }}
        </p>
      </v-col>
      <v-col class="text-right">
        <v-btn color="primary" @click="tasksStore.fetchMyTasks()" :loading="tasksStore.loading">
          <v-icon left>mdi-refresh</v-icon>
          Refresh
        </v-btn>
      </v-col>
    </v-row>

    <!-- Tasks List -->
    <v-row>
      <v-col v-if="tasksStore.loading">
        <v-skeleton-loader type="card"></v-skeleton-loader>
        <v-skeleton-loader type="card" class="mt-4"></v-skeleton-loader>
      </v-col>

      <v-col v-else-if="!tasksStore.hasTasks">
        <v-card class="text-center pa-12">
          <v-icon size="120" color="grey-lighten-2">mdi-check-all</v-icon>
          <h2 class="text-h5 mt-6 mb-2">All caught up!</h2>
          <p class="text-grey">You have no pending approval tasks.</p>
        </v-card>
      </v-col>

      <v-col v-else cols="12">
        <v-card
          v-for="task in tasksStore.tasks"
          :key="task.id"
          class="mb-4"
          elevation="2"
        >
          <v-card-title class="d-flex justify-space-between">
            <div>
              <v-icon class="mr-2">mdi-file-document</v-icon>
              {{ task.request?.title }}
            </div>
            <v-chip color="warning" size="small">
              Step {{ task.stepNumber }}
            </v-chip>
          </v-card-title>

          <v-card-text>
            <v-row>
              <v-col cols="12" md="6">
                <p class="text-subtitle-2 mb-1">
                  <v-icon small class="mr-1">mdi-account</v-icon>
                  Requester: {{ task.request?.requester?.fullName }}
                </p>
                <p class="text-subtitle-2 mb-1">
                  <v-icon small class="mr-1">mdi-office-building</v-icon>
                  Department: {{ task.request?.requester?.department }}
                </p>
              </v-col>
              <v-col cols="12" md="6">
                <p class="text-subtitle-2 mb-1">
                  <v-icon small class="mr-1">mdi-calendar</v-icon>
                  Created: {{ formatDate(task.createdAt) }}
                </p>
                <p class="text-subtitle-2 mb-1">
                  <v-icon small class="mr-1">mdi-shield-account</v-icon>
                  Role: {{ task.approverRole || 'Direct Assignment' }}
                </p>
              </v-col>
            </v-row>

            <v-divider class="my-3"></v-divider>

            <p class="text-body-2">{{ task.request?.description }}</p>

            <!-- Request Data -->
            <v-expansion-panels v-if="task.request?.data" class="mt-3">
              <v-expansion-panel>
                <v-expansion-panel-title>
                  <v-icon class="mr-2">mdi-information</v-icon>
                  Request Details
                </v-expansion-panel-title>
                <v-expansion-panel-text>
                  <pre class="text-caption">{{ formatJSON(task.request.data) }}</pre>
                </v-expansion-panel-text>
              </v-expansion-panel>
            </v-expansion-panels>
          </v-card-text>

          <v-card-actions class="px-4 pb-4">
            <v-spacer></v-spacer>
            <v-btn
              color="success"
              variant="elevated"
              @click="openApprovalDialog(task, 'APPROVE')"
            >
              <v-icon left>mdi-check</v-icon>
              Approve
            </v-btn>
            <v-btn
              color="error"
              variant="elevated"
              @click="openApprovalDialog(task, 'REJECT')"
            >
              <v-icon left>mdi-close</v-icon>
              Reject
            </v-btn>
            <v-btn variant="outlined" @click="viewHistory(task.request.id)">
              <v-icon left>mdi-history</v-icon>
              History
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>

    <!-- Approval Dialog -->
    <v-dialog v-model="showDialog" max-width="500">
      <v-card>
        <v-card-title :class="dialogAction === 'APPROVE' ? 'bg-success' : 'bg-error'">
          {{ dialogAction === 'APPROVE' ? 'Approve Request' : 'Reject Request' }}
        </v-card-title>

        <v-card-text class="pt-4">
          <p class="mb-4">
            Are you sure you want to <strong>{{ dialogAction.toLowerCase() }}</strong> this request?
          </p>

          <v-textarea
            v-model="comment"
            label="Comment (optional)"
            rows="3"
            outlined
            hint="Add your comment or reason for this decision"
          ></v-textarea>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn variant="text" @click="closeDialog">Cancel</v-btn>
          <v-btn
            :color="dialogAction === 'APPROVE' ? 'success' : 'error'"
            variant="elevated"
            @click="submitDecision"
            :loading="submitting"
          >
            Confirm
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useTasksStore } from '@/stores/tasks'
import { formatDistanceToNow } from 'date-fns'

const router = useRouter()
const tasksStore = useTasksStore()

const showDialog = ref(false)
const dialogAction = ref('APPROVE')
const selectedTask = ref(null)
const comment = ref('')
const submitting = ref(false)

onMounted(() => {
  tasksStore.fetchMyTasks()
})

function formatDate(date) {
  return formatDistanceToNow(new Date(date), { addSuffix: true })
}

function formatJSON(jsonString) {
  try {
    return JSON.stringify(JSON.parse(jsonString), null, 2)
  } catch {
    return jsonString
  }
}

function openApprovalDialog(task, action) {
  selectedTask.value = task
  dialogAction.value = action
  comment.value = ''
  showDialog.value = true
}

function closeDialog() {
  showDialog.value = false
  selectedTask.value = null
  comment.value = ''
}

async function submitDecision() {
  if (!selectedTask.value) return

  submitting.value = true

  const result = await tasksStore.submitDecision(
    selectedTask.value.id,
    dialogAction.value,
    comment.value
  )

  submitting.value = false

  if (result.success) {
    closeDialog()
    // Show success message (you can use Vuetify snackbar)
    console.log('✅ Decision submitted successfully')
  } else {
    console.error('❌ Failed to submit decision')
  }
}

function viewHistory(requestId) {
  router.push(`/requests/${requestId}`)
}
</script>
```

---

## 📝 My Requests View

**src/views/MyRequests.vue**

```vue
<template>
  <v-container fluid>
    <v-row class="mb-4">
      <v-col>
        <h1 class="text-h4 font-weight-bold">My Requests</h1>
        <p class="text-subtitle-1 text-grey">Track your submitted approval requests</p>
      </v-col>
    </v-row>

    <!-- Filter Tabs -->
    <v-tabs v-model="tab" class="mb-4">
      <v-tab value="all">All</v-tab>
      <v-tab value="pending">Pending</v-tab>
      <v-tab value="approved">Approved</v-tab>
      <v-tab value="rejected">Rejected</v-tab>
    </v-tabs>

    <!-- Requests List -->
    <v-row>
      <v-col cols="12">
        <v-card
          v-for="request in filteredRequests"
          :key="request.id"
          class="mb-4"
          @click="viewRequest(request.id)"
          hover
        >
          <v-card-title class="d-flex justify-space-between">
            <div>{{ request.title }}</div>
            <v-chip :color="getStatusColor(request.status)" size="small">
              {{ request.status.toUpperCase() }}
            </v-chip>
          </v-card-title>

          <v-card-text>
            <p class="text-body-2 mb-2">{{ request.description }}</p>

            <v-progress-linear
              :model-value="(request.currentStep / request.totalSteps) * 100"
              :color="getStatusColor(request.status)"
              height="8"
              rounded
              class="mb-2"
            ></v-progress-linear>

            <p class="text-caption">
              Progress: {{ request.currentStep }} / {{ request.totalSteps }} steps
            </p>

            <p class="text-caption text-grey mt-2">
              Created {{ formatDate(request.createdAt) }}
            </p>
          </v-card-text>
        </v-card>

        <div v-if="filteredRequests.length === 0" class="text-center text-grey py-12">
          <v-icon size="80">mdi-inbox</v-icon>
          <p class="mt-4">No requests found</p>
        </div>
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { taskService } from '@/services/taskService'
import { formatDistanceToNow } from 'date-fns'

const router = useRouter()
const authStore = useAuthStore()

const tab = ref('all')
const requests = ref([])

const filteredRequests = computed(() => {
  if (tab.value === 'all') return requests.value
  return requests.value.filter((r) => r.status === tab.value)
})

onMounted(async () => {
  await fetchRequests()
})

async function fetchRequests() {
  try {
    const response = await taskService.getMyRequests(authStore.userId)
    if (response.success) {
      requests.value = response.data
    }
  } catch (error) {
    console.error('Error fetching requests:', error)
  }
}

function getStatusColor(status) {
  const colors = {
    pending: 'warning',
    approved: 'success',
    rejected: 'error',
    cancelled: 'grey',
  }
  return colors[status] || 'grey'
}

function formatDate(date) {
  return formatDistanceToNow(new Date(date), { addSuffix: true })
}

function viewRequest(requestId) {
  router.push(`/requests/${requestId}`)
}
</script>
```

---

## 🎨 Router Configuration

**src/router/index.js**

```javascript
import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('@/views/Login.vue'),
    meta: { requiresGuest: true },
  },
  {
    path: '/',
    redirect: '/dashboard',
  },
  {
    path: '/dashboard',
    name: 'Dashboard',
    component: () => import('@/views/Dashboard.vue'),
    meta: { requiresAuth: true },
  },
  {
    path: '/tasks',
    name: 'MyTasks',
    component: () => import('@/views/MyTasks.vue'),
    meta: { requiresAuth: true },
  },
  {
    path: '/requests',
    name: 'MyRequests',
    component: () => import('@/views/MyRequests.vue'),
    meta: { requiresAuth: true },
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

// Navigation guards
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()

  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next('/login')
  } else if (to.meta.requiresGuest && authStore.isAuthenticated) {
    next('/dashboard')
  } else {
    next()
  }
})

export default router
```

---

## 🚀 App.vue (Main Layout)

**src/App.vue**

```vue
<template>
  <v-app>
    <template v-if="authStore.isAuthenticated">
      <AppBar @toggle-drawer="drawer = !drawer" />

      <v-navigation-drawer v-model="drawer" app>
        <v-list>
          <v-list-item
            v-for="item in menuItems"
            :key="item.to"
            :to="item.to"
            link
          >
            <template v-slot:prepend>
              <v-icon>{{ item.icon }}</v-icon>
            </template>
            <v-list-item-title>{{ item.title }}</v-list-item-title>
          </v-list-item>
        </v-list>
      </v-navigation-drawer>

      <v-main>
        <router-view />
      </v-main>
    </template>

    <template v-else>
      <router-view />
    </template>
  </v-app>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useAuthStore } from './stores/auth'
import AppBar from './components/layout/AppBar.vue'

const authStore = useAuthStore()
const drawer = ref(true)

const menuItems = computed(() => [
  { title: 'Dashboard', icon: 'mdi-view-dashboard', to: '/dashboard' },
  { title: 'My Tasks', icon: 'mdi-clipboard-check', to: '/tasks' },
  { title: 'My Requests', icon: 'mdi-file-document-multiple', to: '/requests' },
])
</script>
```

---

## ✅ Congratulations!

You now have a complete Oracle Fusion-style BPM system with:

- ✅ Complete backend with dynamic workflow engine
- ✅ Real-time notifications via WebSocket
- ✅ Email notifications
- ✅ Vue 3 + Vuetify frontend
- ✅ Comprehensive dummy data

### 📝 Next Steps

1. Run backend: `cd backend/MatrixAuthority.API && dotnet run`
2. Run frontend: `cd frontend-bpm && npm run dev`
3. Login with: `admin / admin123`
4. Explore the system!

