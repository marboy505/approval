// src/services/api.js
import axios from 'axios'

const API_BASE_URL = process.env.VUE_APP_API_URL || 'http://localhost:5000/api'

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor to add auth token
apiClient.interceptors.request.use(
  config => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  error => {
    return Promise.reject(error)
  }
)

// Response interceptor to handle auth errors
apiClient.interceptors.response.use(
  response => response,
  error => {
    if (error.response && error.response.status === 401) {
      // Clear auth data and redirect to login
      localStorage.removeItem('token')
      // In a real app, you would redirect to login page
    }
    return Promise.reject(error)
  }
)

export default {
  // Approval Requests
  getApprovals() {
    return apiClient.get('/approvals')
  },

  getApprovalById(id) {
    return apiClient.get(`/approvals/${id}`)
  },

  createApproval(approval) {
    return apiClient.post('/approvals', approval)
  },

  approveStep(requestId, stepId, data) {
    return apiClient.post(`/approvals/${requestId}/steps/${stepId}/approve`, data)
  },

  rejectStep(requestId, stepId, data) {
    return apiClient.post(`/approvals/${requestId}/steps/${stepId}/reject`, data)
  },

  cancelRequest(id, data) {
    return apiClient.put(`/approvals/${id}/cancel`, data)
  },

  getApprovalsForUser(userId) {
    return apiClient.get(`/approvals/user/${userId}`)
  },

  getApprovalSteps(requestId) {
    return apiClient.get(`/approvals/${requestId}/steps`)
  },

  // Templates
  getTemplates() {
    return apiClient.get('/templates')
  },

  getTemplateById(id) {
    return apiClient.get(`/templates/${id}`)
  },

  createTemplate(template) {
    return apiClient.post('/templates', template)
  },

  updateTemplate(id, template) {
    return apiClient.put(`/templates/${id}`, template)
  },

  deleteTemplate(id) {
    return apiClient.delete(`/templates/${id}`)
  },

  addTemplateStep(templateId, step) {
    return apiClient.post(`/templates/${templateId}/steps`, step)
  },

  updateTemplateStep(templateId, stepId, step) {
    return apiClient.put(`/templates/${templateId}/steps/${stepId}`, step)
  },

  deleteTemplateStep(templateId, stepId) {
    return apiClient.delete(`/templates/${templateId}/steps/${stepId}`)
  },

  // Users
  getUsers() {
    return apiClient.get('/user')
  },

  getUserById(id) {
    return apiClient.get(`/user/${id}`)
  },

  createUser(user) {
    return apiClient.post('/user/register', user)
  },

  registerUser(userData) {
    return apiClient.post('/user/register', userData)
  },

  updateUser(id, user) {
    return apiClient.put(`/user/${id}`, user)
  },

  deleteUser(id) {
    return apiClient.delete(`/user/${id}`)
  },

  loginUser(credentials) {
    return apiClient.post('/user/login', credentials)
  },

  // Applications
  getApplications() {
    return apiClient.get('/applications')
  },

  getApplicationById(id) {
    return apiClient.get(`/applications/${id}`)
  },

  createApplication(application) {
    return apiClient.post('/applications', application)
  },

  updateApplication(id, application) {
    return apiClient.put(`/applications/${id}`, application)
  },

  deleteApplication(id) {
    return apiClient.delete(`/applications/${id}`)
  },

  // BPM - Workflow
  startWorkflow(data) {
    return apiClient.post('/bpm/start', data)
  },

  submitDecision(stepId, data) {
    return apiClient.post(`/bpm/steps/${stepId}/submit`, data)
  },

  getMyTasks(userId) {
    return apiClient.get(`/bpm/tasks?userId=${userId}`)
  },

  getTaskCount(userId) {
    return apiClient.get(`/bpm/tasks/count?userId=${userId}`)
  },

  getApprovalHistory(requestId) {
    return apiClient.get(`/bpm/requests/${requestId}/history`)
  },

  cancelRequestBpm(requestId, data) {
    return apiClient.post(`/bpm/requests/${requestId}/cancel`, data)
  },

  // Workflow Rules
  getWorkflowRules(applicationId = null) {
    const params = applicationId ? `?applicationId=${applicationId}` : ''
    return apiClient.get(`/workflowrule${params}`)
  },

  getWorkflowRule(id) {
    return apiClient.get(`/workflowrule/${id}`)
  },

  createWorkflowRule(data) {
    return apiClient.post('/workflowrule', data)
  },

  updateWorkflowRule(id, data) {
    return apiClient.put(`/workflowrule/${id}`, data)
  },

  deleteWorkflowRule(id) {
    return apiClient.delete(`/workflowrule/${id}`)
  },

  // Roles
  getRoles() {
    return apiClient.get('/role')
  },

  getRoleById(id) {
    return apiClient.get(`/role/${id}`)
  },

  createRole(data) {
    return apiClient.post('/role', data)
  },

  updateRole(id, data) {
    return apiClient.put(`/role/${id}`, data)
  },

  deleteRole(id) {
    return apiClient.delete(`/role/${id}`)
  },

  assignRoleToUser(roleId, userId) {
    return apiClient.post(`/role/${roleId}/users/${userId}`)
  },

  removeRoleFromUser(roleId, userId) {
    return apiClient.delete(`/role/${roleId}/users/${userId}`)
  },

  getRoleUsers(roleId) {
    return apiClient.get(`/role/${roleId}/users`)
  },

  // Approval Groups
  getApprovalGroups() {
    return apiClient.get('/approvalgroup')
  },

  getApprovalGroupById(id) {
    return apiClient.get(`/approvalgroup/${id}`)
  },

  createApprovalGroup(data) {
    return apiClient.post('/approvalgroup', data)
  },

  updateApprovalGroup(id, data) {
    return apiClient.put(`/approvalgroup/${id}`, data)
  },

  deleteApprovalGroup(id) {
    return apiClient.delete(`/approvalgroup/${id}`)
  },

  addMemberToGroup(groupId, userId) {
    return apiClient.post(`/approvalgroup/${groupId}/members/${userId}`)
  },

  removeMemberFromGroup(groupId, userId) {
    return apiClient.delete(`/approvalgroup/${groupId}/members/${userId}`)
  },

  getGroupMembers(groupId) {
    return apiClient.get(`/approvalgroup/${groupId}/members`)
  },

  // Dashboard
  getDashboardStats(userId) {
    return apiClient.get(`/dashboard/stats?userId=${userId}`)
  },

  getRecentApprovals(userId, limit = 5) {
    return apiClient.get(`/dashboard/recent-approvals?userId=${userId}&limit=${limit}`)
  },

  getMyDashboardTasks(userId) {
    return apiClient.get(`/dashboard/my-tasks?userId=${userId}`)
  }
}