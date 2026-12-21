# Accounts, roles, and tables with no relationship

A user can have many roles, and a role can belong to many users. `AspNetUserRoles` is the join. `MailSends` and `DataProtectionKeys` have no foreign key. Identity also stores claims, external logins, and tokens for each user. This site signs in with email and password.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "UserId"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId"
    AspNetUsers ||--o{ AspNetUserClaims : "UserId"
    AspNetUsers ||--o{ AspNetUserLogins : "UserId"
    AspNetUsers ||--o{ AspNetUserTokens : "UserId"
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId"

    AspNetUsers {
        string Id PK
        string FirstName
        string LastName
        string Email
        bool EmailConfirmed
        bool Disabled
    }

    AspNetRoles {
        string Id PK
        string Name
    }

    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }

    AspNetUserClaims {
        int Id PK
        string UserId FK
    }

    AspNetUserLogins {
        string LoginProvider PK
        string ProviderKey PK
        string UserId FK
    }

    AspNetUserTokens {
        string UserId PK, FK
        string LoginProvider PK
        string Name PK
    }

    AspNetRoleClaims {
        int Id PK
        string RoleId FK
    }

    MailSends {
        int Id PK
        string Purpose
        string Email
        string RemoteIp
        datetime Created
    }

    DataProtectionKeys {
        int Id PK
        string FriendlyName
        string Xml
    }
```
