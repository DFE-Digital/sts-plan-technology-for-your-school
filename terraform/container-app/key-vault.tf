resource "azurerm_key_vault" "vault" {
  name                       = local.kv_name
  location                   = local.azure_location
  resource_group_name        = local.resource_group_name
  tenant_id                  = data.azurerm_client_config.current.tenant_id
  sku_name                   = "standard"
  soft_delete_retention_days = 90
  tags                       = local.tags
  rbac_authorization_enabled = var.kv_use_rbac
  #test. hard to get rid of..
  purge_protection_enabled = true

  network_acls {
    bypass         = "None"
    default_action = "Deny"
    #this allows it to not be created as a dependency on first apply
    virtual_network_subnet_ids = var.include_kv_subnet_acl ? [
      module.main_hosting.networking.subnet_id
    ] : []
    ip_rules = concat(tolist(local.kv_firewall_cidr_rules))
  }
  #this prevents the second apply for all app removing the runner ip added in the whitelist kv step
  lifecycle {
    ignore_changes = [
      network_acls[0].ip_rules
    ]
  }
}

resource "azurerm_monitor_diagnostic_setting" "key_vault" {
  name                       = "${local.kv_name}-diagnostics"
  target_resource_id         = azurerm_key_vault.vault.id
  log_analytics_workspace_id = module.main_hosting.azurerm_log_analytics_workspace_container_app.id

  enabled_log {
    category_group = "allLogs"
  }

  enabled_metric {
    category = "AllMetrics"
  }
}

###################
# Access Policies #
###################
resource "azurerm_key_vault_access_policy" "vault_access_policy_tf" {
  count        = var.kv_use_rbac ? 0 : 1
  key_vault_id = azurerm_key_vault.vault.id
  tenant_id    = data.azurerm_client_config.current.tenant_id
  object_id    = local.current_user_id

  secret_permissions = ["List", "Get", "Set"]
  key_permissions    = ["List", "Get", "Create", "GetRotationPolicy", "SetRotationPolicy", "Delete", "Purge", "UnwrapKey", "WrapKey"]
}

resource "azurerm_key_vault_access_policy" "vault_access_policy_mi" {
  count        = var.kv_use_rbac ? 0 : 1
  key_vault_id = azurerm_key_vault.vault.id
  tenant_id    = data.azurerm_client_config.current.tenant_id
  object_id    = azurerm_user_assigned_identity.user_assigned_identity.principal_id

  secret_permissions = ["List", "Get"]
  key_permissions    = ["List", "Get", "WrapKey", "UnwrapKey"]
}
###########
# Secrets #
###########

######################
# Contentful secrets #
######################

resource "azurerm_key_vault_secret" "vault_secret_contentful_deliveryapikey" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "contentful--deliveryapikey"
  value        = "temp value"

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "vault_secret_contentful_previewapikey" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "contentful--previewapikey"
  value        = "temp value"

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "vault_secret_contentful_spaceid" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "contentful--spaceid"
  value        = "temp value"

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "vault_secret_contentful_environment" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "contentful--environment"
  value        = "temp value"

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

####################
# Database secrets #
####################

resource "azurerm_key_vault_secret" "vault_secret_database_connectionstring" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "connectionstrings--database"
  value        = local.az_sql_connection_string

  lifecycle {
    ignore_changes = [
      expiration_date
    ]
  }
}

###################################
# Content Security Policy secrets #
###################################

resource "azurerm_key_vault_secret" "csp_connect_src" {
  count        = var.add_secrets ? 1 : 0
  name         = "CSP--ConnectSrc"
  key_vault_id = azurerm_key_vault.vault.id
  value        = local.kv_secrets_csp_connectsrc

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "csp_default_src" {
  count        = var.add_secrets ? 1 : 0
  name         = "CSP--DefaultSrc"
  key_vault_id = azurerm_key_vault.vault.id
  value        = local.kv_secrets_csp_defaultsrc

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "csp_frame_src" {
  count        = var.add_secrets ? 1 : 0
  name         = "CSP--FrameSrc"
  key_vault_id = azurerm_key_vault.vault.id
  value        = local.kv_secrets_csp_framesrc

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

resource "azurerm_key_vault_secret" "csp_img_src" {
  count        = var.add_secrets ? 1 : 0
  name         = "CSP--ImgSrc"
  key_vault_id = azurerm_key_vault.vault.id
  value        = local.kv_secrets_csp_imgsrc

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

########
# Keys #
########

resource "azurerm_key_vault_key" "data_protection_key" {
  count = local.create_kv_data_protection_key ? 1 : 0
  depends_on = [
    azurerm_key_vault.vault,
    azurerm_role_assignment.mi-crypto
  ]

  name         = "dataprotection"
  key_vault_id = azurerm_key_vault.vault.id

  key_type = var.key_type
  key_size = var.key_size
  key_opts = var.key_ops

  tags = local.tags

  rotation_policy {
    automatic {
      time_before_expiry = "P7D"
    }
    expire_after         = "P1M"
    notify_before_expiry = "P14D"
  }

  lifecycle {
    ignore_changes = all
  }
}

#####################################
# Default landing page bypass token #
#####################################

resource "random_password" "default_landing_page_bypass_token" {
  count   = var.add_secrets ? 1 : 0
  length  = 32
  special = false
}

# Read by the app as DefaultLandingPage:BypassToken. Value is generated once; rotate by editing the secret in the vault.
resource "azurerm_key_vault_secret" "vault_secret_default_landing_page_bypass_token" {
  count        = var.add_secrets ? 1 : 0
  key_vault_id = azurerm_key_vault.vault.id
  name         = "defaultlandingpage--bypasstoken"
  value        = random_password.default_landing_page_bypass_token[0].result

  lifecycle {
    ignore_changes = [
      value,
      expiration_date
    ]
  }
}

#######
# API #
#######

resource "random_password" "api_key_value" {
  count   = var.add_secrets ? 1 : 0
  length  = 32
  special = true
}

resource "azurerm_key_vault_secret" "api_key" {
  count        = var.add_secrets ? 1 : 0
  name         = "api--authentication--keyvalue"
  key_vault_id = azurerm_key_vault.vault.id
  value        = random_password.api_key_value[0].result

  expiration_date = timeadd(timestamp(), "${local.contentful_webhook_secret_timetolive_hours}h")
}
