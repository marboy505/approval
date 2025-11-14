import { createRouter, createWebHistory } from 'vue-router'
import DashboardView from '../views/DashboardView.vue'
import ApprovalsView from '../views/ApprovalsView.vue'
import TemplatesView from '../views/TemplatesView.vue'
import UsersView from '../views/UsersView.vue'
import ApplicationsView from '../views/ApplicationsView.vue'
import LoginView from '../views/LoginView.vue'
import RegisterView from '../views/RegisterView.vue'
import MyTasksView from '../views/MyTasksView.vue'
import ApprovalHistoryView from '../views/ApprovalHistoryView.vue'
import WorkflowRulesView from '../views/WorkflowRulesView.vue'
import RolesView from '../views/RolesView.vue'
import GroupsView from '../views/GroupsView.vue'
import DocumentationView from '../views/DocumentationView.vue'
import ProfileView from '../views/ProfileView.vue'
import SettingsView from '../views/SettingsView.vue'

const routes = [
  {
    path: '/login',
    name: 'login',
    component: LoginView,
    meta: { requiresAuth: false }
  },
  {
    path: '/register',
    name: 'register',
    component: RegisterView,
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    name: 'dashboard',
    component: DashboardView,
    meta: { requiresAuth: true }
  },
  {
    path: '/approvals',
    name: 'approvals',
    component: ApprovalsView,
    meta: { requiresAuth: true }
  },
  {
    path: '/my-tasks',
    name: 'my-tasks',
    component: MyTasksView,
    meta: { requiresAuth: true }
  },
  {
    path: '/approval-history',
    name: 'approval-history',
    component: ApprovalHistoryView,
    meta: { requiresAuth: true }
  },
  {
    path: '/templates',
    name: 'templates',
    component: TemplatesView,
    meta: { requiresAuth: true }
  },
  {
    path: '/users',
    name: 'users',
    component: UsersView,
    meta: { requiresAuth: true }
  },
  {
    path: '/applications',
    name: 'applications',
    component: ApplicationsView,
    meta: { requiresAuth: true }
  },
  {
    path: '/workflow-rules',
    name: 'workflow-rules',
    component: WorkflowRulesView,
    meta: { requiresAuth: true }
  },
  {
    path: '/roles',
    name: 'roles',
    component: RolesView,
    meta: { requiresAuth: true }
  },
  {
    path: '/groups',
    name: 'groups',
    component: GroupsView,
    meta: { requiresAuth: true }
  },
  {
    path: '/documentation',
    name: 'documentation',
    component: DocumentationView,
    meta: { requiresAuth: true }
  },
  {
    path: '/profile',
    name: 'profile',
    component: ProfileView,
    meta: { requiresAuth: true }
  },
  {
    path: '/settings',
    name: 'settings',
    component: SettingsView,
    meta: { requiresAuth: true }
  }
]

const router = createRouter({
  history: createWebHistory(process.env.BASE_URL),
  routes
})

// Navigation Guard - Check authentication before each route
router.beforeEach((to, from, next) => {
  const isAuthenticated = !!localStorage.getItem('token')
  const requiresAuth = to.matched.some(record => record.meta.requiresAuth !== false)

  if (requiresAuth && !isAuthenticated) {
    // Redirect to login if not authenticated
    next({ name: 'login', query: { redirect: to.fullPath } })
  } else if (to.name === 'login' && isAuthenticated) {
    // Redirect to dashboard if already logged in
    next({ name: 'dashboard' })
  } else {
    next()
  }
})

export default router