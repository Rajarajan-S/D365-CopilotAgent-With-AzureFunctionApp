# Dynamics 365 Sales Copilot Agent with Azure Functions

## Technical Design and Implementation

**Project:** D365 Copilot Agent\
**Core technologies:** Microsoft Copilot Studio, Azure Functions, Microsoft Dataverse, Microsoft Entra ID, REST API
## 1. Solution overview

The solution uses a Copilot Studio agent as the conversational
interface. The agent calls HTTP-triggered Azure Functions through a REST
API connector. The Functions authenticate to Dataverse using Microsoft
Entra ID client credentials and perform operations through the Dataverse
Web API.

### 1.1 High-level architecture

``` text
User
 |
 v
Microsoft Copilot Studio
Sales Agent
 |
 | REST API connector
 | x-functions-key
 v
Azure Function App (.NET 10 isolated)
 |
 | MSAL client-credentials flow
 | Authorization: Bearer <Dataverse access token>
 v
Microsoft Dataverse Web API
 |
 +-- Account
 +-- Contact
```

### 1.2 Implemented operations

  -----------------------------------------------------------------------------------
  Function          HTTP method       Route                         Purpose
  ----------------- ----------------- ----------------------------- -----------------
  GetAccounts       GET               `/api/accounts`               Retrieve account
                                                                    records

  GetContacts       GET               `/api/contacts`               Retrieve contact
                                                                    records

  CreateContact     POST              `/api/contacts`               Create a contact

  UpdateContact     PATCH              `/api/contacts/{contactId}`  Update a contact by GUID
  
  -----------------------------------------------------------------------------------

The Azure Functions use `AuthorizationLevel.Function`. Calls to the
Functions therefore require an Azure Functions key. The Function App
then obtains a separate Dataverse bearer token using its Entra
application identity.

### 1.3 Identity and security boundaries

There are two distinct authentication steps:

1.  **Copilot Studio → Azure Functions:** Azure Functions key supplied
    in the `x-functions-key` HTTP header.
2.  **Azure Functions → Dataverse:** Microsoft Entra ID OAuth 2.0
    client-credentials flow. The Function App obtains a bearer token for
    the Dataverse environment.
--------------------------------------------------------------------------------------

## 2. Environment and tenant topology

This implementation used two different Microsoft Entra tenants for Azure and Dynamics 365. So, the Azure app registration was configured as a **multitenant
application** so that its service principal could be provisioned in the separate tenant where Dataverse resides.

Used the tenant that owns the Dataverse environment as the token
authority tenant when requesting a token for that environment.

App Setting configured in Azure Function App

  ---------------------------------------------------------------------------
  Setting                             Description
  ----------------------------------- ---------------------------------------
  `<AZURE_TENANT_ID>`                 Tenant ID containing the Azure app
                                      registration

  `<DATAVERSE_TENANT_ID>`             Tenant ID containing the Dataverse
                                      environment

  `<CLIENT_ID>`                       Application (client) ID of the Azure
                                      app registration

  `<CLIENT_SECRET>`                   Secret VALUE generated for the app
                                      registration

  `<DATAVERSE_URL>`                   Full Dataverse environment URL,
                                      
  `<FUNCTION_APP_NAME>`               Azure Function App resource name
  
  ---------------------------------------------------------------------------

  ## 3. Project structure

``` text
D365SalesAgent_Functions/
├── Functions/
│   ├── GetAccountsFunction.cs
│   ├── GetContactsFunction.cs
│   ├── CreateContactFunction.cs
│   └── UpdateContactFunction.cs
├── Services/
│   ├── DataverseAuthService.cs
│   └── DataverseService.cs
├── Program.cs
├── host.json
├── local.settings.json
└── D365SalesAgent_Functions.csproj
```
------------------------------------------------------------------------

## 4. Agent instructions

The agent instructions should tell the model when to call each tool and
how to handle results. Example:

``` text
Azure Functions API Usage

Use the Azure API tools for Dynamics 365 Account and Contact operations.

GetAccounts:
Use when the user asks to retrieve, search, or list Account records.
Present returned account information clearly.

GetContacts:
Use when the user asks to retrieve, search, or list Contact records.
Present relevant contact details from the response.

CreateContact:
Use when the user asks to create a Contact.
Collect required information before calling the tool.
Confirm creation only when the API response indicates success.

UpdateContact:
Use when the user asks to update an existing Contact.
Identify the correct Contact record before calling the tool.
Only update fields explicitly requested by the user.
Confirm the update only when the API response indicates success.

General rules:
- Invoke the appropriate API tool; do not fabricate records or results.
- Ask for missing required information.
- Clearly report API errors.
- Never claim an operation succeeded unless the API confirms it.
```
<img width="1903" height="495" alt="image" src="https://github.com/user-attachments/assets/ef381630-7dd2-475a-a963-5c3c3923b25b" />
<p align="center">
<img width="417" height="428" alt="image" src="https://github.com/user-attachments/assets/4312a4e9-052a-42d9-8b68-0a787f3e7c86" />
</p>
