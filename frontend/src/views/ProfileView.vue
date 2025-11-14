<template>
  <div class="max-w-4xl mx-auto px-4 py-8">
    <div class="mb-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-2">User Profile</h1>
      <p class="text-gray-600">Manage your personal information and preferences</p>
    </div>

    <div class="bg-white shadow rounded-lg p-6">
      <div class="flex items-center mb-6">
        <div class="h-16 w-16 rounded-full bg-indigo-500 flex items-center justify-center text-white text-xl font-bold mr-4">
          {{ userInitial }}
        </div>
        <div>
          <h2 class="text-xl font-semibold text-gray-800">{{ currentUser?.fullName || 'User' }}</h2>
          <p class="text-gray-600">{{ currentUser?.email || 'user@example.com' }}</p>
        </div>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div>
          <h3 class="text-lg font-medium text-gray-800 mb-4">Personal Information</h3>
          <div class="space-y-4">
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Full Name</label>
              <p class="text-gray-900">{{ currentUser?.fullName || 'N/A' }}</p>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Email</label>
              <p class="text-gray-900">{{ currentUser?.email || 'N/A' }}</p>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Username</label>
              <p class="text-gray-900">{{ currentUser?.username || 'N/A' }}</p>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Position</label>
              <p class="text-gray-900">{{ currentUser?.position || 'N/A' }}</p>
            </div>
            <div>
              <label class="block text-sm font-medium text-gray-700 mb-1">Department</label>
              <p class="text-gray-900">{{ currentUser?.department || 'N/A' }}</p>
            </div>
          </div>
        </div>

        <div>
          <h3 class="text-lg font-medium text-gray-800 mb-4">Security</h3>
          <div class="space-y-4">
            <button class="w-full bg-indigo-600 text-white py-2 px-4 rounded-md hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2">
              Change Password
            </button>
            <button class="w-full bg-gray-200 text-gray-800 py-2 px-4 rounded-md hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-gray-500 focus:ring-offset-2">
              Update Profile
            </button>
          </div>

          <h3 class="text-lg font-medium text-gray-800 mt-6 mb-4">Preferences</h3>
          <div class="space-y-4">
            <div class="flex items-center justify-between">
              <span class="text-gray-700">Email Notifications</span>
              <button class="relative inline-flex h-6 w-11 flex-shrink-0 cursor-pointer rounded-full border-2 border-transparent transition-colors duration-200 ease-in-out focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2 bg-indigo-600">
                <span class="sr-only">Toggle notifications</span>
                <span class="pointer-events-none inline-block h-5 w-5 transform rounded-full bg-white shadow ring-0 transition duration-200 ease-in-out translate-x-5"></span>
              </button>
            </div>
            <div class="flex items-center justify-between">
              <span class="text-gray-700">Dark Mode</span>
              <button class="relative inline-flex h-6 w-11 flex-shrink-0 cursor-pointer rounded-full border-2 border-transparent transition-colors duration-200 ease-in-out focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:ring-offset-2 bg-gray-200">
                <span class="sr-only">Toggle dark mode</span>
                <span class="pointer-events-none inline-block h-5 w-5 transform rounded-full bg-white shadow ring-0 transition duration-200 ease-in-out translate-x-0"></span>
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'ProfileView',
  data() {
    return {
      currentUser: null
    }
  },
  computed: {
    userInitial() {
      if (this.currentUser?.fullName) {
        return this.currentUser.fullName.charAt(0).toUpperCase()
      }
      return 'U'
    }
  },
  mounted() {
    this.loadUserData()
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
    }
  }
}
</script>