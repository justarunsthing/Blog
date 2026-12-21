# Rename a post

Changing the title builds a new slug. The previous slug is stored in `PostAliases`, so a link that was already shared still opens the post. `Published` is written only the first time the status becomes Production.

```mermaid
sequenceDiagram
    actor Author
    participant Site as Posts/Edit
    participant Slug as SlugService
    participant Db as Postgres

    Author->>Site: Save a new title
    Site->>Slug: Build a slug from the title
    Slug-->>Site: The new slug
    Site->>Db: Check the slug is unused
    alt The post is becoming public for the first time
        Site->>Db: Set Published to now
    end
    Site->>Db: Store the old slug in PostAliases
    Site->>Db: Save the new title and slug
    Site-->>Author: The edit is saved

    actor Reader
    Reader->>Site: GET the old /BlogPosts address
    Site->>Db: Find the old slug in PostAliases
    Site-->>Reader: 301 to the new address
```
