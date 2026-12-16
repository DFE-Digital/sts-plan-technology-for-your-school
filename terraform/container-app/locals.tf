locals {
  ###########
  # General #
  ###########
  current_user_id = coalesce(var.msi_id, data.azurerm_client_config.current.object_id)
  project_name    = var.project_name
  environment     = var.environment
  azure_location  = var.azure_location
  resource_prefix = "${local.environment}${local.project_name}"

  tags = {
    "Environment"      = var.az_tag_environment,
    "Service Offering" = var.az_tag_product,
    "Product"          = var.az_tag_product
  }

  create_monitor_storage        = var.create_self_delete_resources
  create_kv_data_protection_key = var.create_self_delete_resources
  ########################
  # App Resource Group #
  ########################
  # to create directly in app-rg rather than in shared module for greater control.
  create_rg_separately = var.create_rg_separately
  # this is used to pass into main_hosting. if blank, that will create an rg instead
  app_rg_name = local.create_rg_separately ? local.resource_prefix : ""
  # this will be the existing one if exists otherwise what main-hosting creates.
  resource_group      = try(azurerm_resource_group.app_rg[0], module.main_hosting.azurerm_resource_group_default)
  resource_group_name = local.resource_group.name
  #########################################
  # Container Registry : shared_container #
  #########################################
  enable_container_registry        = var.enable_container_registry
  registry_server                  = var.registry_server
  registry_username                = var.registry_username
  registry_password                = var.registry_password
  image_tag                        = var.image_tag
  registry_sku                     = var.registry_sku
  registry_admin_enabled           = var.registry_admin_enabled
  registry_public_access_enabled   = var.registry_public_access_enabled
  enable_registry_retention_policy = var.enable_registry_retention_policy
  registry_retention_days          = var.registry_retention_days
  registry_ipv4_allow_list         = var.registry_ipv4_allow_list
  #################
  # Container App #
  #################
  launch_in_vnet                                           = var.launch_in_vnet
  container_app_environment_internal_load_balancer_enabled = var.container_app_environment_internal_load_balancer_enabled
  container_app_image_name                                 = "plan-technology-for-your-school"
  kestrel_endpoint                                         = var.az_app_kestrel_endpoint
  container_port                                           = var.az_container_port
  container_app_min_replicas                               = var.container_app_min_replicas
  container_app_max_replicas                               = var.container_app_max_replicas
  container_app_http_concurrency                           = var.container_app_http_concurrency
  #otherwise it includes the image name and is too long
  container_app_name_override = local.resource_prefix
  container_environment_variables_default = {
    "Kestrel__Endpoints__Http__Url"       = local.kestrel_endpoint,
    "ASPNETCORE_FORWARDEDHEADERS_ENABLED" = "true",
    "ASPNETCORE_ENVIRONMENT"              = var.container_environment
    "DefaultLandingPage__Enabled"         = tostring(var.default_landing_page_enabled),
    "DefaultLandingPage__AllowedIps"      = var.default_landing_page_allowed_ips
  }

  container_environment_variables = merge(local.container_environment_variables_default, var.container_environment_variables)

  ####################
  # Managed Identity #
  ####################
  user_identity_name = "${local.resource_prefix}-mi"

  #############
  # Azure SQL #
  #############
  shared_module_enable_mssql_database = true
  az_sql_connection_string            = "Server=tcp:${local.resource_prefix}.database.windows.net,1433;Initial Catalog=${local.resource_prefix}-sqldb;Authentication=Active Directory Default; Persist Security Info=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Max Pool Size=${local.az_sql_max_pool_size};"
  az_sql_azuread_admin_username       = var.az_sql_azuread_admin_username
  az_sql_admin_password               = var.az_sql_admin_password
  az_sql_azuread_admin_objectid       = var.az_sql_azuread_admin_objectid
  az_use_azure_ad_auth_only           = false
  az_sql_sku                          = var.az_sql_sku
  az_sql_max_pool_size                = var.az_sql_max_pool_size
  az_sql_max_size_gb                  = local.az_sql_sku == "Basic" ? null : 10
  az_mssql_ipv4_allow_list            = var.az_mssql_ipv4_allow_list

  az_sql_vnet = {
    dns_zone_name = "privatelink.database.windows.net"
    nic_name      = "${local.resource_prefix}-db-nic"
    endpoint_name = "${local.resource_prefix}-db"
  }
  create_db_network = !(local.shared_module_enable_mssql_database && local.launch_in_vnet)

  #####################
  # Azure Redis Cache #
  #####################
  redis_capacity    = var.redis_capacity
  redis_family      = var.redis_family
  redis_sku_name    = var.redis_sku_name
  redis_tls_version = var.redis_tls_version

  redis_vnet = {
    dns_zone_name = "privatelink.redis.cache.windows.net"
    nic_name      = "${local.resource_prefix}-redis-cache-nic"
    endpoint_name = "${local.resource_prefix}-redis-cache"
  }

  redis_public_access_enabled = var.redis_public_access_enabled

  redis_networking = {
    subnet = {
      name             = "${local.resource_prefix}-redis-endpoint"
      address_prefixes = ["172.16.8.0/24"] # pick unused range in the VNet
    }
    private_dns_zone = {
      name = "privatelink.redis.cache.windows.net"
    }
    endpoint = {
      nic_name = "${local.resource_prefix}-redis-nic"
      name     = "${local.resource_prefix}-redis"
    }
  }


  ##################
  # Azure KeyVault #
  ##################
  kv_name = "${local.resource_prefix}-kv"

  kv_secrets_csp_connectsrc = "${local.csp_google_tag_manager_domain} region1.google-analytics.com ${local.csp_clarity_domains}"
  kv_secrets_csp_defaultsrc = local.csp_clarity_domains
  kv_secrets_csp_framesrc   = "${local.csp_google_tag_manager_domain} ${local.csp_clarity_domains}"
  kv_secrets_csp_imgsrc     = "${local.csp_google_tag_manager_domain} ${local.csp_clarity_domains}"

  kv_networking = {
    subnet = {
      name             = "${local.resource_prefix}-keyvault-endpoint"
      address_prefixes = ["172.16.7.0/24"]
    }
    private_dns_zone = {
      name = "privatelink.vaultcore.azure.net"
    }
    endpoint = {
      nic_name = "${local.resource_prefix}-keyvault-nic"
      name     = "${local.resource_prefix}-keyvault"
    }
  }

  kv_firewall_cidr_rules = var.key_vault_cidr_rules
  has_route_table        = var.container_app_environment_workload_profile_type != "Consumption"

  ##################
  # CDN/Front Door #
  ##################
  cdn_frontdoor_host_add_response_headers = length(var.cdn_frontdoor_host_add_response_headers) > 0 ? var.cdn_frontdoor_host_add_response_headers : [{
    "name"  = "Strict-Transport-Security",
    "value" = "max-age=31536000; includeSubDomains; preload",
    },
    {
      "name"  = "X-Content-Type-Options",
      "value" = "nosniff",
    },
    {
      "name"  = "X-Frame-Options",
      "value" = "DENY",
    },
    {
      "name"  = "X-XSS-Protection",
      "value" = "0",
  }]
  cdn_frontdoor_url_path_redirects = var.cdn_frontdoor_url_path_redirects

  waf_custom_rules = {
    //WAF policy to allow payloads to the CMS webhook route
    ContentfulWebhookBypassPolicy = {
      priority = 2
      action   = "Allow"

      match_conditions = {
        has_contentful_topic_header = {
          match_variable = "RequestHeader"
          selector       = "X-Contentful-Topic"
          operator       = "Any"
          match_values   = []
        }
        has_contentful_webhookname_header = {
          match_variable = "RequestHeader"
          selector       = "X-Contentful-Webhook-Name"
          operator       = "Any"
          match_values   = []
        }
        has_contentful_eventdatetime_header = {
          match_variable = "RequestHeader"
          selector       = "X-Contentful-Event-Datetime"
          operator       = "Any"
          match_values   = []
        }
        has_contentful_crn_header = {
          match_variable = "RequestHeader"
          selector       = "X-Contentful-CRN"
          operator       = "Any"
          match_values   = []
        }
        is_json_payload = {
          match_variable = "RequestHeader"
          selector       = "Content-Type"
          operator       = "Equal"
          match_values   = ["application/json"]
        }
        has_auth_header = {
          match_variable = "RequestHeader"
          selector       = "Authorization"
          operator       = "Any"
          match_values   = []
        }
        is_webhook_uri = {
          match_variable = "RequestUri"
          operator       = "Contains"
          match_values   = ["/api/cms/webhook"]
        }
      }
    }
  }

  cdn_hostname = module.waf.frontdoor_endpoint_host_name

  ####################x
  # Storage Accounts #
  ####################

  container_app_storage_account_shared_access_key_enabled = var.container_app_storage_account_shared_access_key_enabled
  container_app_blob_storage_public_access_enabled        = var.container_app_blob_storage_public_access_enabled
  storage_account_expiration_period                       = var.storage_account_expiration_period

  ###########################
  # Content Security Policy #
  ###########################

  csp_clarity_domains           = "https://www.clarity.ms https://c.bing.com https://a.clarity.ms https://b.clarity.ms https://c.clarity.ms https://d.clarity.ms https://e.clarity.ms https://f.clarity.ms https://g.clarity.ms https://h.clarity.ms https://i.clarity.ms https://j.clarity.ms https://k.clarity.ms https://l.clarity.ms https://m.clarity.ms https://n.clarity.ms https://o.clarity.ms https://p.clarity.ms https://q.clarity.ms https://r.clarity.ms https://s.clarity.ms https://t.clarity.ms https://u.clarity.ms https://v.clarity.ms https://w.clarity.ms https://x.clarity.ms https://y.clarity.ms https://z.clarity.ms"
  csp_google_tag_manager_domain = "www.googletagmanager.com"

  ######################
  # Contentful Webhook #
  ######################
  #this has been moved to the pipeline as it was using dummy contentful data at this point.
  # contentful_webhook_name                    = var.contentful_webhook_name
  # contentful_webhook_url                     = "https://${local.cdn_hostname}${var.contentful_webhook_endpoint}"
  # contentful_webhook_shell_command           = var.contentful_management_token != null && var.contentful_upsert_webhook == true ? "bash ./scripts/create-contentful-webhook.sh --env-id ${azurerm_key_vault_secret.vault_secret_contentful_environment[0].value} --env-name \"${var.container_environment}\" --management-token \"${var.contentful_management_token}\" --space-id ${azurerm_key_vault_secret.vault_secret_contentful_spaceid[0].value} --webhook-api-key \"${random_password.api_key_value[0].result}\" --webhook-name \"${local.contentful_webhook_name}\" --webhook-url ${local.contentful_webhook_url}" : "echo Not updating webhook"
  contentful_webhook_secret_timetolive_hours = 365 * 24
}
