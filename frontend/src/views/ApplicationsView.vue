<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">Applications</h1>
        <v-btn color="primary" @click="openCreateDialog">New Application</v-btn>
      </v-col>
    </v-row>
    
    <v-row>
      <v-col cols="12">
        <v-card>
          <v-card-title>
            <v-text-field
              v-model="search"
              append-icon="mdi-magnify"
              label="Search"
              single-line
              hide-details
            ></v-text-field>
          </v-card-title>
          <v-data-table
            :headers="headers"
            :items="applications"
            :search="search"
            :loading="loading"
            class="elevation-1"
          >
            <template v-slot:[`item.isActive`]="{ item }">
              <v-chip
                :color="item.raw.isActive ? 'green' : 'red'"
                dark
              >
                {{ item.raw.isActive ? 'Active' : 'Inactive' }}
              </v-chip>
            </template>

            <template v-slot:[`item.createdAt`]="{ item }">
              {{ formatDate(item.raw.createdAt) }}
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                color="primary"
                size="small"
                class="mr-2"
                @click="editApplication(item.raw)"
              >
                Edit
              </v-btn>
              <v-btn
                :color="item.raw.isActive ? 'warning' : 'info'"
                size="small"
                class="mr-2"
                @click="toggleApplicationStatus(item.raw)"
              >
                {{ item.raw.isActive ? 'Deactivate' : 'Activate' }}
              </v-btn>
              <v-btn
                color="error"
                size="small"
                @click="deleteApplication(item.raw)"
              >
                Delete
              </v-btn>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>
    
    <!-- Create/Edit Application Dialog -->
    <v-dialog v-model="applicationDialog" max-width="700">
      <v-card>
        <v-card-title>
          <span class="text-h5">{{ editingApplication ? 'Edit Application' : 'New Application' }}</span>
        </v-card-title>
        <v-card-text>
          <v-container>
            <v-row>
              <v-col cols="12">
                <v-text-field
                  v-model="editedApplication.name"
                  label="Application Name *"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-textarea
                  v-model="editedApplication.description"
                  label="Description"
                  rows="3"
                ></v-textarea>
              </v-col>
              <v-col cols="12">
                <v-text-field
                  v-model="editedApplication.webhookUrl"
                  label="Webhook URL"
                ></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-checkbox
                  v-model="editedApplication.isActive"
                  label="Active"
                ></v-checkbox>
              </v-col>
            </v-row>
          </v-container>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue-darken-1" @click="closeApplicationDialog">
            Cancel
          </v-btn>
          <v-btn color="blue-darken-1" @click="saveApplication">
            Save
          </v-btn>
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
  name: 'ApplicationsView',
  data() {
    return {
      search: '',
      loading: false,
      headers: [
        { title: 'ID', key: 'id' },
        { title: 'Name', key: 'name' },
        { title: 'Description', key: 'description' },
        { title: 'Webhook URL', key: 'webhookUrl' },
        { title: 'Active', key: 'isActive' },
        { title: 'Created', key: 'createdAt' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      applications: [],
      applicationDialog: false,
      editingApplication: null,
      editedApplication: {
        id: 0,
        name: '',
        description: '',
        webhookUrl: '',
        isActive: true
      },
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  mounted() {
    this.loadApplications()
  },
  methods: {
    async loadApplications() {
      this.loading = true
      try {
        const response = await api.getApplications()
        this.applications = response.data
      } catch (error) {
        this.showSnackbar('Error loading applications: ' + error.message, 'error')
        console.error('Error loading applications:', error)
      } finally {
        this.loading = false
      }
    },

    formatDate(dateString) {
      if (!dateString) return '';
      const date = new Date(dateString);
      return date.toLocaleDateString();
    },

    openCreateDialog() {
      this.editingApplication = null;
      this.editedApplication = {
        id: 0,
        name: '',
        description: '',
        webhookUrl: '',
        isActive: true
      };
      this.applicationDialog = true;
    },

    editApplication(application) {
      this.editingApplication = { ...application };
      this.editedApplication = { ...application };
      this.applicationDialog = true;
    },

    async deleteApplication(application) {
      if (confirm(`Are you sure you want to delete application "${application.name}"?`)) {
        this.loading = true
        try {
          await api.deleteApplication(application.id)
          this.showSnackbar('Application deleted successfully', 'success')
          await this.loadApplications()
        } catch (error) {
          this.showSnackbar('Error deleting application: ' + error.message, 'error')
          console.error('Error deleting application:', error)
        } finally {
          this.loading = false
        }
      }
    },

    async toggleApplicationStatus(application) {
      this.loading = true
      try {
        const updatedApp = {
          ...application,
          isActive: !application.isActive
        }
        await api.updateApplication(application.id, updatedApp)
        this.showSnackbar('Application status updated', 'success')
        await this.loadApplications()
      } catch (error) {
        this.showSnackbar('Error updating status: ' + error.message, 'error')
        console.error('Error updating application status:', error)
      } finally {
        this.loading = false
      }
    },

    closeApplicationDialog() {
      this.applicationDialog = false;
    },

    async saveApplication() {
      if (!this.editedApplication.name) {
        this.showSnackbar('Application name is required', 'error')
        return
      }

      this.loading = true
      try {
        if (this.editingApplication) {
          // Update existing application
          await api.updateApplication(this.editedApplication.id, this.editedApplication)
          this.showSnackbar('Application updated successfully', 'success')
        } else {
          // Create new application
          await api.createApplication(this.editedApplication)
          this.showSnackbar('Application created successfully', 'success')
        }
        this.closeApplicationDialog()
        await this.loadApplications()
      } catch (error) {
        this.showSnackbar('Error saving application: ' + error.message, 'error')
        console.error('Error saving application:', error)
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