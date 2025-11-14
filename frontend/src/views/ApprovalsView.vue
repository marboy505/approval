<template>
  <div class="p-6">
    <div class="mb-6 flex justify-between items-center">
      <div>
        <h1 class="text-2xl font-bold text-gray-900">Approvals</h1>
        <p class="mt-1 text-sm text-gray-500">Manage approval requests and workflows</p>
      </div>
      <button class="bg-indigo-600 text-white px-4 py-2 rounded-md text-sm font-medium hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500">
        New Request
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
                placeholder="Search approvals...">
            </div>
          </div>
          <div class="flex space-x-2">
            <select class="block w-full pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500 sm:text-sm rounded-md">
              <option>All Status</option>
              <option>Pending</option>
              <option>Approved</option>
              <option>Rejected</option>
            </select>
            <select class="block w-full pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-indigo-500 focus:border-indigo-500 sm:text-sm rounded-md">
              <option>All Applications</option>
              <option>CRM System</option>
              <option>Finance System</option>
              <option>Manufacturing</option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <!-- Approvals Table -->
    <div class="bg-white shadow overflow-hidden sm:rounded-lg">
      <table class="min-w-full divide-y divide-gray-200">
        <thead class="bg-gray-50">
          <tr>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">ID</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Title</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Status</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Requester</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Created</th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Actions</th>
          </tr>
        </thead>
        <tbody class="bg-white divide-y divide-gray-200">
          <tr v-for="approval in filteredApprovals" :key="approval.id">
            <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">#{{ approval.id }}</td>
            <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{{ approval.title }}</td>
            <td class="px-6 py-4 whitespace-nowrap">
              <span :class="getStatusClass(approval.status)" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full">
                {{ approval.status }}
              </span>
            </td>
            <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{{ approval.requester.fullName }}</td>
            <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{{ formatDate(approval.createdAt) }}</td>
            <td class="px-6 py-4 whitespace-nowrap text-sm font-medium">
              <button @click="viewApproval(approval)" class="text-indigo-600 hover:text-indigo-900 mr-3">
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                </svg>
              </button>
              <button 
                v-if="approval.status === 'pending'" 
                @click="approveRequest(approval)" 
                class="text-green-600 hover:text-green-900 mr-3"
              >
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                </svg>
              </button>
              <button 
                v-if="approval.status === 'pending'" 
                @click="rejectRequest(approval)" 
                class="text-red-600 hover:text-red-900"
              >
                <svg xmlns="http://www.w3.org/2000/svg" class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
                </svg>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
      
      <!-- Pagination -->
      <div class="bg-white px-4 py-3 flex items-center justify-between border-t border-gray-200 sm:px-6">
        <div class="flex-1 flex justify-between sm:hidden">
          <a href="#" class="relative inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50">Previous</a>
          <a href="#" class="ml-3 relative inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50">Next</a>
        </div>
        <div class="hidden sm:flex-1 sm:flex sm:items-center sm:justify-between">
          <div>
            <p class="text-sm text-gray-700">
              Showing <span class="font-medium">1</span> to <span class="font-medium">10</span> of <span class="font-medium">20</span> results
            </p>
          </div>
          <div>
            <nav class="relative z-0 inline-flex rounded-md shadow-sm -space-x-px" aria-label="Pagination">
              <a href="#" class="relative inline-flex items-center px-2 py-2 rounded-l-md border border-gray-300 bg-white text-sm font-medium text-gray-500 hover:bg-gray-50">
                <span class="sr-only">Previous</span>
                <svg class="h-5 w-5" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true">
                  <path fill-rule="evenodd" d="M12.707 5.293a1 1 0 010 1.414L9.414 10l3.293 3.293a1 1 0 01-1.414 1.414l-4-4a1 1 0 010-1.414l4-4a1 1 0 011.414 0z" clip-rule="evenodd" />
                </svg>
              </a>
              <a href="#" class="relative inline-flex items-center px-4 py-2 border border-gray-300 bg-white text-sm font-medium text-gray-700 hover:bg-gray-50">1</a>
              <a href="#" class="relative inline-flex items-center px-4 py-2 border border-gray-300 bg-white text-sm font-medium text-gray-700 hover:bg-gray-50">2</a>
              <a href="#" class="relative inline-flex items-center px-4 py-2 border border-gray-300 bg-white text-sm font-medium text-gray-700 hover:bg-gray-50">3</a>
              <a href="#" class="relative inline-flex items-center px-2 py-2 rounded-r-md border border-gray-300 bg-white text-sm font-medium text-gray-500 hover:bg-gray-50">
                <span class="sr-only">Next</span>
                <svg class="h-5 w-5" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true">
                  <path fill-rule="evenodd" d="M7.293 14.707a1 1 0 010-1.414L10.586 10 7.293 6.707a1 1 0 011.414-1.414l4 4a1 1 0 010 1.414l-4 4a1 1 0 01-1.414 0z" clip-rule="evenodd" />
                </svg>
              </a>
            </nav>
          </div>
        </div>
      </div>
    </div>

    <!-- View Approval Modal -->
    <div v-if="selectedApproval" class="fixed z-10 inset-0 overflow-y-auto" aria-labelledby="modal-title" role="dialog" aria-modal="true">
      <div class="flex items-end justify-center min-h-screen pt-4 px-4 pb-20 text-center sm:block sm:p-0">
        <div class="fixed inset-0 bg-gray-500 bg-opacity-75 transition-opacity" aria-hidden="true"></div>

        <span class="hidden sm:inline-block sm:align-middle sm:h-screen" aria-hidden="true">&#8203;</span>

        <div class="inline-block align-bottom bg-white rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-4xl sm:w-full">
          <div class="bg-white px-4 pt-5 pb-4 sm:p-6 sm:pb-4">
            <div class="sm:flex sm:items-start">
              <div class="mt-3 text-center sm:mt-0 sm:ml-4 sm:text-left w-full">
                <h3 class="text-lg leading-6 font-medium text-gray-900" id="modal-title">
                  {{ selectedApproval.title }}
                </h3>
                <div class="mt-2">
                  <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-6">
                    <div>
                      <p class="text-sm text-gray-500">ID</p>
                      <p class="mt-1 text-sm text-gray-900">#{{ selectedApproval.id }}</p>
                    </div>
                    <div>
                      <p class="text-sm text-gray-500">Status</p>
                      <div class="mt-1">
                        <span :class="getStatusClass(selectedApproval.status)" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full">
                          {{ selectedApproval.status }}
                        </span>
                      </div>
                    </div>
                    <div class="md:col-span-2">
                      <p class="text-sm text-gray-500">Description</p>
                      <p class="mt-1 text-sm text-gray-900">{{ selectedApproval.description }}</p>
                    </div>
                    <div>
                      <p class="text-sm text-gray-500">Created Date</p>
                      <p class="mt-1 text-sm text-gray-900">{{ formatDate(selectedApproval.createdAt) }}</p>
                    </div>
                    <div>
                      <p class="text-sm text-gray-500">Requester</p>
                      <p class="mt-1 text-sm text-gray-900">{{ selectedApproval.requester.fullName }}</p>
                    </div>
                  </div>

                  <!-- Approval Steps Timeline -->
                  <div class="border-t border-gray-200 pt-6">
                    <h4 class="text-lg font-medium text-gray-900 mb-4">Approval Steps</h4>
                    <ol class="relative border-l border-gray-200"> 
                      <li v-for="(step, index) in selectedApproval.steps" :key="index" class="mb-10 ml-4">
                        <div class="absolute w-3 h-3 bg-gray-200 rounded-full mt-1.5 -left-1.5"></div>
                        <h3 class="text-lg font-semibold text-gray-900">Step {{ step.stepNumber }}: {{ step.approverRole || 'Unassigned' }}</h3>
                        <p class="text-sm text-gray-500">{{ step.approverRole || 'Unassigned' }}</p>
                        <p class="text-sm text-gray-500 mt-1">
                          <span :class="getStepStatusClass(step.status)" class="px-2 inline-flex text-xs leading-5 font-semibold rounded-full">
                            {{ step.status }}
                          </span>
                          <span v-if="step.approvedAt"> on {{ formatDate(step.approvedAt) }}</span>
                        </p>
                        <p v-if="step.comment" class="text-sm text-gray-500 mt-1">Comment: {{ step.comment }}</p>
                      </li>
                    </ol>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="bg-gray-50 px-4 py-3 sm:px-6 sm:flex sm:flex-row-reverse">
            <button @click="closeModal" type="button" class="mt-3 w-full inline-flex justify-center rounded-md border border-gray-300 shadow-sm px-4 py-2 bg-white text-base font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 sm:mt-0 sm:ml-3 sm:w-auto sm:text-sm">
              Close
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'ApprovalsView',
  data() {
    return {
      search: '',
      selectedApproval: null,
      approvals: [
        { 
          id: 1, 
          title: 'Invoice Date Change Request', 
          status: 'approved', 
          description: 'Request to change invoice date',
          requester: { fullName: 'John Doe' },
          createdAt: '2023-01-15T10:30:00Z',
          steps: [
            { stepNumber: 1, approverRole: 'Finance Manager', status: 'approved', approvedAt: '2023-01-15T11:00:00Z', comment: 'Approved' },
            { stepNumber: 2, approverRole: 'Director', status: 'approved', approvedAt: '2023-01-15T12:00:00Z', comment: 'Final approval' }
          ]
        },
        { 
          id: 2, 
          title: 'Margin Change Request', 
          status: 'pending', 
          description: 'Request to adjust margin in quotation',
          requester: { fullName: 'Jane Smith' },
          createdAt: '2023-01-16T09:15:00Z',
          steps: [
            { stepNumber: 1, approverRole: 'Sales Manager', status: 'approved', approvedAt: '2023-01-16T10:00:00Z', comment: 'Sales approved' },
            { stepNumber: 2, approverRole: 'Finance Manager', status: 'pending', comment: null }
          ]
        },
        { 
          id: 3, 
          title: 'Purchase Request', 
          status: 'rejected', 
          description: 'New equipment purchase request',
          requester: { fullName: 'Bob Johnson' },
          createdAt: '2023-01-17T14:20:00Z',
          steps: [
            { stepNumber: 1, approverRole: 'Department Head', status: 'approved', approvedAt: '2023-01-17T15:00:00Z', comment: 'Department approved' },
            { stepNumber: 2, approverRole: 'Finance Manager', status: 'rejected', approvedAt: '2023-01-17T16:00:00Z', comment: 'Budget exceeded' }
          ]
        }
      ]
    }
  },
  computed: {
    filteredApprovals() {
      if (!this.search) return this.approvals;
      return this.approvals.filter(approval => 
        approval.title.toLowerCase().includes(this.search.toLowerCase()) ||
        approval.description.toLowerCase().includes(this.search.toLowerCase()) ||
        approval.requester.fullName.toLowerCase().includes(this.search.toLowerCase())
      );
    }
  },
  methods: {
    getStatusClass(status) {
      switch(status) {
        case 'approved':
          return 'bg-green-100 text-green-800';
        case 'rejected':
          return 'bg-red-100 text-red-800';
        case 'pending':
          return 'bg-yellow-100 text-yellow-800';
        case 'cancelled':
          return 'bg-gray-100 text-gray-800';
        default:
          return 'bg-blue-100 text-blue-800';
      }
    },
    
    getStepStatusClass(status) {
      switch(status) {
        case 'approved':
          return 'bg-green-100 text-green-800';
        case 'rejected':
          return 'bg-red-100 text-red-800';
        case 'pending':
          return 'bg-yellow-100 text-yellow-800';
        case 'skipped':
          return 'bg-gray-100 text-gray-800';
        default:
          return 'bg-blue-100 text-blue-800';
      }
    },
    
    formatDate(dateString) {
      if (!dateString) return '';
      const date = new Date(dateString);
      return date.toLocaleDateString();
    },
    
    viewApproval(approval) {
      this.selectedApproval = approval;
    },
    
    closeModal() {
      this.selectedApproval = null;
    },
    
    approveRequest(approval) {
      // In real application, make API call
      alert(`Approving request: ${approval.title}`);
    },
    
    rejectRequest(approval) {
      // In real application, make API call
      alert(`Rejecting request: ${approval.title}`);
    }
  }
}
</script>