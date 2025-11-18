<template>
  <v-container fluid class="pa-6">
    <!-- Enhanced Header with Gradient -->
    <v-row class="mb-6">
      <v-col cols="12">
        <div class="d-flex align-center mb-4">
          <div class="mr-4 pa-3 rounded-lg" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);">
            <v-icon size="32" color="white">mdi-clipboard-check-multiple</v-icon>
          </div>
          <div>
            <h1 class="text-h3 font-weight-bold mb-1" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); -webkit-background-clip: text; -webkit-text-fill-color: transparent;">
              My Tasks
            </h1>
            <p class="text-subtitle-1 text-grey-darken-1">Review and take action on pending approval requests</p>
          </div>
        </div>

        <!-- Stats Cards -->
        <v-row>
          <v-col cols="12" md="3">
            <v-card class="pa-4 rounded-xl" color="deep-purple-lighten-5" elevation="0">
              <div class="d-flex align-center">
                <v-avatar size="48" color="deep-purple" class="mr-3">
                  <v-icon color="white">mdi-clock-outline</v-icon>
                </v-avatar>
                <div>
                  <div class="text-h4 font-weight-bold">{{ tasks.length }}</div>
                  <div class="text-caption text-grey-darken-1">Pending Tasks</div>
                </div>
              </div>
            </v-card>
          </v-col>
          <v-col cols="12" md="3">
            <v-card class="pa-4 rounded-xl" color="amber-lighten-5" elevation="0">
              <div class="d-flex align-center">
                <v-avatar size="48" color="amber-darken-2" class="mr-3">
                  <v-icon color="white">mdi-alert-circle</v-icon>
                </v-avatar>
                <div>
                  <div class="text-h4 font-weight-bold">{{ urgentTasks }}</div>
                  <div class="text-caption text-grey-darken-1">Urgent</div>
                </div>
              </div>
            </v-card>
          </v-col>
          <v-col cols="12" md="3">
            <v-card class="pa-4 rounded-xl" color="blue-lighten-5" elevation="0">
              <div class="d-flex align-center">
                <v-avatar size="48" color="blue" class="mr-3">
                  <v-icon color="white">mdi-calendar-today</v-icon>
                </v-avatar>
                <div>
                  <div class="text-h4 font-weight-bold">{{ todayTasks }}</div>
                  <div class="text-caption text-grey-darken-1">Due Today</div>
                </div>
              </div>
            </v-card>
          </v-col>
          <v-col cols="12" md="3">
            <v-card class="pa-4 rounded-xl" color="green-lighten-5" elevation="0">
              <div class="d-flex align-center">
                <v-avatar size="48" color="green" class="mr-3">
                  <v-icon color="white">mdi-check-circle</v-icon>
                </v-avatar>
                <div>
                  <div class="text-h4 font-weight-bold">{{ completedToday }}</div>
                  <div class="text-caption text-grey-darken-1">Completed Today</div>
                </div>
              </div>
            </v-card>
          </v-col>
        </v-row>
      </v-col>
    </v-row>

    <!-- Enhanced Tasks Table -->
    <v-row>
      <v-col cols="12">
        <v-card class="rounded-xl" elevation="2">
          <v-card-title class="pa-6 bg-gradient-to-r" style="background: linear-gradient(to right, rgba(102, 126, 234, 0.1), rgba(118, 75, 162, 0.1));">
            <v-row align="center">
              <v-col cols="12" md="6">
                <v-text-field
                  v-model="search"
                  prepend-inner-icon="mdi-magnify"
                  label="Search tasks..."
                  variant="outlined"
                  density="comfortable"
                  hide-details
                  clearable
                  class="rounded-lg"
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="text-right">
                <v-btn
                  color="deep-purple"
                  variant="flat"
                  prepend-icon="mdi-refresh"
                  class="mr-2 rounded-lg"
                  @click="loadTasks"
                >
                  Refresh
                </v-btn>
                <v-chip
                  color="deep-purple"
                  variant="flat"
                  size="large"
                  class="px-4"
                >
                  <v-icon start>mdi-clock-outline</v-icon>
                  {{ tasks.length }} Pending
                </v-chip>
              </v-col>
            </v-row>
          </v-card-title>

          <v-data-table
            :headers="headers"
            :items="tasks"
            :search="search"
            :loading="loading"
            class="elevation-1"
          >
            <template v-slot:[`item.request.title`]="{ item }">
              <div class="py-2" v-if="item && item.request">
                <div class="font-weight-bold text-h6 mb-1">{{ item.request.title || 'N/A' }}</div>
                <v-chip size="x-small" variant="outlined" color="grey">
                  <v-icon start size="x-small">mdi-identifier</v-icon>
                  {{ item.request.requestId || 'N/A' }}
                </v-chip>
              </div>
              <div v-else class="text-grey">No data</div>
            </template>

            <template v-slot:[`item.request.application.name`]="{ item }">
              <v-chip v-if="item && item.request && item.request.application" size="small" color="indigo" variant="flat" class="font-weight-medium">
                <v-icon start>mdi-application</v-icon>
                {{ item.request.application.name }}
              </v-chip>
              <span v-else class="text-grey">N/A</span>
            </template>

            <template v-slot:[`item.request.requester.fullName`]="{ item }">
              <div v-if="item && item.request && item.request.requester" class="d-flex align-center">
                <v-avatar size="32" color="deep-purple" class="mr-2">
                  <span class="text-white text-caption font-weight-bold">
                    {{ item.request.requester.fullName ? item.request.requester.fullName.charAt(0) : '?' }}
                  </span>
                </v-avatar>
                <div>
                  <div class="font-weight-medium">{{ item.request.requester.fullName || 'Unknown' }}</div>
                  <div class="text-caption text-grey">{{ item.request.requester.department || 'N/A' }}</div>
                </div>
              </div>
              <span v-else class="text-grey">N/A</span>
            </template>

            <template v-slot:[`item.assignedTo`]="{ item }">
              <div v-if="item">
                <!-- Direct User Assignment -->
                <div v-if="item.assignedApprover" class="d-flex align-center">
                  <v-avatar size="32" color="blue" class="mr-2">
                    <span class="text-white text-caption font-weight-bold">
                      {{ item.assignedApprover.fullName ? item.assignedApprover.fullName.charAt(0) : '?' }}
                    </span>
                  </v-avatar>
                  <div>
                    <div class="font-weight-medium">{{ item.assignedApprover.fullName }}</div>
                    <div class="text-caption text-grey">{{ item.assignedApprover.position || 'N/A' }}</div>
                  </div>
                </div>
                <!-- Role/Group Assignment -->
                <div v-else-if="item.approverRole" class="d-flex align-center">
                  <v-avatar size="32" color="orange" class="mr-2">
                    <v-icon color="white" size="small">mdi-account-group</v-icon>
                  </v-avatar>
                  <div>
                    <v-chip size="small" color="orange" variant="flat">
                      {{ formatRoleCode(item.approverRole) }}
                    </v-chip>
                    <div class="text-caption text-grey mt-1">Role/Group</div>
                  </div>
                </div>
                <!-- Parallel Step Info -->
                <div v-if="item.isParallelStep" class="mt-1">
                  <v-chip size="x-small" color="purple" variant="outlined">
                    <v-icon start size="x-small">mdi-source-fork</v-icon>
                    Parallel: {{ item.parallelLogic }}
                  </v-chip>
                </div>
              </div>
              <span v-else class="text-grey">N/A</span>
            </template>

            <template v-slot:[`item.stepNumber`]="{ item }">
              <v-chip v-if="item && item.stepNumber" size="small" color="amber-darken-2" variant="flat">
                <v-icon start>mdi-numeric-{{ item.stepNumber }}-circle</v-icon>
                Step {{ item.stepNumber }}
              </v-chip>
              <span v-else class="text-grey">N/A</span>
            </template>

            <template v-slot:[`item.createdAt`]="{ item }">
              <div v-if="item && item.createdAt" class="d-flex align-center">
                <v-icon size="small" color="grey" class="mr-1">mdi-calendar</v-icon>
                <span class="text-caption">{{ formatDate(item.createdAt) }}</span>
              </div>
              <span v-else class="text-grey">N/A</span>
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <div v-if="item" class="d-flex gap-2">
                <v-btn
                  color="success"
                  size="small"
                  variant="flat"
                  class="rounded-lg px-4"
                  @click="openApproveDialog(item)"
                >
                  <v-icon start>mdi-check-circle</v-icon>
                  Approve
                </v-btn>
                <v-btn
                  color="error"
                  size="small"
                  variant="outlined"
                  class="rounded-lg px-4"
                  @click="openRejectDialog(item)"
                >
                  <v-icon start>mdi-close-circle</v-icon>
                  Reject
                </v-btn>
              </div>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>

    <!-- Enhanced Approve Dialog -->
    <v-dialog v-model="approveDialog" max-width="600" persistent>
      <v-card class="rounded-xl">
        <v-card-title class="pa-6" style="background: linear-gradient(135deg, #4caf50 0%, #66bb6a 100%);">
          <div class="d-flex align-center">
            <v-avatar size="48" color="white" class="mr-3">
              <v-icon size="32" color="success">mdi-check-circle</v-icon>
            </v-avatar>
            <div>
              <div class="text-h5 font-weight-bold text-white">Approve Request</div>
              <div class="text-caption text-green-lighten-5">Grant approval for this request</div>
            </div>
          </div>
        </v-card-title>

        <v-card-text class="pa-6">
          <!-- Request Details -->
          <v-alert
            v-if="selectedTask && selectedTask.request"
            color="green-lighten-5"
            border="start"
            border-color="success"
            class="mb-4"
          >
            <div class="text-body-2 mb-2">
              <strong>{{ selectedTask.request.title || 'No title' }}</strong>
            </div>
            <div class="text-caption text-grey-darken-2">
              Request ID: {{ selectedTask.request.requestId || 'N/A' }}
            </div>
          </v-alert>

          <p class="text-body-1 mb-4">
            Are you sure you want to <strong class="text-success">approve</strong> this request?
            This action will move the approval to the next step.
          </p>

          <v-textarea
            v-model="comment"
            label="Comment (Optional)"
            rows="4"
            variant="outlined"
            placeholder="Add any comments or notes..."
            class="rounded-lg"
            counter
            maxlength="500"
          ></v-textarea>
        </v-card-text>

        <v-divider></v-divider>

        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn
            variant="outlined"
            color="grey"
            class="rounded-lg px-6"
            @click="closeDialogs"
          >
            <v-icon start>mdi-close</v-icon>
            Cancel
          </v-btn>
          <v-btn
            variant="flat"
            color="success"
            class="rounded-lg px-6"
            @click="submitDecision('APPROVE')"
            :loading="loading"
          >
            <v-icon start>mdi-check-circle</v-icon>
            Approve Request
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Enhanced Reject Dialog -->
    <v-dialog v-model="rejectDialog" max-width="600" persistent>
      <v-card class="rounded-xl">
        <v-card-title class="pa-6" style="background: linear-gradient(135deg, #f44336 0%, #ef5350 100%);">
          <div class="d-flex align-center">
            <v-avatar size="48" color="white" class="mr-3">
              <v-icon size="32" color="error">mdi-close-circle</v-icon>
            </v-avatar>
            <div>
              <div class="text-h5 font-weight-bold text-white">Reject Request</div>
              <div class="text-caption text-red-lighten-5">Decline this approval request</div>
            </div>
          </div>
        </v-card-title>

        <v-card-text class="pa-6">
          <!-- Request Details -->
          <v-alert
            v-if="selectedTask && selectedTask.request"
            color="red-lighten-5"
            border="start"
            border-color="error"
            class="mb-4"
          >
            <div class="text-body-2 mb-2">
              <strong>{{ selectedTask.request.title || 'No title' }}</strong>
            </div>
            <div class="text-caption text-grey-darken-2">
              Request ID: {{ selectedTask.request.requestId || 'N/A' }}
            </div>
          </v-alert>

          <p class="text-body-1 mb-4">
            Are you sure you want to <strong class="text-error">reject</strong> this request?
            This action cannot be undone.
          </p>

          <v-textarea
            v-model="comment"
            label="Reason for Rejection *"
            rows="4"
            variant="outlined"
            placeholder="Please provide a detailed reason for rejecting this request..."
            class="rounded-lg"
            :rules="[v => !!v || 'Reason is required']"
            counter
            maxlength="500"
            required
          ></v-textarea>
        </v-card-text>

        <v-divider></v-divider>

        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn
            variant="outlined"
            color="grey"
            class="rounded-lg px-6"
            @click="closeDialogs"
          >
            <v-icon start>mdi-close</v-icon>
            Cancel
          </v-btn>
          <v-btn
            variant="flat"
            color="error"
            class="rounded-lg px-6"
            @click="submitDecision('REJECT')"
            :loading="loading"
            :disabled="!comment || comment.trim() === ''"
          >
            <v-icon start>mdi-close-circle</v-icon>
            Reject Request
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Snackbar -->
    <v-snackbar v-model="snackbar" :color="snackbarColor">
      {{ snackbarMessage }}
      <template v-slot:actions>
        <v-btn color="white" variant="text" @click="snackbar = false">
          Close
        </v-btn>
      </template>
    </v-snackbar>
  </v-container>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'MyTasksView',
  data() {
    return {
      search: '',
      loading: false,
      tasks: [],
      headers: [
        { title: 'Request', key: 'request.title', width: '20%' },
        { title: 'Application', key: 'request.application.name', width: '12%' },
        { title: 'Requester', key: 'request.requester.fullName', width: '15%' },
        { title: 'Assigned To', key: 'assignedTo', width: '15%' },
        { title: 'Step', key: 'stepNumber', width: '8%', align: 'center' },
        { title: 'Created', key: 'createdAt', width: '12%' },
        { title: 'Actions', key: 'actions', sortable: false, width: '18%', align: 'center' }
      ],
      approveDialog: false,
      rejectDialog: false,
      selectedTask: null,
      comment: '',
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success',
      currentUserId: null
    }
  },
  computed: {
    urgentTasks() {
      // Count tasks created more than 3 days ago
      if (!Array.isArray(this.tasks)) return 0
      try {
        const threeDaysAgo = new Date()
        threeDaysAgo.setDate(threeDaysAgo.getDate() - 3)
        return this.tasks.filter(task => task && task.createdAt && new Date(task.createdAt) < threeDaysAgo).length
      } catch (e) {
        console.error('Error calculating urgent tasks:', e)
        return 0
      }
    },
    todayTasks() {
      // Count tasks created today
      if (!Array.isArray(this.tasks)) return 0
      try {
        const today = new Date().toDateString()
        return this.tasks.filter(task => task && task.createdAt && new Date(task.createdAt).toDateString() === today).length
      } catch (e) {
        console.error('Error calculating today tasks:', e)
        return 0
      }
    },
    completedToday() {
      // This would come from API in real scenario, hardcoded for now
      return 0
    }
  },
  mounted() {
    this.getUserId()
    this.loadTasks()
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

    async loadTasks() {
      if (!this.currentUserId) {
        this.showSnackbar('User not logged in', 'error')
        return
      }

      this.loading = true
      try {
        const response = await api.getMyTasks(this.currentUserId)
        if (response.data.success) {
          // Ensure tasks is always an array
          this.tasks = Array.isArray(response.data.data) ? response.data.data : []
          console.log('Loaded tasks:', this.tasks)
        } else {
          this.tasks = []
          this.showSnackbar(response.data.message || 'Failed to load tasks', 'error')
        }
      } catch (error) {
        console.error('Error loading tasks:', error)
        this.tasks = []
        this.showSnackbar('Error loading tasks: ' + (error.message || 'Unknown error'), 'error')
      } finally {
        this.loading = false
      }
    },

    formatDate(dateString) {
      if (!dateString) return 'N/A'
      try {
        const date = new Date(dateString)
        if (isNaN(date.getTime())) return 'Invalid date'
        return date.toLocaleDateString() + ' ' + date.toLocaleTimeString()
      } catch (e) {
        console.error('Error formatting date:', e)
        return 'N/A'
      }
    },

    formatRoleCode(roleCode) {
      if (!roleCode) return 'N/A'
      // Convert SNAKE_CASE to Title Case
      // e.g. "FIN_MANAGER" -> "Fin Manager"
      return roleCode
        .toLowerCase()
        .split('_')
        .map(word => word.charAt(0).toUpperCase() + word.slice(1))
        .join(' ')
    },

    openApproveDialog(task) {
      if (!task) {
        this.showSnackbar('Invalid task', 'error')
        return
      }
      this.selectedTask = task
      this.comment = ''
      this.approveDialog = true
    },

    openRejectDialog(task) {
      if (!task) {
        this.showSnackbar('Invalid task', 'error')
        return
      }
      this.selectedTask = task
      this.comment = ''
      this.rejectDialog = true
    },

    closeDialogs() {
      this.approveDialog = false
      this.rejectDialog = false
      this.selectedTask = null
      this.comment = ''
    },

    async submitDecision(action) {
      if (!this.selectedTask) return

      if (action === 'REJECT' && !this.comment.trim()) {
        this.showSnackbar('Please provide a reason for rejection', 'error')
        return
      }

      this.loading = true
      try {
        const response = await api.submitDecision(this.selectedTask.id, {
          userId: this.currentUserId,
          action: action,
          comment: this.comment
        })

        if (response.data.success) {
          this.showSnackbar(`Request ${action.toLowerCase()}d successfully!`, 'success')
          this.closeDialogs()
          // Reload tasks
          await this.loadTasks()
        } else {
          this.showSnackbar(response.data.message, 'error')
        }
      } catch (error) {
        this.showSnackbar('Error submitting decision: ' + error.message, 'error')
      } finally {
        this.loading = false
      }
    },

    showSnackbar(message, color = 'success') {
      this.snackbarMessage = message
      this.snackbarColor = color
      this.snackbar = true
    }
  }
}
</script>
