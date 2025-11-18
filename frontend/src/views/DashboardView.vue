<template>
  <div>
    <!-- Header with gradient -->
    <div class="mb-8">
      <h1 class="text-3xl font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
        Dashboard Overview
      </h1>
      <p class="mt-2 text-sm text-gray-600">Welcome back! Here's your approval overview</p>
    </div>

    <!-- Stat Cards with Enhanced Design -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
      <!-- Total Approvals Card -->
      <div class="group bg-gradient-to-br from-indigo-500 to-indigo-700 overflow-hidden shadow-xl rounded-2xl transform hover:scale-105 transition-all duration-300 cursor-pointer">
        <div class="px-6 py-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-indigo-100 text-sm font-semibold uppercase tracking-wide">Total Approvals</p>
              <p class="text-white text-4xl font-bold mt-2">{{ stats.totalApprovals }}</p>
              <p class="text-indigo-200 text-xs mt-2">All time requests</p>
            </div>
            <div class="bg-white bg-opacity-20 rounded-full p-4">
              <svg xmlns="http://www.w3.org/2000/svg" class="h-10 w-10 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="h-1 bg-gradient-to-r from-indigo-400 to-indigo-200"></div>
      </div>

      <!-- Pending Approvals Card -->
      <div class="group bg-gradient-to-br from-amber-500 to-orange-600 overflow-hidden shadow-xl rounded-2xl transform hover:scale-105 transition-all duration-300 cursor-pointer">
        <div class="px-6 py-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-amber-100 text-sm font-semibold uppercase tracking-wide">Pending</p>
              <p class="text-white text-4xl font-bold mt-2">{{ stats.pendingApprovals }}</p>
              <p class="text-amber-200 text-xs mt-2">Awaiting action</p>
            </div>
            <div class="bg-white bg-opacity-20 rounded-full p-4 animate-pulse">
              <svg xmlns="http://www.w3.org/2000/svg" class="h-10 w-10 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="h-1 bg-gradient-to-r from-amber-400 to-amber-200"></div>
      </div>

      <!-- Completed Approvals Card -->
      <div class="group bg-gradient-to-br from-green-500 to-emerald-700 overflow-hidden shadow-xl rounded-2xl transform hover:scale-105 transition-all duration-300 cursor-pointer">
        <div class="px-6 py-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-green-100 text-sm font-semibold uppercase tracking-wide">Completed</p>
              <p class="text-white text-4xl font-bold mt-2">{{ stats.completedApprovals }}</p>
              <p class="text-green-200 text-xs mt-2">Successfully approved</p>
            </div>
            <div class="bg-white bg-opacity-20 rounded-full p-4">
              <svg xmlns="http://www.w3.org/2000/svg" class="h-10 w-10 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="h-1 bg-gradient-to-r from-green-400 to-green-200"></div>
      </div>
    </div>

    <!-- Recent Approvals Table with Enhanced Design -->
    <div class="bg-white shadow-xl overflow-hidden rounded-2xl border border-gray-200">
      <div class="px-6 py-5 border-b border-gray-200 bg-gradient-to-r from-gray-50 to-white">
        <div class="flex items-center justify-between">
          <div>
            <h3 class="text-xl font-bold text-gray-900">Recent Approvals</h3>
            <p class="mt-1 text-sm text-gray-600">Latest approval requests in the system</p>
          </div>
          <div class="flex items-center space-x-2">
            <button class="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors duration-200 text-sm font-medium">
              View All
            </button>
          </div>
        </div>
      </div>
      <div class="px-6 py-6">
        <div v-if="loading" class="text-center py-12">
          <div class="inline-block animate-spin rounded-full h-12 w-12 border-4 border-indigo-200 border-t-indigo-600"></div>
          <p class="mt-4 text-base text-gray-600 font-medium">Loading dashboard data...</p>
        </div>
        <div v-else-if="recentApprovals.length === 0" class="text-center py-16">
          <div class="inline-flex items-center justify-center w-20 h-20 bg-gray-100 rounded-full mb-4">
            <svg class="h-10 w-10 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
          </div>
          <p class="text-lg font-medium text-gray-900">No approval requests yet</p>
          <p class="mt-1 text-sm text-gray-500">Start by creating your first approval request</p>
        </div>
        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200">
            <thead class="bg-gray-50">
              <tr>
                <th scope="col" class="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">ID</th>
                <th scope="col" class="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">Title</th>
                <th scope="col" class="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">Status</th>
                <th scope="col" class="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">Created</th>
                <th scope="col" class="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">Actions</th>
              </tr>
            </thead>
            <tbody class="bg-white divide-y divide-gray-200">
              <tr v-for="approval in recentApprovals" :key="approval.id" class="hover:bg-gray-50 transition-colors duration-150">
                <td class="px-6 py-4 whitespace-nowrap">
                  <span class="text-sm font-bold text-indigo-600">#{{ approval.id }}</span>
                </td>
                <td class="px-6 py-4">
                  <div class="text-sm font-medium text-gray-900">{{ approval.title }}</div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span :class="getStatusClass(approval.status)" class="px-3 py-1 inline-flex text-xs leading-5 font-bold rounded-full shadow-sm">
                    {{ approval.status }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-600">
                  {{ formatDate(approval.createdAt) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm font-medium">
                  <button @click="viewApproval(approval)" class="px-4 py-2 bg-indigo-100 text-indigo-700 rounded-lg hover:bg-indigo-200 transition-colors duration-200 font-medium">
                    View Details
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'DashboardView',
  data() {
    return {
      stats: {
        totalApprovals: 0,
        pendingApprovals: 0,
        completedApprovals: 0,
        rejectedApprovals: 0,
        totalUsers: 0,
        totalTemplates: 0,
        totalApplications: 0
      },
      recentApprovals: [],
      loading: false,
      currentUserId: null
    }
  },
  mounted() {
    this.getUserId()
    this.loadDashboardData()
  },
  methods: {
    getUserId() {
      const userStr = localStorage.getItem('user')
      if (userStr) {
        try {
          const user = JSON.parse(userStr)
          this.currentUserId = user.id
        } catch (e) {
          console.error('Error parsing user data:', e)
          this.$router.push('/login')
        }
      } else {
        this.$router.push('/login')
      }
    },

    async loadDashboardData() {
      if (!this.currentUserId) {
        console.error('User ID not found')
        return
      }

      this.loading = true
      try {
        // Load dashboard stats
        const statsResponse = await api.getDashboardStats(this.currentUserId)
        if (statsResponse.data) {
          this.stats = statsResponse.data
        }

        // Load recent approvals
        const approvalsResponse = await api.getRecentApprovals(this.currentUserId, 5)
        if (approvalsResponse.data) {
          // Ensure it's an array
          this.recentApprovals = Array.isArray(approvalsResponse.data) ? approvalsResponse.data : []
        } else {
          this.recentApprovals = []
        }
      } catch (error) {
        console.error('Error loading dashboard data:', error)
        this.recentApprovals = []
        // Show user-friendly error message
        this.$store?.commit('showError', 'Failed to load dashboard data')
      } finally {
        this.loading = false
      }
    },
    getStatusClass(status) {
      switch(status?.toLowerCase()) {
        case 'approved':
          return 'bg-green-100 text-green-800';
        case 'rejected':
          return 'bg-red-100 text-red-800';
        case 'pending':
          return 'bg-yellow-100 text-yellow-800';
        default:
          return 'bg-gray-100 text-gray-800';
      }
    },
    formatDate(dateString) {
      if (!dateString) return 'N/A';
      try {
        const date = new Date(dateString);
        if (isNaN(date.getTime())) return 'Invalid date';
        return date.toLocaleDateString('id-ID', {
          year: 'numeric',
          month: 'short',
          day: 'numeric',
          hour: '2-digit',
          minute: '2-digit'
        });
      } catch (e) {
        console.error('Error formatting date:', e);
        return 'N/A';
      }
    },
    viewApproval(approval) {
      // Navigate to approval detail page
      this.$router.push({ name: 'approvals', params: { id: approval.id } })
    }
  }
}
</script>