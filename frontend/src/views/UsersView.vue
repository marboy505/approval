<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">Users</h1>
        <v-btn color="primary" @click="openCreateDialog">New User</v-btn>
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
            :items="users"
            :search="search"
            :loading="loading"
            class="elevation-1"
          >
            <template v-slot:[`item.isActive`]="{ item }">
              <v-chip
                :color="item?.isActive || item?.raw?.isActive ? 'green' : 'red'"
                dark
              >
                {{ item?.isActive || item?.raw?.isActive ? 'Active' : 'Inactive' }}
              </v-chip>
            </template>

            <template v-slot:[`item.createdAt`]="{ item }">
              {{ formatDate(item?.createdAt || item?.raw?.createdAt) }}
            </template>

            <template v-slot:[`item.updatedAt`]="{ item }">
              {{ formatDate(item?.updatedAt || item?.raw?.updatedAt) }}
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                color="primary"
                size="small"
                class="mr-2"
                @click="editUser(item?.raw || item)"
              >
                Edit
              </v-btn>
              <v-btn
                :color="(item?.isActive || item?.raw?.isActive) ? 'warning' : 'info'"
                size="small"
                class="mr-2"
                @click="toggleUserStatus(item?.raw || item)"
              >
                {{ (item?.isActive || item?.raw?.isActive) ? 'Deactivate' : 'Activate' }}
              </v-btn>
              <v-btn
                color="error"
                size="small"
                @click="deleteUser(item?.raw || item)"
              >
                Delete
              </v-btn>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>
    
    <!-- Create/Edit User Dialog -->
    <v-dialog v-model="userDialog" max-width="600">
      <v-card>
        <v-card-title>
          <span class="text-h5">{{ editingUser ? 'Edit User' : 'New User' }}</span>
        </v-card-title>
        <v-card-text>
          <v-container>
            <v-row>
              <v-col cols="12">
                <v-text-field
                  v-model="editedUser.username"
                  label="Username *"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-text-field
                  v-model="editedUser.email"
                  label="Email *"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="12" v-if="!editingUser">
                <v-text-field
                  v-model="editedUser.password"
                  label="Password *"
                  type="password"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-text-field
                  v-model="editedUser.fullName"
                  label="Full Name *"
                  required
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="6">
                <v-text-field
                  v-model="editedUser.position"
                  label="Position"
                ></v-text-field>
              </v-col>
              <v-col cols="12" md="6">
                <v-text-field
                  v-model="editedUser.department"
                  label="Department"
                ></v-text-field>
              </v-col>
              <v-col cols="12">
                <v-checkbox
                  v-model="editedUser.isActive"
                  label="Active"
                ></v-checkbox>
              </v-col>
            </v-row>
          </v-container>
        </v-card-text>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue-darken-1" @click="closeUserDialog">
            Cancel
          </v-btn>
          <v-btn color="blue-darken-1" @click="saveUser">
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
  name: 'UsersView',
  data() {
    return {
      search: '',
      loading: false,
      headers: [
        { title: 'ID', key: 'id' },
        { title: 'Username', key: 'username' },
        { title: 'Email', key: 'email' },
        { title: 'Full Name', key: 'fullName' },
        { title: 'Position', key: 'position' },
        { title: 'Department', key: 'department' },
        { title: 'Active', key: 'isActive' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      users: [],
      userDialog: false,
      editingUser: null,
      editedUser: {
        id: 0,
        username: '',
        email: '',
        password: '',
        fullName: '',
        position: '',
        department: '',
        isActive: true
      },
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  mounted() {
    this.loadUsers()
  },
  methods: {
    async loadUsers() {
      this.loading = true
      try {
        const response = await api.getUsers()
        this.users = response.data
      } catch (error) {
        this.showSnackbar('Error loading users: ' + error.message, 'error')
        console.error('Error loading users:', error)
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
      this.editingUser = null;
      this.editedUser = {
        id: 0,
        username: '',
        email: '',
        password: '',
        fullName: '',
        position: '',
        department: '',
        isActive: true
      };
      this.userDialog = true;
    },

    editUser(user) {
      this.editingUser = { ...user };
      this.editedUser = { ...user };
      this.editedUser.password = ''; // Don't show password
      this.userDialog = true;
    },

    async deleteUser(user) {
      if (confirm(`Are you sure you want to delete user "${user.fullName}"?`)) {
        this.loading = true
        try {
          await api.deleteUser(user.id)
          this.showSnackbar('User deleted successfully', 'success')
          await this.loadUsers()
        } catch (error) {
          this.showSnackbar('Error deleting user: ' + error.message, 'error')
          console.error('Error deleting user:', error)
        } finally {
          this.loading = false
        }
      }
    },

    async toggleUserStatus(user) {
      this.loading = true
      try {
        const updatedUser = {
          ...user,
          isActive: !user.isActive
        }
        await api.updateUser(user.id, updatedUser)
        this.showSnackbar('User status updated', 'success')
        await this.loadUsers()
      } catch (error) {
        this.showSnackbar('Error updating status: ' + error.message, 'error')
        console.error('Error updating user status:', error)
      } finally {
        this.loading = false
      }
    },

    closeUserDialog() {
      this.userDialog = false;
    },

    async saveUser() {
      if (!this.editedUser.username || !this.editedUser.email || !this.editedUser.fullName) {
        this.showSnackbar('Username, email, and full name are required', 'error')
        return
      }

      if (!this.editingUser && !this.editedUser.password) {
        this.showSnackbar('Password is required for new users', 'error')
        return
      }

      this.loading = true
      try {
        if (this.editingUser) {
          // Update existing user
          const updateData = { ...this.editedUser }
          if (!updateData.password) {
            delete updateData.password // Don't send empty password on update
          }
          await api.updateUser(this.editedUser.id, updateData)
          this.showSnackbar('User updated successfully', 'success')
        } else {
          // Create new user
          await api.createUser(this.editedUser)
          this.showSnackbar('User created successfully', 'success')
        }
        this.closeUserDialog()
        await this.loadUsers()
      } catch (error) {
        this.showSnackbar('Error saving user: ' + error.message, 'error')
        console.error('Error saving user:', error)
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