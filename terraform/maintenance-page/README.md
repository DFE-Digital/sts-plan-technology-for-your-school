# Maintenance page

## Overview

The maintenance page provides a static fallback for the Plan technology for your school service when
the Azure Container App is unavailable.

The page is hosted using Azure Storage static website hosting and configured as a secondary origin
within the existing Azure Front Door origin group.

This allows the maintenance page to be displayed during planned maintenance or unexpected
application outages, without requiring an application deployment.

Azure Front Door must remain running for the maintenance page to be accessible through the existing
service domain.

## 1. Create the Azure Storage Account

Create a dedicated Storage Account in the appropriate environment and resource group.

Suggested configuration:

| Setting                  | Value                           |
| ------------------------ | ------------------------------- |
| Performance              | Standard                        |
| Account kind             | StorageV2                       |
| Redundancy               | Locally redundant storage (LRS) |
| Secure transfer required | Enabled                         |
| Minimum TLS version      | 1.2                             |

Configure network access in accordance with the environment's security requirements. Front Door must
be able to access the static website endpoint.

### Enable static website hosting

Within the Storage Account in Azure Portal:

1. Navigate to **Data management > Static website**.
2. Enable static website hosting.
3. Set the index document name to `index.html`.
4. Set the error document path to `index.html`.
5. Save the configuration.
6. Make a note of the primary endpoint.

Enabling static website hosting automatically creates a blob container named `$web`.

The primary endpoint will have a format similar to:

```text
https://<storage-account-name>.z33.web.core.windows.net/
```

## 2. Prepare the maintenance page files

The maintenance page uses the existing application's compiled CSS and assets to maintain consistent
GOV.UK and Department for Education styling.

These assets should be copied from the existing application rather than duplicated in source
control.

### Required files

| Source                                             | Destination within `$web` |
| -------------------------------------------------- | ------------------------- |
| `terraform/maintenance-page/index.html`            | `index.html`              |
| `src/Dfe.PlanTech.Web/wwwroot/css/application.css` | `css/application.css`     |
| `src/Dfe.PlanTech.Web/wwwroot/assets/`             | `assets/`                 |
| `src/Dfe.PlanTech.Web/wwwroot/favicon.ico`         | `favicon.ico`             |

The assets directory includes the fonts and images referenced by the compiled stylesheet, including
the Department for Education logo.

The maintenance page does not require JavaScript, Razor views, application configuration or any .NET
dependencies.

### Directory structure

The resulting `$web` container should have the following structure:

```text
$web/
├── index.html
├── favicon.ico
├── health
├── css/
│   └── application.css
└── assets/
    ├── fonts/
    │   └── ...
    ├── images/
    │   ├── department-for-education_white.png
    │   └── ...
    └── ...
```

The `health` file is required if the Front Door health probe path is `/health`. See the health probe
configuration section below.

The existing asset directory structure must be preserved so that references within the HTML and CSS
continue to resolve correctly.

### Prepare files locally

The following PowerShell commands can be run from the root of the repository to prepare a temporary
upload directory:

```powershell
$source = "src/Dfe.PlanTech.Web/wwwroot"
$destination = Join-Path ([System.IO.Path]::GetTempPath()) "plantech-maintenance"

New-Item -ItemType Directory -Path "$destination/css" -Force

Copy-Item "terraform/maintenance-page/index.html" "$destination/index.html" -Force

Copy-Item "$source/css/application.css" "$destination/css/" -Force

Copy-Item "$source/assets" "$destination/" -Recurse -Force

Copy-Item "$source/favicon.ico" "$destination/" -Force
```

If the health probe path is `/health`, create the corresponding file:

```powershell
Set-Content -Path "$destination/health" -Value "OK"
```

## 3. Upload the maintenance page

Upload the contents of the prepared directory into the `$web` container using Azure Portal, Azure
Storage Explorer or Azure CLI.

The files must be uploaded directly into `$web`, not into an additional parent directory.

### Azure CLI

Using PowerShell:

```powershell
az storage blob upload-batch `
  --account-name "<storage-account-name>" `
  --destination '$web' `
  --source "$destination" `
  --auth-mode login `
  --overwrite true
