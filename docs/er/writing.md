# The writing

A user can write many blogs and many posts. A blog contains many posts. A post has many comments, tags, and old addresses.

`AuthorId` and `ModeratorId` may be empty. `BlogId` and `PostId` are required. Deleting a blog deletes its posts. Deleting a post deletes its comments, tags, and old addresses.

```mermaid
erDiagram
    AspNetUsers |o--o{ Blogs : "AuthorId"
    AspNetUsers |o--o{ Posts : "AuthorId"
    AspNetUsers |o--o{ Comments : "AuthorId"
    AspNetUsers |o--o{ Comments : "ModeratorId"
    AspNetUsers |o--o{ Tags : "AuthorId"
    Blogs ||--o{ Posts : "BlogId"
    Posts ||--o{ Comments : "PostId"
    Posts ||--o{ Tags : "PostId"
    Posts ||--o{ PostAliases : "PostId"

    AspNetUsers {
        string Id PK
        string FirstName
        string LastName
        string Email
        bool Disabled
        bytea ImageData
    }

    Blogs {
        int Id PK
        string Name
        string Description
        int Position
        string AuthorId FK
    }

    Posts {
        int Id PK
        string Title
        string Abstract
        string Content
        string Slug UK
        int Position
        int Status
        datetime Published
        int BlogId FK
        string AuthorId FK
    }

    Comments {
        int Id PK
        string Body
        datetime Created
        int PostId FK
        string AuthorId FK
        string ModeratorId FK
    }

    Tags {
        int Id PK
        string Text
        int PostId FK
        string AuthorId FK
    }

    PostAliases {
        int Id PK
        string Slug UK
        int PostId FK
    }
```
