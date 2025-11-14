/**
 * Matrix Authority Integration SDK (JavaScript/Node.js)
 * SDK untuk integrasi aplikasi eksternal dengan Matrix Authority Approval System
 */

const axios = require('axios');

class MatrixAuthorityClient {
    /**
     * @param {string} baseUrl - Base URL Matrix Authority API
     * @param {string} apiKey - API Key untuk autentikasi
     */
    constructor(baseUrl, apiKey) {
        this.baseUrl = baseUrl.replace(/\/$/, '');
        this.apiKey = apiKey;
        this.client = axios.create({
            baseURL: this.baseUrl,
            headers: {
                'X-API-Key': apiKey,
                'Content-Type': 'application/json'
            }
        });
    }

    /**
     * Membuat approval request baru
     * @param {Object} request - Data approval request
     * @param {number} request.applicationId - ID aplikasi yang terdaftar
     * @param {string} request.requestId - ID request dari aplikasi eksternal
     * @param {string} request.title - Judul approval
     * @param {string} request.description - Deskripsi approval
     * @param {number} request.templateId - ID template approval
     * @param {number} request.requesterUserId - ID user yang request
     * @param {Object} request.data - Data custom (JSON)
     * @returns {Promise<Object>} Approval request yang telah dibuat
     */
    async createApprovalRequest(request) {
        try {
            const response = await this.client.post('/api/approval', {
                applicationId: request.applicationId,
                requestId: request.requestId,
                title: request.title,
                description: request.description,
                templateId: request.templateId,
                requesterUserId: request.requesterUserId,
                data: request.data
            });
            return response.data;
        } catch (error) {
            throw this._handleError(error);
        }
    }

    /**
     * Mendapatkan status approval request
     * @param {number} approvalRequestId - ID approval request
     * @returns {Promise<Object>} Detail approval request
     */
    async getApprovalRequest(approvalRequestId) {
        try {
            const response = await this.client.get(`/api/approval/${approvalRequestId}`);
            return response.data;
        } catch (error) {
            throw this._handleError(error);
        }
    }

    /**
     * Mendapatkan semua approval requests
     * @returns {Promise<Array>} List approval requests
     */
    async getAllApprovalRequests() {
        try {
            const response = await this.client.get('/api/approval');
            return response.data;
        } catch (error) {
            throw this._handleError(error);
        }
    }

    /**
     * Cancel approval request
     * @param {number} approvalRequestId - ID approval request
     * @returns {Promise<Object>} Approval request yang telah di-cancel
     */
    async cancelApprovalRequest(approvalRequestId) {
        try {
            const response = await this.client.put(`/api/approval/${approvalRequestId}/cancel`);
            return response.data;
        } catch (error) {
            throw this._handleError(error);
        }
    }

    /**
     * Mendapatkan steps dari approval request
     * @param {number} approvalRequestId - ID approval request
     * @returns {Promise<Array>} List approval steps
     */
    async getApprovalSteps(approvalRequestId) {
        try {
            const response = await this.client.get(`/api/approval/${approvalRequestId}/steps`);
            return response.data;
        } catch (error) {
            throw this._handleError(error);
        }
    }

    /**
     * Handler untuk webhook callback
     * Gunakan di endpoint aplikasi Anda untuk menerima notifikasi
     * @param {Object} webhookPayload - Payload dari Matrix Authority
     * @returns {Object} Parsed webhook data
     */
    parseWebhookPayload(webhookPayload) {
        return {
            eventType: webhookPayload.eventType,
            timestamp: new Date(webhookPayload.timestamp),
            approvalRequestId: webhookPayload.data.approvalRequestId,
            requestId: webhookPayload.data.requestId,
            applicationId: webhookPayload.data.applicationId,
            status: webhookPayload.data.status,
            title: webhookPayload.data.title,
            description: webhookPayload.data.description,
            currentStep: webhookPayload.data.currentStep,
            totalSteps: webhookPayload.data.totalSteps,
            customData: webhookPayload.data.customData,
            steps: webhookPayload.data.steps,
            createdAt: new Date(webhookPayload.data.createdAt),
            updatedAt: new Date(webhookPayload.data.updatedAt)
        };
    }

    _handleError(error) {
        if (error.response) {
            // Server responded with error
            return new Error(`Matrix Authority API Error: ${error.response.status} - ${JSON.stringify(error.response.data)}`);
        } else if (error.request) {
            // Request made but no response
            return new Error('Matrix Authority API: No response received');
        } else {
            // Error in setting up request
            return new Error(`Matrix Authority API: ${error.message}`);
        }
    }
}

module.exports = MatrixAuthorityClient;

// ==================== USAGE EXAMPLE ====================
/*

// 1. Initialize client
const MatrixAuthorityClient = require('./matrix-authority-sdk');
const client = new MatrixAuthorityClient('http://localhost:5000', 'your-api-key');

// 2. Create approval request
const approvalRequest = await client.createApprovalRequest({
    applicationId: 1,  // ID aplikasi Manufacturing yang terdaftar
    requestId: 'MFG-REQ-001',  // ID dari sistem Manufacturing
    title: 'Approval Purchase Request - Material A',
    description: 'Purchase Request untuk Material A sebanyak 100 units',
    templateId: 1,  // ID template PR Approval
    requesterUserId: 5,
    data: {
        materialName: 'Material A',
        quantity: 100,
        estimatedPrice: 10000000
    }
});

console.log('Approval created:', approvalRequest);

// 3. Check status
const status = await client.getApprovalRequest(approvalRequest.id);
console.log('Current status:', status.status);

// 4. Webhook handler (Express.js example)
app.post('/webhook/approval', (req, res) => {
    const webhook = client.parseWebhookPayload(req.body);

    console.log('Received webhook:', webhook);

    if (webhook.status === 'approved') {
        // Process approved request
        processApprovedRequest(webhook.requestId, webhook.customData);
    } else if (webhook.status === 'rejected') {
        // Handle rejected request
        handleRejectedRequest(webhook.requestId);
    }

    res.status(200).send('OK');
});

*/
