using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;

const string ConnectionStringEnvVar = "DATAVERSE_CONNECTION_STRING";

var connectionString = args.Length > 0
	? string.Join(' ', args)
	: Environment.GetEnvironmentVariable(ConnectionStringEnvVar);

if (string.IsNullOrWhiteSpace(connectionString))
{
	Console.WriteLine("Missing Dataverse connection string.");
	Console.WriteLine("Provide it either:");
	Console.WriteLine("1) As a single quoted CLI argument");
	Console.WriteLine($"2) In environment variable {ConnectionStringEnvVar}");
	return 1;
}

using var service = new ServiceClient(connectionString);

if (!service.IsReady)
{
	Console.WriteLine("Failed to connect to Dataverse.");
	Console.WriteLine(service.LastError);
	return 1;
}

Console.WriteLine($"Connected to: {service.ConnectedOrgFriendlyName}");
Console.WriteLine($"Environment URL: {service.ConnectedOrgUriActual}");
Console.WriteLine();
Console.WriteLine("Retrieving table metadata...");

var metadataResponse = (RetrieveAllEntitiesResponse)service.Execute(new RetrieveAllEntitiesRequest
{
	EntityFilters = Microsoft.Xrm.Sdk.Metadata.EntityFilters.Entity,
	RetrieveAsIfPublished = true,
});

var logicalNames = metadataResponse.EntityMetadata
	.Select(m => m.LogicalName)
	.Where(n => !string.IsNullOrWhiteSpace(n))
	.Distinct(StringComparer.OrdinalIgnoreCase)
	.OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
	.ToArray();

Console.WriteLine($"Checking {logicalNames.Length} table(s) for data...");

var tablesWithData = new List<string>();
var skippedTables = new List<string>();

for (var i = 0; i < logicalNames.Length; i++)
{
	var logicalName = logicalNames[i];

	try
	{
		var query = new QueryExpression(logicalName)
		{
			ColumnSet = new ColumnSet(false),
			TopCount = 1,
			NoLock = true,
		};

		var result = service.RetrieveMultiple(query);
		if (result.Entities.Count > 0)
		{
			tablesWithData.Add(logicalName);
		}
	}
	catch (Exception)
	{
		// Some tables are not queryable for the current identity; keep scanning.
		skippedTables.Add(logicalName);
	}

	if ((i + 1) % 25 == 0 || i == logicalNames.Length - 1)
	{
		Console.WriteLine($"Progress: {i + 1}/{logicalNames.Length}");
	}
}

Console.WriteLine();
Console.WriteLine($"Tables with at least one row: {tablesWithData.Count}");

foreach (var table in tablesWithData)
{
	Console.WriteLine(table);
}

if (skippedTables.Count > 0)
{
	Console.WriteLine();
	Console.WriteLine($"Skipped tables (not queryable with current permissions): {skippedTables.Count}");
}

return 0;
