using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Services;
using MatrixAuthority.API.Models.DTOs;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BpmController : ControllerBase
    {
        private readonly IBpmService _bpmService;
        private readonly ITaskService _taskService;

        public BpmController(IBpmService bpmService, ITaskService taskService)
        {
            _bpmService = bpmService;
            _taskService = taskService;
        }

        /// <summary>
        /// Start workflow approval (Oracle BPM style)
        /// POST /api/bpm/start
        /// </summary>
        [HttpPost("start")]
        public async Task<IActionResult> StartWorkflow([FromBody] StartWorkflowRequest request)
        {
            try
            {
                var result = await _bpmService.StartWorkflowAsync(
                    request.ApplicationId,
                    request.TransactionType,
                    request.TransactionId,
                    request.RequesterUserId,
                    request.Payload
                );

                return Ok(new
                {
                    success = true,
                    data = result,
                    message = "Workflow started successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Submit decision (Approve/Reject)
        /// POST /api/bpm/steps/{stepId}/submit
        /// </summary>
        [HttpPost("steps/{stepId}/submit")]
        public async Task<IActionResult> SubmitDecision(int stepId, [FromBody] SubmitDecisionRequest request)
        {
            try
            {
                var result = await _bpmService.SubmitDecisionAsync(
                    stepId,
                    request.UserId,
                    request.Action,
                    request.Comment
                );

                return Ok(new
                {
                    success = true,
                    data = result,
                    message = $"Step {request.Action.ToLower()}d successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Get My Tasks (Pending approvals untuk user)
        /// GET /api/bpm/tasks?userId={userId}
        /// </summary>
        [HttpGet("tasks")]
        public async Task<IActionResult> GetMyTasks([FromQuery] int userId)
        {
            try
            {
                var tasks = await _taskService.GetMyTasksAsync(userId);

                return Ok(new
                {
                    success = true,
                    data = tasks,
                    count = tasks.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Task Count
        /// GET /api/bpm/tasks/count?userId={userId}
        /// </summary>
        [HttpGet("tasks/count")]
        public async Task<IActionResult> GetTaskCount([FromQuery] int userId)
        {
            try
            {
                var count = await _taskService.GetMyTaskCountAsync(userId);

                return Ok(new
                {
                    success = true,
                    count = count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Get Approval History
        /// GET /api/bpm/requests/{requestId}/history
        /// </summary>
        [HttpGet("requests/{requestId}/history")]
        public async Task<IActionResult> GetHistory(int requestId)
        {
            try
            {
                var history = await _bpmService.GetApprovalHistoryAsync(requestId);

                return Ok(new
                {
                    success = true,
                    data = history
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Cancel Request
        /// POST /api/bpm/requests/{requestId}/cancel
        /// </summary>
        [HttpPost("requests/{requestId}/cancel")]
        public async Task<IActionResult> CancelRequest(int requestId, [FromBody] CancelRequestRequest request)
        {
            try
            {
                var result = await _bpmService.CancelRequestAsync(requestId, request.UserId);

                return Ok(new
                {
                    success = true,
                    data = result,
                    message = "Request cancelled successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
