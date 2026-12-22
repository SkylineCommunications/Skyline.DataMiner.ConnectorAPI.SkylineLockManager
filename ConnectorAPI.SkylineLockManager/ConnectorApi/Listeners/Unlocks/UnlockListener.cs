namespace Skyline.DataMiner.ConnectorAPI.SkylineLockManager.ConnectorApi.Listeners.Unlocks
{
	using System;
	using Microsoft.Extensions.Logging;
	using Skyline.DataMiner.Core.DataMinerSystem.Common;
	using Skyline.DataMiner.Core.DataMinerSystem.Common.Subscription.Monitors;

	/// <inheritdoc cref="IUnlockListener"/>
	internal class UnlockListener : UnlockListenerBase, IUnlockListener
	{
		private static readonly int UnlockUpdates_ParameterId = 200;

		private readonly IDmsStandaloneParameter<string> parameter;

		/// <summary>
		/// Initializes a new instance of the <see cref="UnlockListener"/> class with the specified DMS element.
		/// </summary>
		/// <param name="element">The DMS element used to retrieve the standalone parameter. This parameter cannot be <see langword="null"/>.</param>
		/// <param name="logger">An optional logger.</param>
		/// <exception cref="ArgumentNullException">Thrown if <paramref name="element"/> is <see langword="null"/>.</exception>
		internal UnlockListener(IDmsElement element, ILogger<UnlockListener> logger) : base(logger)
		{
			if (element == null)
			{
				throw new ArgumentNullException(nameof(element));
			}

			parameter = element.GetStandaloneParameter<string>(UnlockUpdates_ParameterId);
		}

		/// <inheritdoc/>
		protected override void StartMonitor()
		{
			Action<ParamValueChange<string>> monitorAction = (ParamValueChange<string> paramValueChange) =>
			{
				var unlockedObjectIds = paramValueChange.Value.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

				ReportUnlockedObjects(unlockedObjectIds);
			};

			parameter.StartValueMonitor(sourceId, monitorAction, includeCurrentValues: true);

			Log($"Started monitor for Skyline Lock Manager element '{parameter.Element.Name}' parameter {parameter.Id}");
		}

		/// <inheritdoc/>
		protected override void StopMonitor()
		{
			parameter.StopValueMonitor(sourceId);

			Log($"Stopped monitor for Skyline Lock Manager element '{parameter.Element.Name}' parameter {parameter.Id}");
		}
	}
}