```

The authenticated user must have the appropriate Storage Blob Data Contributor permissions and
network access to the Storage Account.

Ensure the uploaded files have appropriate content types, particularly:

| File type | Content type    |
| --------- | --------------- |
| HTML      | `text/html`     |
| CSS       | `text/css`      |
| WOFF2     | `font/woff2`    |
| PNG       | `image/png`     |
| SVG       | `image/svg+xml` |

### Verify the static website

Navigate to the primary static website endpoint and confirm that:

- The maintenance page is displayed.
- The Department for Education logo is visible.
- The CSS and fonts load correctly.
- The page is responsive.
- External links work.
- No assets are loaded from the running application.
- A nonexistent application path displays the maintenance page.

## 4. Configure Azure Front Door

The maintenance page should be added as a secondary origin within the existing Front Door origin
group.

The existing Container App remains the primary origin.

| Origin           | Priority | Weight         |
| ---------------- | -------- | -------------- |
| Container App    | 1        | Existing value |
| Maintenance page | 2        | 1000           |

Front Door will route traffic to the maintenance origin when the primary origin is disabled or
determined to be unhealthy, provided the maintenance origin is healthy.

### Retrieve the static website endpoint

```bash
az storage account show \
  --name "<storage-account-name>" \
  --resource-group "<storage-resource-group>" \
  --query "primaryEndpoints.web" \
  --output tsv
```

Remove the `https://` prefix and trailing slash before using the endpoint as the origin hostname.

### Create the maintenance origin

The following commands use Bash syntax.

```bash
az afd origin create \
  --resource-group "<front-door-resource-group>" \
  --profile-name "<front-door-profile-name>" \
  --origin-group-name "<existing-origin-group-name>" \
  --origin-name "maintenance-page" \
  --host-name "<storage-static-website-hostname>" \
  --origin-host-header "<storage-static-website-hostname>" \
  --http-port 80 \
  --https-port 443 \
  --priority 2 \
  --weight 1000 \
  --enabled-state Enabled \
  --enforce-certificate-name-check true
```

This example assumes that the static website endpoint is publicly reachable by Front Door.
Additional configuration is required if Private Link is used.

The origin hostname and origin host header must both use the Storage Account's static website
hostname, rather than its blob storage hostname.

### Verify the origin configuration

```bash
az afd origin list \
  --resource-group "<front-door-resource-group>" \
  --profile-name "<front-door-profile-name>" \
  --origin-group-name "<existing-origin-group-name>" \
  --query "[].{Name:name,Host:hostName,Priority:priority,Status:enabledState}" \
  --output table
```

Confirm that the Container App has priority 1 and the maintenance page has priority 2.

### Health probe configuration

Health probes are configured at origin group level and therefore apply to both origins.

Retrieve the existing configuration:

```bash
az afd origin-group show \
  --resource-group "<front-door-resource-group>" \
  --profile-name "<front-door-profile-name>" \
  --origin-group-name "<existing-origin-group-name>" \
  --query "healthProbeSettings"
```

Both origins must return HTTP 200 for the configured health probe path and method.

For example, if the existing probe path is `/health`, upload a file named `health` containing `OK`
to the root of the `$web` container.

If the probe path is different, create a corresponding file at that path instead.

Verify that the static website responds successfully before testing automatic failover.

### Front Door route configuration

The existing Front Door route should not require a change to its assigned origin group.

However, confirm that:

- The forwarding protocol is HTTPS.
- Caching is disabled or appropriately configured to prevent stale maintenance content being served
  following recovery.
- Existing rule sets do not interfere with the maintenance page or its assets.
- Existing WAF protections remain enabled.

Do not configure a global URL rewrite to `index.html`, as this would also affect requests to the
primary application.

## 5. Taking the service offline

For planned maintenance, explicitly disable the primary origin before stopping the Container App.

### Disable the primary origin

```bash
az afd origin update \
  --resource-group "<front-door-resource-group>" \
  --profile-name "<front-door-profile-name>" \
  --origin-group-name "<existing-origin-group-name>" \
  --origin-name "<container-app-origin-name>" \
  --enabled-state Disabled
```

Allow time for the Front Door configuration change to propagate.

### Shutdown sequence

