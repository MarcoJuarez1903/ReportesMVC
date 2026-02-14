namespace ReportesMVC.Models
{
	public class VistaErrorModel
	{
		public string? RequestId { get; set; }

		public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
	}
}