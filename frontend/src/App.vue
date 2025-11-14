<template>
  <div class="min-h-screen bg-gray-50">
    <!-- Header - Only show if authenticated -->
    <header v-if="isAuthenticated" class="bg-white shadow">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between h-16">
          <div class="flex">
            <div class="flex-shrink-0 flex items-center">
              <h1 class="text-xl font-bold text-indigo-600">Matrix Authority</h1>
            </div>
            <nav class="ml-6 flex space-x-8">
              <router-link
                to="/"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Dashboard
              </router-link>
              <router-link
                to="/my-tasks"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                My Tasks
              </router-link>
              <router-link
                to="/approval-history"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                History
              </router-link>
              <router-link
                to="/templates"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Templates
              </router-link>
              <router-link
                to="/users"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Users
              </router-link>
              <router-link
                to="/applications"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Applications
              </router-link>
              <router-link
                to="/workflow-rules"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Workflow Rules
              </router-link>
              <router-link
                to="/roles"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Roles
              </router-link>
              <router-link
                to="/groups"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Groups
              </router-link>
              <router-link
                to="/documentation"
                class="border-transparent text-gray-500 hover:bg-gray-50 hover:border-gray-300 hover:text-gray-700 inline-flex items-center px-1 pt-1 border-b-2 text-sm font-medium"
              >
                Documentation
              </router-link>
            </nav>
          </div>
          <div class="flex items-center">
            <div class="ml-3 relative">
              <div class="flex items-center space-x-4">
                <button class="bg-gray-200 rounded-full p-1 text-gray-400 hover:text-gray-500 focus:outline-none">
                  <span class="sr-only">View notifications</span>
                  <svg class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
                  </svg>
                </button>

                <!-- User Menu -->
                <div class="ml-3 relative">
                  <button
                    @click="showUserMenu = !showUserMenu"
                    class="max-w-xs flex items-center text-sm rounded-full focus:outline-none"
                  >
                    <span class="sr-only">Open user menu</span>
                    <div class="h-8 w-8 rounded-full bg-indigo-500 flex items-center justify-center text-white">
                      {{ userInitial }}
                    </div>
                    <span class="ml-2 text-sm text-gray-700">{{ currentUser?.fullName || 'User' }}</span>
                    <svg class="ml-1 h-5 w-5 text-gray-400" fill="currentColor" viewBox="0 0 20 20">
                      <path fill-rule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clip-rule="evenodd" />
                    </svg>
                  </button>

                  <!-- Dropdown Menu -->
                  <div
                    v-if="showUserMenu"
                    @click="showUserMenu = false"
                    class="origin-top-right absolute right-0 mt-2 w-48 rounded-md shadow-lg py-1 bg-white ring-1 ring-black ring-opacity-5 z-50"
                  >
                    <div class="px-4 py-2 text-xs text-gray-500 border-b">
                      {{ currentUser?.email || 'user@example.com' }}
                    </div>
                    <a href="#" class="block px-4 py-2 text-sm text-gray-700 hover:bg-gray-100">
                      Profile
                    </a>
                    <a href="#" class="block px-4 py-2 text-sm text-gray-700 hover:bg-gray-100">
                      Settings
                    </a>
                    <router-link to="/documentation" class="block px-4 py-2 text-sm text-gray-700 hover:bg-gray-100">
                      Documentation
                    </router-link>
                    <button
                      @click="handleLogout"
                      class="block w-full text-left px-4 py-2 text-sm text-red-700 hover:bg-gray-100"
                    >
                      Sign out
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </header>

    <!-- Main Content -->
    <main :class="{ 'py-6': isAuthenticated }">
      <div :class="isAuthenticated ? 'max-w-7xl mx-auto sm:px-6 lg:px-8' : ''">
        <router-view></router-view>
      </div>
    </main>

    <!-- Footer - Only show if authenticated -->
    <footer v-if="isAuthenticated" class="bg-white mt-10">
      <div class="max-w-7xl mx-auto py-6 px-4 sm:px-6 lg:px-8">
        <p class="text-center text-sm text-gray-500">&copy; {{ new Date().getFullYear() }} Matrix Authority</p>
      </div>
    </footer>
  </div>
</template>

<script>
export default {
  name: 'App',
  data() {
    return {
      showUserMenu: false,
      currentUser: null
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
    }
  },
  mounted() {
    this.loadUserData()
    // Listen for storage changes (logout from another tab)
    window.addEventListener('storage', this.handleStorageChange)
  },
  beforeUnmount() {
    window.removeEventListener('storage', this.handleStorageChange)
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
    }
  },
  watch: {
    '$route'() {
      // Reload user data when route changes (in case it was updated)
      this.loadUserData()
      // Close user menu when navigating
      this.showUserMenu = false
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