1. Disable the Container App origin in Front Door.
2. Verify that the maintenance page is displayed at the existing service URL.
3. Verify that bookmarked or nested application URLs also display the maintenance page.
4. Stop the Container App.
5. Stop any additional application infrastructure as required.

The Storage Account and Front Door must remain available throughout the maintenance period.

## 6. Bringing the service back online

1. Start any supporting application infrastructure.
2. Start the Container App.
3. Verify that the application is healthy independently of the public Front Door endpoint.
4. Re-enable the primary origin.
5. Verify that the normal application is accessible through Front Door.

### Re-enable the primary origin

```bash
az afd origin update \
  --resource-group "<front-door-resource-group>" \
  --profile-name "<front-door-profile-name>" \
  --origin-group-name "<existing-origin-group-name>" \
  --origin-name "<container-app-origin-name>" \
  --enabled-state Enabled
```

Allow time for the configuration change to propagate.

## 7. Automatic failover

If the primary origin becomes unhealthy unexpectedly, Front Door should automatically route traffic
to the maintenance origin.

When the primary origin becomes healthy again, Front Door should automatically resume routing
traffic to it.

Failover and recovery times depend on the configured health probe settings and Front Door's
distributed health monitoring.

Automatic failover does not guarantee that every individual failed application request will be
served by the maintenance origin.

## 8. Updating the maintenance page

The maintenance page is maintained in source control at:

```text
terraform/maintenance-page/index.html
```

To update the page:

1. Update the HTML file.
2. Raise a pull request for review.
3. Upload the updated file to the `$web` container following approval.
4. Verify the updated page using the static website endpoint.

No application build or deployment is required.

If the application's styling changes, the compiled CSS and associated assets should also be
refreshed in the maintenance Storage Account.

## 9. Testing checklist

Test the configuration in a lower environment before implementing it in production.

- [ ] Static website endpoint displays the maintenance page.
- [ ] CSS, fonts and images load correctly.
- [ ] Maintenance origin responds successfully to health probes.
- [ ] Normal application works with both origins enabled.
- [ ] Disabling the primary origin displays the maintenance page.
- [ ] Nested application URLs display the maintenance page.
- [ ] Stopping the Container App triggers automatic failover.
- [ ] Restarting the Container App triggers automatic recovery when its origin is enabled.
- [ ] Re-enabling the primary origin restores normal service.
- [ ] Maintenance content is not cached following recovery.
- [ ] Existing WAF protections remain active.
- [ ] Monitoring continues to identify primary application outages.

## 10. Known limitations

### HTTP status codes

Azure Storage static website hosting does not support configuring arbitrary HTTP response status
codes.

The maintenance page will normally return HTTP 200 when accessed at the root URL and HTTP 404 when
served as the error document for nonexistent application paths.

It will not return HTTP 503 Service Unavailable.

If a genuine HTTP 503 response is required, an alternative maintenance page hosting solution will be
needed.

Static website hosting is intended for read-only content and will not provide the maintenance page
consistently for application POST requests.

### Monitoring

Monitoring the public service URL alone may not detect an application outage because the maintenance
page can return HTTP 200.

Application health should therefore be monitored independently of the fallback page.

### Security

The maintenance page must not contain sensitive information, credentials or application
configuration.

Application-level security headers are not automatically applied to the static website. Any required
response headers should be reviewed and configured independently, for example through Front Door.

### Infrastructure as code

Any infrastructure created manually must be reflected in the Terraform configuration and imported
into Terraform state where appropriate.

The maintenance origin, Storage Account and static website configuration should ultimately be
managed through Terraform.

Manual changes to origin enabled states should be coordinated with Terraform deployments to prevent
unintended restoration of service.

## References

- [Azure Storage static website hosting](https://learn.microsoft.com/en-us/azure/storage/blobs/storage-blob-static-website)
- [Azure Front Door routing methods](https://learn.microsoft.com/en-us/azure/frontdoor/routing-methods)
- [Azure Front Door health probes](https://learn.microsoft.com/en-us/azure/frontdoor/health-probes)
- [Azure CLI - Front Door origin commands](https://learn.microsoft.com/en-us/cli/azure/afd/origin)
- [GOV.UK Design System - Service unavailable pages](https://design-system.service.gov.uk/patterns/service-unavailable-pages/)
