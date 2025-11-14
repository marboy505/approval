<template>
  <div class="p-6">
    <div class="mb-6 flex justify-between items-center">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Approval Templates</h1>
        <p class="mt-1 text-sm text-gray-500">Manage approval workflow templates</p>
      </div>
      <button @click="openCreateDialog" class="bg-indigo-600 text-white px-4 py-2 rounded-md text-sm font-medium hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500">
        <svg xmlns="http://www.w3.org/2000/svg" class="-ml-1 mr-2 h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        New Template
      </button>
    </div>

    <!-- Search and Filters -->
    <div class="bg-white shadow rounded-lg mb-6">
      <div class="p-4 border-b border-gray-200">
        <div class="flex flex-col md:flex-row md:items-center md:justify-between space-y-4 md:space-y-0">
          <div class="flex-1">
            <div class="relative rounded-md shadow-sm">
              <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                <svg class="h-5 w-5 text-gray-400" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20" fill="currentColor">
                  <path fill-rule="evenodd" d="M8 4a4 4 0 100 8 4 4 0 000-8zM2 8a6 6 0 1110.89 3.476l4.817 4.817a1 1 0 01-1.414 1.414l-4.816-4.816A6 6 0 012 8z" clip-rule="evenodd" />
                </svg>
              </div>
              <input 
                v-model="search" 
                type="text" 
                class="focus:ring-indigo-500 focus:border-indigo-500 block w-full pl-10 sm:text-sm border-gray-300 rounded-md" 
                placeholder="Search templates...">
            </div>
          </div>
          <div class="flex space-x-2">
            <select class="block w-full pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500 sm:text-sm rounded-md">
              <option>All Status</option>
              <option>Active</option>
              <option>Inactive</option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <!-- Templates Table -->
    <div class="bg-white shadow overflow-hidden sm:rounded-lg">
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">ID</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Name</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Description</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Active</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Created</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Actions</th>
          </tr>
        </thead>
        <tbody class="bg-white divide-y divide-gray-200">
          <tr v-for="template in filteredTemplates" :key="template.id">
            <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">#{{ template.id }}</td>
            <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{{ template.name }}</td>
            <td class="px-6 py-4 text-sm text-gray-500 max-w-xs truncate">{{ template.description }}</td>
            <td class="px-6 py-4 whitespace-nowrap">
              <span v-if="template.isActive" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-green-100 text-green-800">
                Active
              </span>
              <span v-else class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-red-100 text-red-800">
                Inactive
              </span>
            </td>
            <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{{ formatDate(template.createdAt) }}</td>
            <td class="px-6 py-4 whitespace-nowrap text-sm font-medium">
              <button @click="editTemplate(template)" class="text-indigo-600 hover:text-indigo-900 mr-3">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
              <button @click="deleteTemplate(template)" class="text-red-600 hover:text-red-900">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Create/Edit Template Modal -->
    <div v-if="showTemplateModal" class="fixed z-10 inset-0 overflow-y-auto" aria-labelledby="modal-title" role="dialog" aria-modal="true">
      <div class="flex items-end justify-center min-h-screen pt-4 px-4 pb-20 text-center sm:block sm:p-0">
        <div class="fixed inset-0 bg-gray-500 bg-opacity-75 transition-opacity" aria-hidden="true"></div>

        <span class="hidden sm:inline-block sm:align-middle sm:h-screen" aria-hidden="true">&#8203;</span>

        <div class="inline-block align-bottom bg-white rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-4xl sm:w-full">
          <div class="bg-white px-4 pt-5 pb-4 sm:p-6 sm:pb-4">
            <div class="sm:flex sm:items-start">
              <div class="mt-3 text-center sm:mt-0 sm:ml-4 sm:text-left w-full">
                <h3 class="text-lg leading-6 font-medium text-gray-900" id="modal-title">
                  {{ editingTemplate ? 'Edit Template' : 'Create New Template' }}
                </h3>
                <div class="mt-4">
                  <div class="grid grid-cols-1 gap-y-6 gap-x-4 sm:grid-cols-6">
                    <div class="sm:col-span-6">
                      <label for="name" class="block text-sm font-medium text-gray-700">Template Name</label>
                      <div class="mt-1">
                        <input 
                          v-model="editedTemplate.name" 
                          type="text" 
                          id="name" 
                          class="p-2 shadow-sm focus:ring-indigo-500 focus:border-indigo-500 mt-1 block w-full sm:text-sm border border-gray-300 rounded-md"
                        >
                      </div>
                    </div>
                    
                    <div class="sm:col-span-6">
                      <label for="description" class="block text-sm font-medium text-gray-700">Description</label>
                      <div class="mt-1">
                        <textarea 
                          v-model="editedTemplate.description" 
                          id="description" 
                          rows="3"
                          class="p-2 shadow-sm focus:ring-indigo-500 focus:border-indigo-500 mt-1 block w-full sm:text-sm border border-gray-300 rounded-md"
                        ></textarea>
                      </div>
                    </div>
                    
                    <div class="sm:col-span-6">
                      <div class="flex items-center h-5">
                        <input 
                          v-model="editedTemplate.isActive" 
                          id="isActive" 
                          name="isActive" 
                          type="checkbox" 
                          class="focus:ring-indigo-500 h-4 w-4 text-indigo-600 border-gray-300 rounded"
                        >
                        <label for="isActive" class="ml-3 block text-sm font-medium text-gray-700">Active</label>
                      </div>
                    </div>
                  </div>
                  
                  <!-- Approval Steps Section -->
                  <div class="mt-8">
                    <div class="flex justify-between items-center mb-4">
                      <h4 class="text-lg font-medium text-gray-900">Approval Steps</h4>
                      <button 
                        @click="openStepDialog()" 
                        class="inline-flex items-center px-3 py-2 border border-transparent text-sm leading-4 font-medium rounded-md text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500"
                      >
                        <svg xmlns="http://www.w3.org/2000/svg" class="-ml-0.5 mr-2 h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
                        </svg>
                        Add Step
                      </button>
                    </div>
                    
                    <div class="bg-white shadow overflow-hidden sm:rounded-md">
                      <ul class="divide-y divide-gray-200">
                        <li v-for="step in editedTemplate.steps" :key="step.id">
                          <div class="px-4 py-4 sm:px-6 flex justify-between items-center">
                            <div class="flex items-center">
                              <div class="text-sm font-medium text-indigo-600 truncate">Step {{ step.stepNumber }}</div>
                              <div class="ml-2 flex items-center text-sm text-gray-500">
                                <span>Role: {{ step.approverRole }}</span>
                                <span v-if="step.approverUserId" class="ml-2">User: #{{ step.approverUserId }}</span>
                              </div>
                            </div>
                            <div class="flex items-center space-x-2">
                              <span v-if="step.required" class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                                Required
                              </span>
                              <span v-if="step.isParallel" class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                                Parallel
                              </span>
                              <button @click="editStep(step)" class="text-indigo-600 hover:text-indigo-900">
                                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                                </svg>
                              </button>
                              <button @click="deleteStep(step)" class="text-red-600 hover:text-red-900">
                                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                                </svg>
                              </button>
                            </div>
                          </div>
                        </li>
                      </ul>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="bg-gray-50 px-4 py-3 sm:px-6 sm:flex sm:flex-row-reverse">
            <button @click="saveTemplate" type="button" class="w-full inline-flex justify-center rounded-md border border-transparent shadow-sm px-4 py-2 bg-indigo-600 text-base font-medium text-white hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 sm:ml-3 sm:w-auto sm:text-sm">
              Save
            </button>
            <button @click="closeTemplateModal" type="button" class="mt-3 w-full inline-flex justify-center rounded-md border border-gray-300 shadow-sm px-4 py-2 bg-white text-base font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 sm:mt-0 sm:ml-3 sm:w-auto sm:text-sm">
              Cancel
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Create/Edit Step Modal -->
    <div v-if="showStepModal" class="fixed z-10 inset-0 overflow-y-auto" aria-labelledby="step-modal-title" role="dialog" aria-modal="true">
      <div class="flex items-end justify-center min-h-screen pt-4 px-4 pb-20 text-center sm:block sm:p-0">
        <div class="fixed inset-0 bg-gray-500 bg-opacity-75 transition-opacity" aria-hidden="true"></div>

        <span class="hidden sm:inline-block sm:align-middle sm:h-screen" aria-hidden="true">&#8203;</span>

        <div class="inline-block align-bottom bg-white rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-lg sm:w-full">
          <div class="bg-white px-4 pt-5 pb-4 sm:p-6 sm:pb-4">
            <div class="sm:flex sm:items-start">
              <div class="mt-3 text-center sm:mt-0 sm:ml-4 sm:text-left w-full">
                <h3 class="text-lg leading-6 font-medium text-gray-900" id="step-modal-title">
                  {{ editingStep ? 'Edit Step' : 'Create New Step' }}
                </h3>
                <div class="mt-4 grid grid-cols-1 gap-y-6 gap-x-4 sm:grid-cols-6">
                  <div class="sm:col-span-3">
                    <label for="stepNumber" class="block text-sm font-medium text-gray-700">Step Number</label>
                    <div class="mt-1">
                      <input 
                        v-model.number="editedStep.stepNumber" 
                        type="number" 
                        id="stepNumber" 
                        class="p-2 shadow-sm focus:ring-indigo-500 focus:border-indigo-500 mt-1 block w-full sm:text-sm border border-gray-300 rounded-md"
                      >
                    </div>
                  </div>
                  
                  <div class="sm:col-span-3">
                    <label for="approverRole" class="block text-sm font-medium text-gray-700">Approver Role</label>
                    <div class="mt-1">
                      <input 
                        v-model="editedStep.approverRole" 
                        type="text" 
                        id="approverRole" 
                        class="p-2 shadow-sm focus:ring-indigo-500 focus:border-indigo-500 mt-1 block w-full sm:text-sm border border-gray-300 rounded-md"
                      >
                    </div>
                  </div>
                  
                  <div class="sm:col-span-6">
                    <label for="approverUserId" class="block text-sm font-medium text-gray-700">Approver User ID (optional)</label>
                    <div class="mt-1">
                      <input 
                        v-model.number="editedStep.approverUserId" 
                        type="number" 
                        id="approverUserId" 
                        class="p-2 shadow-sm focus:ring-indigo-500 focus:border-indigo-500 mt-1 block w-full sm:text-sm border border-gray-300 rounded-md"
                        placeholder="Leave empty for role-based assignment"
                      >
                    </div>
                  </div>
                  
                  <div class="sm:col-span-3">
                    <div class="flex items-center h-5">
                      <input 
                        v-model="editedStep.required" 
                        id="required" 
                        name="required" 
                        type="checkbox" 
                        class="focus:ring-indigo-500 h-4 w-4 text-indigo-600 border-gray-300 rounded"
                      >
                      <label for="required" class="ml-3 block text-sm font-medium text-gray-700">Required</label>
                    </div>
                  </div>
                  
                  <div class="sm:col-span-3">
                    <div class="flex items-center h-5">
                      <input 
                        v-model="editedStep.isParallel" 
                        id="isParallel" 
                        name="isParallel" 
                        type="checkbox" 
                        class="focus:ring-indigo-500 h-4 w-4 text-indigo-600 border-gray-300 rounded"
                      >
                      <label for="isParallel" class="ml-3 block text-sm font-medium text-gray-700">Parallel Approval</label>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="bg-gray-50 px-4 py-3 sm:px-6 sm:flex sm:flex-row-reverse">
            <button @click="saveStep" type="button" class="w-full inline-flex justify-center rounded-md border border-transparent shadow-sm px-4 py-2 bg-indigo-600 text-base font-medium text-white hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 sm:ml-3 sm:w-auto sm:text-sm">
              Save
            </button>
            <button @click="closeStepModal" type="button" class="mt-3 w-full inline-flex justify-center rounded-md border border-gray-300 shadow-sm px-4 py-2 bg-white text-base font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 sm:mt-0 sm:ml-3 sm:w-auto sm:text-sm">
              Cancel
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import api from '@/services/api'

