<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">Approval Groups</h1>
        <p class="text-subtitle-1 text-grey">Manage approval groups and member assignments</p>
      </v-col>
    </v-row>

    <!-- Create/Edit Group Dialog -->
    <v-dialog v-model="dialog" max-width="600px">
      <template v-slot:activator="{ props }">
        <v-btn color="primary" v-bind="props" class="mb-4">
          <v-icon left>mdi-plus</v-icon>
          Create Group
        </v-btn>
      </template>

      <v-card>
        <v-card-title>
          <span class="text-h5">{{ formTitle }}</span>
        </v-card-title>

        <v-card-text>
          <v-container>
            <v-row>
              <v-col cols="12">
                <v-text-field
                  v-model="editedItem.code"
                  label="Group Code *"
                  placeholder="e.g., IT_COMMITTEE"
                  hint="Unique identifier for the group"
                  :disabled="editedIndex !== -1"
                  required
                ></v-text-field>
              </v-col>

              <v-col cols="12">
                <v-text-field
                  v-model="editedItem.name"
                  label="Group Name *"
                  placeholder="e.g., IT Committee"
                  required
                ></v-text-field>
              </v-col>

              <v-col cols="12">
                <v-textarea
                  v-model="editedItem.description"
                  label="Description"
                  placeholder="Brief description of the group"
                  rows="3"
                ></v-textarea>
              </v-col>

              <v-col cols="12">
                <v-switch
                  v-model="editedItem.isActive"
                  label="Active"
                  color="primary"
                ></v-switch>
              </v-col>
            </v-row>
          </v-container>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="grey" variant="text" @click="close">Cancel</v-btn>
          <v-btn color="primary" @click="save">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Add Member to Group Dialog -->
    <v-dialog v-model="memberDialog" max-width="600px">
      <v-card>
        <v-card-title>
          <span class="text-h5">Add Member to Group</span>
        </v-card-title>

        <v-card-text>
          <v-container>
            <v-row>
              <v-col cols="12">
                <v-select
                  v-model="selectedGroupId"
                  :items="groups"
                  item-title="name"
                  item-value="id"
                  label="Select Group *"
                  required
                ></v-select>
              </v-col>

              <v-col cols="12">
                <v-select
                  v-model="selectedUserId"
                  :items="users"
                  item-title="fullName"
                  item-value="id"
                  label="Select User *"
                  required
                >
                  <template v-slot:item="{ props, item }">
                    <v-list-item v-bind="props">
                      <template v-slot:subtitle>
                        {{ item.raw.username }} - {{ item.raw.email }}
                      </template>
                    </v-list-item>
                  </template>
                </v-select>
              </v-col>
            </v-row>
          </v-container>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="grey" variant="text" @click="memberDialog = false">Cancel</v-btn>
          <v-btn color="primary" @click="addMember">Add Member</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- View Group Members Dialog -->
    <v-dialog v-model="membersDialog" max-width="800px">
      <v-card>
        <v-card-title>
          <span class="text-h5">Members of {{ selectedGroupName }}</span>
        </v-card-title>

        <v-card-text>
          <v-data-table
            :headers="memberHeaders"
            :items="groupMembers"
            :loading="loadingMembers"
            class="elevation-1"
          >
            <template v-slot:[`item.isActive`]="{ item }">
              <v-chip :color="item.isActive ? 'success' : 'error'" size="small">
                {{ item.isActive ? 'Active' : 'Inactive' }}
              </v-chip>
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                size="small"
                color="error"
                variant="text"
                @click="removeMemberFromGroup(selectedGroupId, item.id)"
              >
                Remove
              </v-btn>
            </template>
          </v-data-table>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="grey" variant="text" @click="membersDialog = false">Close</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Data Table -->
    <v-row>
      <v-col cols="12">
        <v-card>
          <v-card-title class="d-flex justify-space-between align-center">
            <v-text-field
              v-model="search"
              append-inner-icon="mdi-magnify"
              label="Search"
              single-line
              hide-details
              class="mb-4"
            ></v-text-field>
            <v-btn
              color="secondary"
              class="ml-4"
              @click="openMemberDialog"
            >
              <v-icon left>mdi-account-plus</v-icon>
              Add Member
            </v-btn>
          </v-card-title>

          <v-data-table
            :headers="headers"
            :items="groups"
            :search="search"
            :loading="loading"
            class="elevation-1"
          >
            <template v-slot:[`item.code`]="{ item }">
              <v-chip size="small" color="orange">
                {{ item.code }}
              </v-chip>
            </template>

            <template v-slot:[`item.isActive`]="{ item }">
              <v-chip :color="item.isActive ? 'success' : 'error'" size="small">
                {{ item.isActive ? 'Active' : 'Inactive' }}
              </v-chip>
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <v-btn
                size="small"
                variant="text"
                color="info"
                class="me-2"
                @click="viewMembers(item)"
              >
                <v-icon size="small">mdi-account-group</v-icon>
                Members
              </v-btn>
              <v-icon size="small" class="me-2" @click="editItem(item)">
                mdi-pencil
              </v-icon>
              <v-icon size="small" @click="deleteItem(item)">
                mdi-delete
              </v-icon>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>

    <!-- Snackbar -->
    <v-snackbar v-model="snackbar" :color="snackbarColor">
      {{ snackbarMessage }}
      <template v-slot:actions>
        <v-btn variant="text" @click="snackbar = false">Close</v-btn>
      </template>
    </v-snackbar>
  </v-container>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'GroupsView',
  data() {
    return {
      dialog: false,
      memberDialog: false,
      membersDialog: false,
      search: '',
      loading: false,
      loadingMembers: false,
      groups: [],
      users: [],
      groupMembers: [],
      selectedGroupId: null,
      selectedUserId: null,
      selectedGroupName: '',
      headers: [
        { title: 'ID', key: 'id', sortable: true },
        { title: 'Group Code', key: 'code' },
        { title: 'Group Name', key: 'name' },
        { title: 'Description', key: 'description' },
        { title: 'Status', key: 'isActive' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      memberHeaders: [
        { title: 'ID', key: 'id', sortable: true },
        { title: 'Username', key: 'username' },
        { title: 'Full Name', key: 'fullName' },
        { title: 'Email', key: 'email' },
        { title: 'Position', key: 'position' },
        { title: 'Status', key: 'isActive' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      editedIndex: -1,
      editedItem: {
        code: '',
        name: '',
        description: '',
        isActive: true
      },
      defaultItem: {
        code: '',
        name: '',
        description: '',
        isActive: true
      },
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  computed: {
    formTitle() {
      return this.editedIndex === -1 ? 'Create Group' : 'Edit Group'
    }
  },
  mounted() {
    this.loadGroups()
    this.loadUsers()
  },
  methods: {
    async loadGroups() {
      this.loading = true
      try {
        const response = await api.getApprovalGroups()
        if (response.data.success) {
          this.groups = response.data.data
        } else {
          this.groups = response.data || []
        }
      } catch (error) {
        this.showSnackbar('Error loading groups: ' + error.message, 'error')
      } finally {
        this.loading = false
      }
    },

    async loadUsers() {
      try {
        const response = await api.getUsers()
        this.users = response.data || []
      } catch (error) {
        console.error('Error loading users:', error)
      }
    },

    async viewMembers(group) {
      this.selectedGroupId = group.id
      this.selectedGroupName = group.name
      this.loadingMembers = true
      this.membersDialog = true

      try {
        const response = await api.getGroupMembers(group.id)
        if (response.data.success) {
          this.groupMembers = response.data.data
        } else {
          this.groupMembers = response.data || []
        }
      } catch (error) {
        this.showSnackbar('Error loading members: ' + error.message, 'error')
        this.groupMembers = []
      } finally {
        this.loadingMembers = false
      }
    },

    openMemberDialog() {
      this.selectedGroupId = null
      this.selectedUserId = null
      this.memberDialog = true
    },

    async addMember() {
      if (!this.selectedGroupId || !this.selectedUserId) {
        this.showSnackbar('Please select both group and user', 'error')
        return
      }

      try {
        await api.addMemberToGroup(this.selectedGroupId, this.selectedUserId)
        this.showSnackbar('Member added successfully', 'success')
        this.memberDialog = false
        this.selectedGroupId = null
        this.selectedUserId = null
      } catch (error) {
        this.showSnackbar('Error adding member: ' + error.message, 'error')
      }
    },

    async removeMemberFromGroup(groupId, userId) {
      if (confirm('Are you sure you want to remove this member from the group?')) {
        try {
          await api.removeMemberFromGroup(groupId, userId)
          this.showSnackbar('Member removed successfully', 'success')
          this.viewMembers({ id: groupId, name: this.selectedGroupName })
        } catch (error) {
          this.showSnackbar('Error removing member: ' + error.message, 'error')
        }
      }
    },

    editItem(item) {
      this.editedIndex = this.groups.indexOf(item)
      this.editedItem = Object.assign({}, item)
      this.dialog = true
    },

    deleteItem(item) {
      if (confirm('Are you sure you want to delete this group?')) {
        this.deleteGroup(item.id)
      }
    },

    async deleteGroup(id) {
      try {
        await api.deleteApprovalGroup(id)
        this.showSnackbar('Group deleted successfully', 'success')
        this.loadGroups()
      } catch (error) {
        this.showSnackbar('Error deleting group: ' + error.message, 'error')
      }
    },

    close() {
      this.dialog = false
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem)
        this.editedIndex = -1
      })
    },

    async save() {
      try {
        if (this.editedIndex > -1) {
          // Update
          await api.updateApprovalGroup(this.editedItem.id, this.editedItem)
          this.showSnackbar('Group updated successfully', 'success')
        } else {
          // Create
          await api.createApprovalGroup(this.editedItem)
          this.showSnackbar('Group created successfully', 'success')
        }
        this.loadGroups()
        this.close()
      } catch (error) {
        this.showSnackbar('Error saving group: ' + error.message, 'error')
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

<style scoped>
.v-card-title {
  background-color: #f5f5f5;
}
</style>
