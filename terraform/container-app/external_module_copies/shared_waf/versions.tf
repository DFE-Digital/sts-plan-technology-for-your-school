terraform {
  required_version = "~> 1.9"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "= 5.16.0"
    }

    azuread = {
      source  = "hashicorp/azuread"
      version = "~> 3.9"
    }

    azapi = {
      source  = "azure/azapi"
      version = ">= 2.11"
    }
  }
}
