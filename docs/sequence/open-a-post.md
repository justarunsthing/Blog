# Open a post

The public address is `/BlogPosts/{slug}`. The older `/BlogPosts/UrlFriendly/{slug}` address is sent there first. If the slug is an old one, the site looks it up in `PostAliases` and redirects to the current address. A draft that the visitor cannot read is answered as not found.

```mermaid
sequenceDiagram
    actor Reader
    participant Site
    participant Db as Postgres

    Reader->>Site: GET /BlogPosts/UrlFriendly/start-here
    Site-->>Reader: 301 to /BlogPosts/start-here

    Reader->>Site: GET /BlogPosts/start-here
    Site->>Db: Find the post by slug
    alt The slug is the current address
        Db-->>Site: The post
    else The slug is an old address
        Db-->>Site: No post
        Site->>Db: Find the slug in PostAliases
        Db-->>Site: The post that used to have it
        Site-->>Reader: 301 to the current /BlogPosts address
    end

    alt Published, or a preview, or a draft the visitor may read
        Site->>Db: Load the blog name, tags, and comments
        Site-->>Reader: The post page
    else A draft the visitor may not read
        Site-->>Reader: Not found
    end
```
