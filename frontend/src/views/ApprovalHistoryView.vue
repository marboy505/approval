<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">Approval History</h1>
        <p class="text-subtitle-1 text-grey">Audit trail untuk semua approval requests</p>
      </v-col>
    </v-row>

    <v-row>
      <v-col cols="12">
        <v-card>
          <v-card-title>
            <v-text-field
              v-model="search"
              append-icon="mdi-magnify"
              label="Search by Request ID or Title"
              single-line
              hide-details
            ></v-text-field>
          </v-card-title>

          <v-data-table
            :headers="headers"
            :items="requests"
            :search="search"
            :loading="loading"
            class="elevation-1"
            @click:row="viewHistory"
          >
            <template v-slot:[`item.status`]="{ item }">
              <v-chip
                :color="getStatusColor(item.raw.status)"
                dark
                size="small"
              >
                {{ item.raw.status }}
              </v-chip>
            </template>

            <template v-slot:[`item.progress`]="{ item }">
              <div>
                <v-progress-linear
                  :model-value="(item.raw.currentStep / item.raw.totalSteps) * 100"
                  :color="getStatusColor(item.raw.status)"
                  height="20"
                >
                  <template v-slot:default>
                    <strong>{{ item.raw.currentStep }} / {{ item.raw.totalSteps }}</strong>
                  </template>
                </v-progress-linear>
              </div>
            </template>

            <template v-slot:[`item.createdAt`]="{ item }">
              {{ formatDate(item.raw.createdAt) }}
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                color="primary"
                size="small"
                @click.stop="viewHistory(null, item.raw)"
              >
                <v-icon left>mdi-history</v-icon>
                View History
              </v-btn>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>

    <!-- History Dialog -->
    <v-dialog v-model="historyDialog" max-width="900" scrollable>
      <v-card v-if="selectedRequest">
        <v-card-title class="bg-primary">
          <div class="text-white">
            <div class="text-h6">{{ selectedRequest.title }}</div>
            <div class="text-caption">Request ID: {{ selectedRequest.requestId }}</div>
          </div>
        </v-card-title>

        <v-card-text class="pa-6">
          <!-- Request Info -->
          <v-row class="mb-4">
            <v-col cols="6">
              <div class="text-caption text-grey">Status</div>
              <v-chip :color="getStatusColor(selectedRequest.status)" dark class="mt-1">
                {{ selectedRequest.status }}
              </v-chip>
            </v-col>
            <v-col cols="6">
              <div class="text-caption text-grey">Progress</div>
              <div class="mt-1">{{ selectedRequest.currentStep }} / {{ selectedRequest.totalSteps }} steps</div>
            </v-col>
          </v-row>

          <v-divider class="mb-4"></v-divider>

          <!-- Approval Steps Timeline -->
          <h3 class="text-h6 mb-4">Approval Timeline</h3>
          <v-timeline side="end" density="compact">
            <v-timeline-item
              v-for="step in historySteps"
              :key="step.id"
              :dot-color="getStepColor(step.status)"
              size="small"
            >
              <template v-slot:opposite>
                <div class="text-caption">{{ formatDate(step.createdAt) }}</div>
              </template>

              <v-card>
                <v-card-title class="text-subtitle-1">
                  Step {{ step.stepNumber }}: {{ step.approverRole }}
                </v-card-title>
                <v-card-text>
                  <div class="mb-2">
                    <strong>Approver:</strong> {{ step.assignedApprover?.fullName || 'Pending' }}
                  </div>
                  <div class="mb-2">
                    <strong>Status:</strong>
                    <v-chip :color="getStepColor(step.status)" size="x-small" class="ml-2">
                      {{ step.status }}
                    </v-chip>
                  </div>
                  <div v-if="step.approvedAt" class="mb-2">
                    <strong>Decision Date:</strong> {{ formatDate(step.approvedAt) }}
                  </div>
                  <div v-if="step.comment" class="mt-2">
                    <v-alert type="info" density="compact">
                      <strong>Comment:</strong> {{ step.comment }}
                    </v-alert>
                  </div>
                </v-card-text>
              </v-card>
            </v-timeline-item>
          </v-timeline>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="primary" @click="historyDialog = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Snackbar for notifications -->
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
  name: 'ApprovalHistoryView',
  data() {
    return {
      search: '',
      loading: false,
      requests: [],
      headers: [
        { title: 'Request ID', key: 'requestId' },
        { title: 'Title', key: 'title' },
        { title: 'Status', key: 'status' },
        { title: 'Progress', key: 'progress' },
        { title: 'Created', key: 'createdAt' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      historyDialog: false,
      selectedRequest: null,
      historySteps: [],
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  mounted() {
    this.loadRequests()
  },
  methods: {
    async loadRequests() {
      this.loading = true
      try {
        const response = await api.getApprovals()
        if (response.data) {
          this.requests = response.data.map(req => ({
            id: req.id,
            requestId: req.transactionId || `REQ-${req.id}`,
            title: req.title || `${req.transactionType} Request`,
            status: req.status?.toLowerCase() || 'pending',
            currentStep: req.currentStepNumber || 0,
            totalSteps: req.totalSteps || 0,
            createdAt: req.createdAt
          }))
        }
      } catch (error) {
        console.error('Error loading requests:', error)
        this.showSnackbar('Error loading approval requests', 'error')
      } finally {
        this.loading = false
      }
    },

    async viewHistory(event, request) {
      this.selectedRequest = request
      this.loading = true
      try {
        const response = await api.getApprovalHistory(request.id)
        if (response.data.success) {
          this.historySteps = response.data.data
          this.historyDialog = true
        }
      } catch (error) {
        console.error('Error loading history:', error)
        this.showSnackbar('Error loading approval history', 'error')
      } finally {
        this.loading = false
      }
    },

    getStatusColor(status) {
      const colors = {
        'pending': 'orange',
        'approved': 'green',
        'rejected': 'red',
        'cancelled': 'grey'
      }
      return colors[status] || 'blue'
    },

    getStepColor(status) {
      const colors = {
        'pending': 'orange',
        'approved': 'green',
        'rejected': 'red',
        'skipped': 'grey',
        'waiting': 'blue'
      }
      return colors[status] || 'blue'
    },

    formatDate(dateString) {
      if (!dateString) return ''
      const date = new Date(dateString)
      return date.toLocaleDateString() + ' ' + date.toLocaleTimeString()
    },

    showSnackbar(message, color = 'success') {
      this.snackbarMessage = message
      this.snackbarColor = color
      this.snackbar = true
    }
  }
}
</script>
