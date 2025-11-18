<template>
  <div class="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
    <!-- Login/Register View (No Sidebar) -->
    <div v-if="!isAuthenticated">
      <router-view></router-view>
    </div>

    <!-- Main App Layout with Sidebar -->
    <div v-else class="flex h-screen overflow-hidden">
      <!-- Sidebar -->
      <aside
        :class="[
          'bg-white shadow-xl transition-all duration-300 ease-in-out flex flex-col',
          sidebarOpen ? 'w-64' : 'w-20'
        ]"
      >
        <!-- Logo Section -->
        <div class="h-16 flex items-center justify-between px-4 border-b border-gray-200">
          <div class="flex items-center space-x-3 overflow-hidden">
            <div class="h-10 w-10 bg-gradient-to-br from-indigo-500 to-purple-600 rounded-lg flex items-center justify-center shadow-lg flex-shrink-0">
              <svg class="h-6 w-6 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
              </svg>
            </div>
            <div v-if="sidebarOpen" class="transition-opacity duration-300">
              <h1 class="text-lg font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent whitespace-nowrap">
                Matrix Authority
              </h1>
              <p class="text-xs text-gray-500">BPM System</p>
            </div>
          </div>
          <button
            @click="sidebarOpen = !sidebarOpen"
            class="p-2 rounded-lg hover:bg-gray-100 transition-colors duration-200 flex-shrink-0"
          >
            <svg class="h-5 w-5 text-gray-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" :d="sidebarOpen ? 'M11 19l-7-7 7-7m8 14l-7-7 7-7' : 'M13 5l7 7-7 7M5 5l7 7-7 7'" />
            </svg>
          </button>
        </div>

        <!-- Navigation Menu -->
        <nav class="flex-1 overflow-y-auto py-4 px-2 space-y-1">
          <!-- Main Section -->
          <div class="mb-6">
            <p v-if="sidebarOpen" class="px-4 py-2 text-xs font-semibold text-gray-400 uppercase tracking-wider">
              Main
            </p>

            <router-link
              to="/"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Dashboard</span>
            </router-link>

            <router-link
              to="/my-tasks"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group relative"
              :class="isActive('/my-tasks') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">My Tasks</span>
              <span v-if="taskCount > 0" :class="[
                'absolute flex items-center justify-center text-xs font-bold rounded-full animate-pulse',
                sidebarOpen ? 'right-4 px-2 py-0.5' : 'top-2 right-2 h-4 w-4',
                isActive('/my-tasks') ? 'bg-white text-indigo-600' : 'bg-red-500 text-white'
              ]">
                {{ taskCount > 99 ? '99+' : taskCount }}
              </span>
            </router-link>

            <router-link
              to="/approval-history"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/approval-history') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">History</span>
            </router-link>
          </div>

          <!-- Management Section -->
          <div class="mb-6">
            <p v-if="sidebarOpen" class="px-4 py-2 text-xs font-semibold text-gray-400 uppercase tracking-wider">
              Management
            </p>
            <div v-else class="border-t border-gray-200 my-2"></div>

            <router-link
              to="/approvals"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/approvals') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Approvals</span>
            </router-link>

            <router-link
              to="/templates"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/templates') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 5a1 1 0 011-1h14a1 1 0 011 1v2a1 1 0 01-1 1H5a1 1 0 01-1-1V5zM4 13a1 1 0 011-1h6a1 1 0 011 1v6a1 1 0 01-1 1H5a1 1 0 01-1-1v-6zM16 13a1 1 0 011-1h2a1 1 0 011 1v6a1 1 0 01-1 1h-2a1 1 0 01-1-1v-6z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Templates</span>
            </router-link>

            <router-link
              to="/workflow-rules"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/workflow-rules') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 10V3L4 14h7v7l9-11h-7z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Workflow Rules</span>
            </router-link>
          </div>

          <!-- System Section -->
          <div>
            <p v-if="sidebarOpen" class="px-4 py-2 text-xs font-semibold text-gray-400 uppercase tracking-wider">
              System
            </p>
            <div v-else class="border-t border-gray-200 my-2"></div>

            <router-link
              to="/users"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/users') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Users</span>
            </router-link>

            <router-link
              to="/roles"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/roles') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H4a1 1 0 01-1-1v-2.586a1 1 0 01.293-.707l5.964-5.964A6 6 0 1121 9z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Roles</span>
            </router-link>

            <router-link
              to="/groups"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/groups') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Groups</span>
            </router-link>

            <router-link
              to="/applications"
              class="flex items-center px-4 py-3 rounded-lg transition-all duration-200 group"
              :class="isActive('/applications') ? 'bg-gradient-to-r from-indigo-500 to-purple-600 text-white shadow-md' : 'text-gray-700 hover:bg-gray-100'"
            >
              <svg class="h-5 w-5 flex-shrink-0" :class="sidebarOpen ? 'mr-3' : ''" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
              </svg>
              <span v-if="sidebarOpen" class="font-medium">Applications</span>
            </router-link>
          </div>
        </nav>

        <!-- User Profile Section -->
        <div class="border-t border-gray-200 p-4">
          <div class="relative">
            <button
              @click="showUserMenu = !showUserMenu"
              class="flex items-center w-full px-3 py-2 rounded-lg hover:bg-gray-100 transition-colors duration-200"
            >
              <div class="h-10 w-10 rounded-full bg-gradient-to-br from-indigo-500 to-purple-600 flex items-center justify-center text-white font-bold shadow-md flex-shrink-0">
                {{ userInitial }}
              </div>
              <div v-if="sidebarOpen" class="ml-3 text-left flex-1 overflow-hidden">
                <p class="text-sm font-medium text-gray-900 truncate">{{ currentUser?.fullName || 'User' }}</p>
                <p class="text-xs text-gray-500 truncate">{{ currentUser?.position || 'Position' }}</p>
              </div>
              <svg v-if="sidebarOpen" class="h-5 w-5 text-gray-400 flex-shrink-0" fill="currentColor" viewBox="0 0 20 20">
                <path fill-rule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clip-rule="evenodd" />
              </svg>
            </button>

            <!-- User Menu Dropdown -->
            <div
              v-if="showUserMenu"
              @click="showUserMenu = false"
              class="absolute bottom-full left-0 right-0 mb-2 rounded-xl shadow-2xl bg-white ring-1 ring-black ring-opacity-5 overflow-hidden"
            >
              <div class="px-4 py-3 bg-gradient-to-r from-indigo-500 to-purple-600">
                <p class="text-sm font-semibold text-white truncate">{{ currentUser?.fullName || 'User' }}</p>
                <p class="text-xs text-indigo-100 truncate">{{ currentUser?.email || 'user@example.com' }}</p>
                <p class="text-xs text-indigo-200 mt-1 truncate">{{ currentUser?.department || 'Department' }}</p>
              </div>
              <div class="py-1">
                <router-link to="/profile" class="group flex items-center px-4 py-3 text-sm text-gray-700 hover:bg-gray-100 transition-colors duration-150">
                  <svg class="mr-3 h-5 w-5 text-gray-400 group-hover:text-indigo-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                  </svg>
                  Profile
                </router-link>
                <router-link to="/settings" class="group flex items-center px-4 py-3 text-sm text-gray-700 hover:bg-gray-100 transition-colors duration-150">
                  <svg class="mr-3 h-5 w-5 text-gray-400 group-hover:text-indigo-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z" />
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                  </svg>
                  Settings
                </router-link>
                <router-link to="/documentation" class="group flex items-center px-4 py-3 text-sm text-gray-700 hover:bg-gray-100 transition-colors duration-150">
                  <svg class="mr-3 h-5 w-5 text-gray-400 group-hover:text-indigo-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                  </svg>
                  Documentation
                </router-link>
                <div class="border-t border-gray-200"></div>
                <button
                  @click="handleLogout"
                  class="group flex items-center w-full px-4 py-3 text-sm text-red-700 hover:bg-red-50 transition-colors duration-150"
                >
                  <svg class="mr-3 h-5 w-5 text-red-500 group-hover:text-red-700" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
                  </svg>
                  Sign out
                </button>
              </div>
            </div>
          </div>
        </div>
      </aside>

      <!-- Main Content Area -->
      <div class="flex-1 flex flex-col overflow-hidden">
        <!-- Top Bar -->
        <header class="h-16 bg-white shadow-sm border-b border-gray-200 flex items-center justify-between px-6">
          <div>
            <h2 class="text-xl font-semibold text-gray-800">{{ pageTitle }}</h2>
            <p class="text-sm text-gray-500">{{ pageSubtitle }}</p>
          </div>

          <!-- Notifications -->
          <div class="flex items-center space-x-4">
            <button class="relative p-2 bg-gray-100 rounded-lg text-gray-600 hover:bg-gray-200 hover:text-gray-900 focus:outline-none transition-colors duration-200">
              <span class="sr-only">View notifications</span>
              <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
              </svg>
              <span class="absolute top-1 right-1 block h-2 w-2 rounded-full bg-red-500 ring-2 ring-white"></span>
            </button>
          </div>
        </header>

        <!-- Page Content -->
        <main class="flex-1 overflow-y-auto bg-gradient-to-br from-gray-50 to-gray-100 p-6">
          <router-view></router-view>
        </main>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'App',
  data() {
    return {
      showUserMenu: false,
      currentUser: null,
      taskCount: 0,
      sidebarOpen: true
    }
  },
  computed: {
    isAuthenticated() {
      return !!localStorage.getItem('token')
    },
    userInitial() {
      if (this.currentUser?.fullName) {
        return this.currentUser.fullName.charAt(0).toUpperCase()
      }
      return 'U'
    },
    pageTitle() {
      const titles = {
        '/': 'Dashboard',
        '/my-tasks': 'My Tasks',
        '/approval-history': 'Approval History',
        '/approvals': 'Approvals',
        '/templates': 'Templates',
        '/workflow-rules': 'Workflow Rules',
        '/users': 'Users',
        '/roles': 'Roles',
        '/groups': 'Groups',
        '/applications': 'Applications',
        '/documentation': 'Documentation',
        '/profile': 'Profile',
        '/settings': 'Settings'
      }
      return titles[this.$route.path] || 'Matrix Authority'
    },
    pageSubtitle() {
      const subtitles = {
        '/': 'Welcome to your workspace',
        '/my-tasks': 'Manage your pending approvals',
        '/approval-history': 'View past approvals and decisions',
        '/approvals': 'All approval requests',
        '/templates': 'Manage approval templates',
        '/workflow-rules': 'Configure workflow automation',
        '/users': 'User management',
        '/roles': 'Role management',
        '/groups': 'Group management',
        '/applications': 'Integrated applications',
        '/documentation': 'System documentation and guides',
        '/profile': 'Manage your profile',
        '/settings': 'System settings'
      }
      return subtitles[this.$route.path] || ''
    }
  },
  mounted() {
    this.loadUserData()
    this.loadTaskCount()
    // Listen for storage changes (logout from another tab)
    window.addEventListener('storage', this.handleStorageChange)
    // Refresh task count every 30 seconds
    this.taskCountInterval = setInterval(() => {
      this.loadTaskCount()
    }, 30000)
    // Load sidebar state from localStorage
    const savedSidebarState = localStorage.getItem('sidebarOpen')
    if (savedSidebarState !== null) {
      this.sidebarOpen = savedSidebarState === 'true'
    }
  },
  beforeUnmount() {
    window.removeEventListener('storage', this.handleStorageChange)
    if (this.taskCountInterval) {
      clearInterval(this.taskCountInterval)
    }
  },
  methods: {
    loadUserData() {
      const userStr = localStorage.getItem('user')
      if (userStr) {
        try {
          this.currentUser = JSON.parse(userStr)
        } catch (e) {
          console.error('Error parsing user data:', e)
        }
      }
    },
    async loadTaskCount() {
      if (!this.isAuthenticated || !this.currentUser) return

      try {
        const response = await fetch(`${process.env.VUE_APP_API_URL || 'http://localhost:8080/api'}/Bpm/tasks?userId=${this.currentUser.id}`, {
          headers: {
            'Authorization': `Bearer ${localStorage.getItem('token')}`
          }
        })
        if (response.ok) {
          const data = await response.json()
          if (data.success && data.data) {
            this.taskCount = data.data.length
          }
        }
      } catch (error) {
        console.error('Error loading task count:', error)
      }
    },
    handleLogout() {
      // Clear auth data
      localStorage.removeItem('token')
      localStorage.removeItem('user')
      localStorage.removeItem('rememberMe')

      // Redirect to login
      this.$router.push('/login')
    },
    handleStorageChange(event) {
      if (event.key === 'token' && !event.newValue) {
        // Token was removed, redirect to login
        this.$router.push('/login')
      }
    },
    isActive(path) {
      return this.$route.path === path
    }
  },
  watch: {
    '$route'() {
      // Reload user data when route changes (in case it was updated)
      this.loadUserData()
      this.loadTaskCount()
      // Close user menu when navigating
      this.showUserMenu = false
    },
    sidebarOpen(newValue) {
      // Save sidebar state to localStorage
      localStorage.setItem('sidebarOpen', newValue.toString())
    }
  }
};
</script>

<style>
@import 'tailwindcss/base';
@import 'tailwindcss/components';
@import 'tailwindcss/utilities';

#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}
</style>