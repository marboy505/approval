<template>
  <div class="max-w-4xl mx-auto px-4 py-8">
    <div class="mb-8">
      <h1 class="text-3xl font-bold text-gray-900 mb-2">Matrix Authority Documentation</h1>
      <p class="text-gray-600">Complete guide to using the approval workflow system</p>
    </div>

    <div class="bg-white shadow rounded-lg p-6 mb-8">
      <h2 class="text-xl font-semibold text-gray-800 mb-4">About Matrix Authority</h2>
      <p class="text-gray-600 mb-4">
        Matrix Authority is a centralized approval workflow management system that allows multiple applications 
        (CRM, Finance, Manufacturing, etc.) to use a unified and standardized approval system.
      </p>
      <p class="text-gray-600">
        This system provides a single point of control for approvals across all business processes, 
        improving efficiency and governance.
      </p>
    </div>

    <div class="grid grid-cols-1 md:grid-cols-2 gap-6 mb-8">
      <div class="bg-white shadow rounded-lg p-6">
        <h3 class="text-lg font-semibold text-gray-800 mb-3">Key Features</h3>
        <ul class="space-y-2 text-gray-600">
          <li class="flex items-start">
            <svg class="h-5 w-5 text-green-500 mr-2 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            <span>Multi-step approval workflows (Sequential and Parallel)</span>
          </li>
          <li class="flex items-start">
            <svg class="h-5 w-5 text-green-500 mr-2 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            <span>Reusable templates for consistent processes</span>
          </li>
          <li class="flex items-start">
            <svg class="h-5 w-5 text-green-500 mr-2 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            <span>Real-time webhook notifications</span>
          </li>
          <li class="flex items-start">
            <svg class="h-5 w-5 text-green-500 mr-2 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            <span>JWT-based secure authentication</span>
          </li>
          <li class="flex items-start">
            <svg class="h-5 w-5 text-green-500 mr-2 mt-0.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            <span>Role-based authorization</span>
          </li>
        </ul>
      </div>

      <div class="bg-white shadow rounded-lg p-6">
        <h3 class="text-lg font-semibold text-gray-800 mb-3">Supported Workflows</h3>
        <div class="space-y-3">
          <div class="border-l-4 border-blue-500 pl-4 py-1">
            <h4 class="font-medium text-gray-800">CRM & Estimator</h4>
            <p class="text-sm text-gray-600">TOP, Margin, Quotation, BPO, PO, DJO</p>
          </div>
          <div class="border-l-4 border-green-500 pl-4 py-1">
            <h4 class="font-medium text-gray-800">Finance</h4>
            <p class="text-sm text-gray-600">Bank Transfer, Journal, Invoice Date</p>
          </div>
          <div class="border-l-4 border-purple-500 pl-4 py-1">
            <h4 class="font-medium text-gray-800">PPC</h4>
            <p class="text-sm text-gray-600">Purchase Request</p>
          </div>
          <div class="border-l-4 border-yellow-500 pl-4 py-1">
            <h4 class="font-medium text-gray-800">Engineering</h4>
            <p class="text-sm text-gray-600">BOM List, BOQ Quotation</p>
          </div>
        </div>
      </div>
    </div>

    <div class="bg-white shadow rounded-lg p-6 mb-8">
      <h2 class="text-xl font-semibold text-gray-800 mb-4">How to Use the System</h2>
      
      <div class="mb-6">
        <h3 class="text-lg font-medium text-gray-800 mb-2">For Requesters</h3>
        <ol class="list-decimal list-inside space-y-2 text-gray-600">
          <li>Create a new approval request by selecting the appropriate template</li>
          <li>Fill in the required information for your request</li>
          <li>Submit the request for approval</li>
          <li>Monitor the status of your request in the 'My Requests' section</li>
          <li>Receive notifications when your request is approved or requires additional action</li>
        </ol>
      </div>

      <div class="mb-6">
        <h3 class="text-lg font-medium text-gray-800 mb-2">For Approvers</h3>
        <ol class="list-decimal list-inside space-y-2 text-gray-600">
          <li>Check the 'My Tasks' section for pending approvals</li>
          <li>Click on an approval to review the details</li>
          <li>You can approve or reject the request</li>
          <li>Add comments to provide feedback or justification</li>
          <li>Remember to log out when using shared computers</li>
        </ol>
      </div>

      <div>
        <h3 class="text-lg font-medium text-gray-800 mb-2">For Administrators</h3>
        <ol class="list-decimal list-inside space-y-2 text-gray-600">
          <li>Manage users and assign appropriate roles and permissions</li>
          <li>Create and maintain approval templates</li>
          <li>Configure workflow rules for dynamic approval processes</li>
          <li>Monitor overall system usage and approval metrics</li>
          <li>Configure applications that integrate with Matrix Authority</li>
        </ol>
      </div>
    </div>

    <div class="bg-white shadow rounded-lg p-6 mb-8">
      <h2 class="text-xl font-semibold text-gray-800 mb-4">Approval Types Explained</h2>
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div class="border rounded-lg p-4">
          <h3 class="font-medium text-blue-700 mb-2">Sequential Approval</h3>
          <p class="text-gray-600 text-sm">
            Approvals happen one after another. For example: Manager → Director → CEO. 
            Each step must be approved before the next step begins.
          </p>
        </div>
        <div class="border rounded-lg p-4">
          <h3 class="font-medium text-green-700 mb-2">Parallel Approval</h3>
          <p class="text-gray-600 text-sm">
            Multiple approvers can approve simultaneously. For example: Both Finance Manager 
            and Finance Director must approve, but they can do so in any order.
          </p>
        </div>
        <div class="border rounded-lg p-4">
          <h3 class="font-medium text-purple-700 mb-2">Role-based Approval</h3>
          <p class="text-gray-600 text-sm">
            Any person with a specific role can approve. For example: Any "Finance Manager" 
            can approve the request.
          </p>
        </div>
        <div class="border rounded-lg p-4">
          <h3 class="font-medium text-yellow-700 mb-2">Group-based Approval</h3>
          <p class="text-gray-600 text-sm">
            Any member of an approval group can approve. For example: Any member of the 
            "Budget Committee" can approve budget requests.
          </p>
        </div>
      </div>
    </div>

    <div class="bg-white shadow rounded-lg p-6">
      <h2 class="text-xl font-semibold text-gray-800 mb-4">Technical Integration</h2>
      <div class="space-y-4 text-gray-600">
        <p>
          Matrix Authority provides APIs for integration with external systems. The system uses 
          webhooks to notify external applications when approval statuses change.
        </p>
        <p>
          For detailed API documentation, please refer to the <code class="bg-gray-100 px-1 rounded">API_DOCUMENTATION.md</code> file 
          in the project repository or access it through the API endpoint at <code class="bg-gray-100 px-1 rounded">/swagger</code> when the backend is running.
        </p>
        <div class="mt-4 p-4 bg-blue-50 rounded-lg">
          <h3 class="font-medium text-blue-800 mb-2">Need Help?</h3>
          <p class="text-sm">
            If you have questions about using Matrix Authority or need technical support, 
            please contact the IT department. You can also refer to the implementation 
            documentation in the project repository.
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'DocumentationView',
  mounted() {
    // Update document title
    document.title = 'Documentation - Matrix Authority';
  }
}
</script>