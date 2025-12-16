using ConcertTicketProject.Repository;

namespace ConcertTicketProject.WorkerService
{
    public class ReservationCleanupWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReservationCleanupWorker> _logger;

        public ReservationCleanupWorker(IServiceProvider serviceProvider, ILogger<ReservationCleanupWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ReservationCleanupWorker started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Bắt đầu cleanup reservation hết hạn lúc {Time}.", DateTime.Now);
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var reservationRepo = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
                    await reservationRepo.ReleaseExpiredReservationsAsync();
                    _logger.LogInformation("Đã cleanup reservation hết hạn.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi cleanup reservation.");
                }
                _logger.LogInformation("Chờ lần cleanup tiếp theo sau 1 phút.");
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            _logger.LogInformation("ReservationCleanupWorker stopped.");
        }
    }
}
