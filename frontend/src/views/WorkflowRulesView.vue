<template>
  <v-container>
    <v-row>
      <v-col cols="12">
        <h1 class="text-h4 mb-4">Workflow Rules</h1>
        <p class="text-subtitle-1 text-grey">Manage dynamic approval rules (Oracle Fusion BPM style)</p>
      </v-col>
    </v-row>

    <!-- Create/Edit Dialog -->
    <v-dialog v-model="dialog" max-width="800px">
      <template v-slot:activator="{ props }">
        <v-btn color="primary" v-bind="props" class="mb-4">
          <v-icon left>mdi-plus</v-icon>
          Create Rule
        </v-btn>
      </template>

      <v-card>
        <v-card-title>
          <span class="text-h5">{{ formTitle }}</span>
        </v-card-title>

        <v-card-text>
          <v-container>
            <v-row>
              <v-col cols="12" md="6">
                <v-select
                  v-model="editedItem.applicationId"
                  :items="applications"
                  item-title="name"
                  item-value="id"
                  label="Application *"
                  required
                ></v-select>
              </v-col>

              <v-col cols="12" md="6">
                <v-text-field
                  v-model="editedItem.transactionType"
                  label="Transaction Type *"
                  placeholder="e.g., PURCHASE_ORDER"
                  required
                ></v-text-field>
              </v-col>

              <v-col cols="12" md="6">
                <v-text-field
                  v-model.number="editedItem.priority"
                  label="Priority *"
                  type="number"
                  hint="Lower number = higher priority"
                  required
                ></v-text-field>
              </v-col>

              <v-col cols="12" md="6">
                <v-switch
                  v-model="editedItem.isActive"
                  label="Active"
                  color="primary"
                ></v-switch>
              </v-col>

              <!-- Conditions Section -->
              <v-col cols="12">
                <v-divider class="my-3"></v-divider>
                <h3 class="mb-3">Condition</h3>
              </v-col>

              <v-col cols="12" md="4">
                <v-text-field
                  v-model="condition.field"
                  label="Field *"
                  placeholder="e.g., amount"
                ></v-text-field>
              </v-col>

              <v-col cols="12" md="4">
                <v-select
                  v-model="condition.operator"
                  :items="operators"
                  label="Operator *"
                ></v-select>
              </v-col>

              <v-col cols="12" md="4">
                <v-text-field
                  v-model="condition.value"
                  label="Value *"
                  placeholder="e.g., 10000"
                ></v-text-field>
              </v-col>

              <!-- Action Details Section -->
              <v-col cols="12">
                <v-divider class="my-3"></v-divider>
                <h3 class="mb-3">Action (Approval Type)</h3>
              </v-col>

              <v-col cols="12" md="6">
                <v-select
                  v-model="actionDetails.type"
                  :items="approvalTypes"
                  label="Approval Type *"
                  @update:modelValue="clearActionFields"
                ></v-select>
              </v-col>

              <!-- SUPERVISORY fields -->
              <v-col v-if="actionDetails.type === 'SUPERVISORY'" cols="12" md="6">
                <v-text-field
                  v-model.number="actionDetails.levels"
                  label="Levels *"
                  type="number"
                  hint="Number of manager levels"
                ></v-text-field>
              </v-col>

              <!-- ROLE fields -->
              <v-col v-if="actionDetails.type === 'ROLE'" cols="12" md="6">
                <v-text-field
                  v-model="actionDetails.roleCode"
                  label="Role Code *"
                  placeholder="e.g., FINANCE_DIRECTOR"
                ></v-text-field>
              </v-col>

              <!-- GROUP fields -->
              <v-col v-if="actionDetails.type === 'GROUP'" cols="12" md="6">
                <v-text-field
                  v-model="actionDetails.groupCode"
                  label="Group Code *"
                  placeholder="e.g., IT_COMMITTEE"
                ></v-text-field>
              </v-col>

              <!-- USER fields -->
              <v-col v-if="actionDetails.type === 'USER'" cols="12" md="6">
                <v-text-field
                  v-model.number="actionDetails.userId"
                  label="User ID *"
                  type="number"
                ></v-text-field>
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

    <!-- Data Table -->
    <v-row>
      <v-col cols="12">
        <v-card>
          <v-card-title>
            <v-text-field
              v-model="search"
              append-inner-icon="mdi-magnify"
              label="Search"
              single-line
              hide-details
            ></v-text-field>
          </v-card-title>

          <v-data-table
            :headers="headers"
            :items="rules"
            :search="search"
            :loading="loading"
            class="elevation-1"
          >
            <template v-slot:[`item.applicationId`]="{ item }">
              <v-chip size="small" color="blue">
                {{ getApplicationName(item.applicationId) }}
              </v-chip>
            </template>

            <template v-slot:[`item.conditions`]="{ item }">
              <code class="text-caption">{{ formatConditions(item.conditions) }}</code>
            </template>

            <template v-slot:[`item.actionDetails`]="{ item }">
              <code class="text-caption">{{ formatActionDetails(item.actionDetails) }}</code>
            </template>

            <template v-slot:[`item.isActive`]="{ item }">
              <v-chip :color="item.isActive ? 'success' : 'error'" size="small">
                {{ item.isActive ? 'Active' : 'Inactive' }}
              </v-chip>
            </template>

            <template v-slot:[`item.actions`]="{ item }">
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
  name: 'WorkflowRulesView',
  data() {
    return {
      dialog: false,
      search: '',
      loading: false,
      rules: [],
      applications: [],
      headers: [
        { title: 'ID', key: 'id', sortable: true },
        { title: 'Application', key: 'applicationId' },
        { title: 'Transaction Type', key: 'transactionType' },
        { title: 'Priority', key: 'priority', sortable: true },
        { title: 'Conditions', key: 'conditions', sortable: false },
        { title: 'Action Details', key: 'actionDetails', sortable: false },
        { title: 'Status', key: 'isActive' },
        { title: 'Actions', key: 'actions', sortable: false }
      ],
      operators: ['>', '<', '>=', '<=', '==', '!=', 'IN', 'NOT_IN', 'CONTAINS'],
      approvalTypes: [
        { title: 'SUPERVISORY (Manager Hierarchy)', value: 'SUPERVISORY' },
        { title: 'ROLE (Any user with role)', value: 'ROLE' },
        { title: 'GROUP (Any group member)', value: 'GROUP' },
        { title: 'USER (Specific user)', value: 'USER' }
      ],
      editedIndex: -1,
      editedItem: {
        applicationId: null,
        transactionType: '',
        priority: 1,
        conditions: '{}',
        actionType: 'REQUIRE_APPROVAL_BY',
        actionDetails: '{}',
        isActive: true
      },
      defaultItem: {
        applicationId: null,
        transactionType: '',
        priority: 1,
        conditions: '{}',
        actionType: 'REQUIRE_APPROVAL_BY',
        actionDetails: '{}',
        isActive: true
      },
      condition: {
        field: '',
        operator: '>',
        value: ''
      },
      actionDetails: {
        type: 'SUPERVISORY',
        levels: 1,
        roleCode: '',
        groupCode: '',
        userId: null
      },
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  computed: {
    formTitle() {
      return this.editedIndex === -1 ? 'Create Workflow Rule' : 'Edit Workflow Rule'
    }
  },
  mounted() {
    this.loadRules()
    this.loadApplications()
  },
  methods: {
    async loadRules() {
      this.loading = true
      try {
        const response = await api.getWorkflowRules()
        if (response.data.success) {
          this.rules = response.data.data
        }
      } catch (error) {
        this.showSnackbar('Error loading rules: ' + error.message, 'error')
      } finally {
        this.loading = false
      }
    },

    async loadApplications() {
      try {
        const response = await api.getApplications()
        this.applications = response.data || []
      } catch (error) {
        console.error('Error loading applications:', error)
      }
    },

    getApplicationName(appId) {
      const app = this.applications.find(a => a.id === appId)
      return app ? app.name : 'Unknown'
    },

    formatConditions(conditionsJson) {
      try {
        const cond = JSON.parse(conditionsJson)
        return `${cond.field} ${cond.operator} ${cond.value}`
      } catch {
        return conditionsJson
      }
    },

    formatActionDetails(actionJson) {
      try {
        const action = JSON.parse(actionJson)
        if (action.type === 'SUPERVISORY') return `SUPERVISORY (${action.levels} levels)`
        if (action.type === 'ROLE') return `ROLE: ${action.roleCode}`
        if (action.type === 'GROUP') return `GROUP: ${action.groupCode}`
        if (action.type === 'USER') return `USER: ${action.userId}`
        return action.type
      } catch {
        return actionJson
      }
    },

    editItem(item) {
      this.editedIndex = this.rules.indexOf(item)
      this.editedItem = Object.assign({}, item)

      // Parse conditions
      try {
        const cond = JSON.parse(item.conditions)
        this.condition = { ...cond }
      } catch (e) {
        console.error('Error parsing conditions:', e)
      }

      // Parse action details
      try {
        const action = JSON.parse(item.actionDetails)
        this.actionDetails = { ...action }
      } catch (e) {
        console.error('Error parsing action details:', e)
      }

      this.dialog = true
    },

    deleteItem(item) {
      if (confirm('Are you sure you want to delete this rule?')) {
        this.deleteRule(item.id)
      }
    },

    async deleteRule(id) {
      try {
        await api.deleteWorkflowRule(id)
        this.showSnackbar('Rule deleted successfully', 'success')
        this.loadRules()
      } catch (error) {
        this.showSnackbar('Error deleting rule: ' + error.message, 'error')
      }
    },

    close() {
      this.dialog = false
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem)
        this.editedIndex = -1
        this.condition = { field: '', operator: '>', value: '' }
        this.actionDetails = { type: 'SUPERVISORY', levels: 1 }
      })
    },

    async save() {
      // Build conditions JSON
      this.editedItem.conditions = JSON.stringify({
        field: this.condition.field,
        operator: this.condition.operator,
        value: this.parseValue(this.condition.value)
      })

      // Build action details JSON
      const actionData = { type: this.actionDetails.type }
      if (this.actionDetails.type === 'SUPERVISORY') {
        actionData.levels = this.actionDetails.levels
      } else if (this.actionDetails.type === 'ROLE') {
        actionData.roleCode = this.actionDetails.roleCode
      } else if (this.actionDetails.type === 'GROUP') {
        actionData.groupCode = this.actionDetails.groupCode
      } else if (this.actionDetails.type === 'USER') {
        actionData.userId = this.actionDetails.userId
      }
      this.editedItem.actionDetails = JSON.stringify(actionData)

      try {
        if (this.editedIndex > -1) {
          // Update
          await api.updateWorkflowRule(this.editedItem.id, this.editedItem)
          this.showSnackbar('Rule updated successfully', 'success')
        } else {
          // Create
          await api.createWorkflowRule(this.editedItem)
          this.showSnackbar('Rule created successfully', 'success')
        }
        this.loadRules()
        this.close()
      } catch (error) {
        this.showSnackbar('Error saving rule: ' + error.message, 'error')
      }
    },

    parseValue(value) {
      // Try to parse as number
      const num = Number(value)
      if (!isNaN(num)) return num

      // Check if it's array (for IN/NOT_IN operators)
      if (value.includes(',')) {
        return value.split(',').map(v => v.trim())
      }

      return value
    },

    clearActionFields() {
      this.actionDetails.levels = 1
      this.actionDetails.roleCode = ''
      this.actionDetails.groupCode = ''
      this.actionDetails.userId = null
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
code {
  background-color: #f5f5f5;
  padding: 2px 6px;
  border-radius: 3px;
  font-size: 0.85em;
}
</style>
