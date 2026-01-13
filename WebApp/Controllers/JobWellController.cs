using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobWellController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<JobWellController> _logger;
        private readonly IConfiguration _configuration;

        public JobWellController(HttpClient httpClient, ILogger<JobWellController> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        // GET: api/JobWell
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobWell>>> GetJobWells()
        {
            try
            {
                var dataProviderUrl = _configuration["DataProviderUrl"];
                var response = await _httpClient.GetAsync($"{dataProviderUrl}/api/JobWell");

                if (response.IsSuccessStatusCode)
                {
                    var jobWells = await response.Content.ReadFromJsonAsync<List<JobWell>>();
                    _logger.LogInformation($"Retrieved {jobWells?.Count ?? 0} JobWells from DataProvider");
                    return Ok(jobWells);
                }
                else
                {
                    _logger.LogError($"Failed to retrieve JobWells. Status code: {response.StatusCode}");
                    return StatusCode((int)response.StatusCode, "Failed to retrieve JobWells from DataProvider");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling DataProvider to retrieve JobWells");
                return StatusCode(500, "Internal server error while retrieving JobWells");
            }
        }

        // GET: api/JobWell/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<JobWell>> GetJobWell(Guid id)
        {
            try
            {
                var dataProviderUrl = _configuration["DataProviderUrl"];
                var response = await _httpClient.GetAsync($"{dataProviderUrl}/api/JobWell/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var jobWell = await response.Content.ReadFromJsonAsync<JobWell>();
                    _logger.LogInformation($"Retrieved JobWell with ID {id} from DataProvider");
                    return Ok(jobWell);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning($"JobWell with ID {id} not found");
                    return NotFound($"JobWell with ID {id} not found");
                }
                else
                {
                    _logger.LogError($"Failed to retrieve JobWell. Status code: {response.StatusCode}");
                    return StatusCode((int)response.StatusCode, "Failed to retrieve JobWell from DataProvider");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling DataProvider to retrieve JobWell with ID {id}");
                return StatusCode(500, "Internal server error while retrieving JobWell");
            }
        }

        // POST: api/JobWell
        [HttpPost]
        public async Task<ActionResult<JobWell>> CreateJobWell(JobWell jobWell)
        {
            try
            {
                var dataProviderUrl = _configuration["DataProviderUrl"];
                var response = await _httpClient.PostAsJsonAsync($"{dataProviderUrl}/api/JobWell", jobWell);

                if (response.IsSuccessStatusCode)
                {
                    var createdJobWell = await response.Content.ReadFromJsonAsync<JobWell>();
                    _logger.LogInformation($"Created JobWell with ID {createdJobWell?.JobWellId}");
                    return CreatedAtAction(nameof(GetJobWell), new { id = createdJobWell?.JobWellId }, createdJobWell);
                }
                else
                {
                    _logger.LogError($"Failed to create JobWell. Status code: {response.StatusCode}");
                    return StatusCode((int)response.StatusCode, "Failed to create JobWell in DataProvider");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling DataProvider to create JobWell");
                return StatusCode(500, "Internal server error while creating JobWell");
            }
        }
    }
}