export default {
  name: 'TemplatesView',
  data() {
    return {
      search: '',
      loading: false,
      showTemplateModal: false,
      showStepModal: false,
      editingTemplate: null,
      editedTemplate: {
        id: 0,
        name: '',
        description: '',
        isActive: true,
        steps: []
      },
      editingStep: null,
      editedStep: {
        id: 0,
        stepNumber: 1,
        approverRole: '',
        approverUserId: null,
        required: true,
        isParallel: false
      },
      templates: [],
      snackbar: false,
      snackbarMessage: '',
      snackbarColor: 'success'
    }
  },
  mounted() {
    this.loadTemplates()
  },
  computed: {
    filteredTemplates() {
      if (!this.search) return this.templates;
      return this.templates.filter(template =>
        template.name.toLowerCase().includes(this.search.toLowerCase()) ||
        template.description.toLowerCase().includes(this.search.toLowerCase())
      );
    }
  },
  methods: {
    async loadTemplates() {
      this.loading = true
      try {
        const response = await api.getTemplates()
        this.templates = response.data
      } catch (error) {
        this.showSnackbar('Error loading templates: ' + error.message, 'error')
        console.error('Error loading templates:', error)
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
      this.editingTemplate = null;
      this.editedTemplate = {
        id: 0,
        name: '',
        description: '',
        isActive: true,
        steps: []
      };
      this.showTemplateModal = true;
    },

    async editTemplate(template) {
      this.loading = true
      try {
        // Load full template with steps
        const response = await api.getTemplateById(template.id)
        this.editingTemplate = { ...response.data }
        this.editedTemplate = { ...response.data }
        if (!this.editedTemplate.steps) {
          this.editedTemplate.steps = []
        }
        this.showTemplateModal = true
      } catch (error) {
        this.showSnackbar('Error loading template: ' + error.message, 'error')
        console.error('Error loading template:', error)
      } finally {
        this.loading = false
      }
    },

    async deleteTemplate(template) {
      if (confirm(`Are you sure you want to delete template "${template.name}"?`)) {
        this.loading = true
        try {
          await api.deleteTemplate(template.id)
          this.showSnackbar('Template deleted successfully', 'success')
          await this.loadTemplates()
        } catch (error) {
          this.showSnackbar('Error deleting template: ' + error.message, 'error')
          console.error('Error deleting template:', error)
        } finally {
          this.loading = false
        }
      }
    },

    closeTemplateModal() {
      this.showTemplateModal = false;
    },

    async saveTemplate() {
      if (!this.editedTemplate.name) {
        this.showSnackbar('Template name is required', 'error')
        return
      }

      this.loading = true
      try {
        if (this.editingTemplate) {
          // Update existing template
          await api.updateTemplate(this.editedTemplate.id, this.editedTemplate)
          this.showSnackbar('Template updated successfully', 'success')
        } else {
          // Create new template
          await api.createTemplate(this.editedTemplate)
          this.showSnackbar('Template created successfully', 'success')
        }
        this.closeTemplateModal()
        await this.loadTemplates()
      } catch (error) {
        this.showSnackbar('Error saving template: ' + error.message, 'error')
        console.error('Error saving template:', error)
      } finally {
        this.loading = false
      }
    },

    openStepDialog(step = null) {
      if (step) {
        this.editingStep = { ...step };
        this.editedStep = { ...step };
      } else {
        this.editingStep = null;
        this.editedStep = {
          id: 0,
          stepNumber: this.editedTemplate.steps.length + 1,
          approverRole: '',
          approverUserId: null,
          required: true,
          isParallel: false
        };
      }
      this.showStepModal = true;
    },

    closeStepModal() {
      this.showStepModal = false;
    },

    async saveStep() {
      if (!this.editedStep.approverRole) {
        this.showSnackbar('Approver role is required', 'error')
        return
      }

      try {
        if (this.editingStep) {
          // Update existing step via API
          await api.updateTemplateStep(
            this.editedTemplate.id,
            this.editedStep.id,
            this.editedStep
          )
          // Update local data
          const index = this.editedTemplate.steps.findIndex(s => s.id === this.editingStep.id);
          if (index !== -1) {
            this.editedTemplate.steps[index] = { ...this.editedStep };
          }
          this.showSnackbar('Step updated successfully', 'success')
        } else {
          // Add new step via API
          const response = await api.addTemplateStep(
            this.editedTemplate.id,
            this.editedStep
          )
          this.editedTemplate.steps.push(response.data)
          this.showSnackbar('Step added successfully', 'success')
        }
        this.closeStepModal()
      } catch (error) {
        this.showSnackbar('Error saving step: ' + error.message, 'error')
        console.error('Error saving step:', error)
      }
    },

    editStep(step) {
      this.openStepDialog(step);
    },

    async deleteStep(step) {
      if (confirm('Are you sure you want to delete this step?')) {
        try {
          await api.deleteTemplateStep(this.editedTemplate.id, step.id)
          this.editedTemplate.steps = this.editedTemplate.steps.filter(s => s.id !== step.id);
          this.showSnackbar('Step deleted successfully', 'success')
        } catch (error) {
          this.showSnackbar('Error deleting step: ' + error.message, 'error')
          console.error('Error deleting step:', error)
        }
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