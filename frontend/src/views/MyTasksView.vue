<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">My Tasks</h1>
        <p class="text-subtitle-1 text-grey">Pending approvals yang membutuhkan tindakan Anda</p>
      </v-col>
    </v-row>

    <v-row>
      <v-col cols="12">
        <v-card>
          <v-card-title>
            <v-row>
              <v-col cols="12" md="6">
                <v-text-field
                  v-model="search"
                  append-icon="mdi-magnify"
                  label="Search"
                  single-line
                  hide-details
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="6" class="text-right">
                <v-chip color="primary" class="mr-2">
                  <v-icon left>mdi-clock-outline</v-icon>
                  {{ tasks.length }} Pending Tasks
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
              <div>
                <div class="font-weight-medium">{{ item.raw.request?.title }}</div>
                <div class="text-caption text-grey">ID: {{ item.raw.request?.requestId }}</div>
              </div>
            </template>

            <template v-slot:[`item.request.application.name`]="{ item }">
              <v-chip size="small" color="blue">
                {{ item.raw.request?.application?.name }}
              </v-chip>
            </template>

            <template v-slot:[`item.request.requester.fullName`]="{ item }">
              <div>
                <div>{{ item.raw.request?.requester?.fullName }}</div>
                <div class="text-caption text-grey">{{ item.raw.request?.requester?.department }}</div>
              </div>
            </template>

            <template v-slot:[`item.stepNumber`]="{ item }">
              <v-chip size="small" color="orange">
                Step {{ item.raw.stepNumber }}
              </v-chip>
            </template>

            <template v-slot:[`item.createdAt`]="{ item }">
              {{ formatDate(item.raw.createdAt) }}
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                color="success"
                size="small"
                class="mr-2"
                @click="openApproveDialog(item.raw)"
              >
                <v-icon left>mdi-check</v-icon>
                Approve
              </v-btn>
              <v-btn
                color="error"
                size="small"
                @click="openRejectDialog(item.raw)"
              >
                <v-icon left>mdi-close</v-icon>
                Reject
              </v-btn>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>

    <!-- Approve Dialog -->
    <v-dialog v-model="approveDialog" max-width="500">
      <v-card>
        <v-card-title class="bg-success">
          <v-icon left color="white">mdi-check-circle</v-icon>
          <span class="text-white">Approve Request</span>
        </v-card-title>
        <v-card-text class="pt-4">
          <p class="mb-4">
            Are you sure you want to <strong>approve</strong> this request?
          </p>
          <v-textarea
            v-model="comment"
            label="Comment (Optional)"
            rows="3"
            outlined
          ></v-textarea>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="grey" @click="closeDialogs">Cancel</v-btn>
          <v-btn color="success" @click="submitDecision('APPROVE')">
            Approve
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Reject Dialog -->
    <v-dialog v-model="rejectDialog" max-width="500">
      <v-card>
        <v-card-title class="bg-error">
          <v-icon left color="white">mdi-close-circle</v-icon>
          <span class="text-white">Reject Request</span>
        </v-card-title>
        <v-card-text class="pt-4">
          <p class="mb-4">
            Are you sure you want to <strong>reject</strong> this request?
          </p>
          <v-textarea
            v-model="comment"
            label="Reason for rejection *"
            rows="3"
            outlined
            required
          ></v-textarea>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="grey" @click="closeDialogs">Cancel</v-btn>
          <v-btn color="error" @click="submitDecision('REJECT')">
            Reject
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
        { title: 'Request', key: 'request.title' },
        { title: 'Application', key: 'request.application.name' },
        { title: 'Requester', key: 'request.requester.fullName' },
        { title: 'Step', key: 'stepNumber' },
        { title: 'Created', key: 'createdAt' },
        { title: 'Actions', key: 'actions', sortable: false }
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
          this.tasks = response.data.data
        }
      } catch (error) {
        this.showSnackbar('Error loading tasks: ' + error.message, 'error')
      } finally {
        this.loading = false
      }
    },

    formatDate(dateString) {
      if (!dateString) return ''
      const date = new Date(dateString)
      return date.toLocaleDateString() + ' ' + date.toLocaleTimeString()
    },

    openApproveDialog(task) {
      this.selectedTask = task
      this.comment = ''
      this.approveDialog = true
    },

    openRejectDialog(task) {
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
