# Show a cover

The page asks for `/media/posts/{id}`. The bytes live on the post row. A published or preview cover may be cached. A draft cover is returned only to the author or an administrator.

```mermaid
sequenceDiagram
    actor Reader
    participant Page as Post page
    participant Media as /media/posts
    participant Db as Postgres

    Reader->>Page: Open the post
    Page-->>Reader: HTML, with an image address
    Reader->>Media: GET /media/posts/3
    Media->>Db: Read ImageData, ContentType, Status, AuthorId
    alt No picture, or the visitor may not read the post
        Media-->>Reader: Not found
    else The visitor may read it
        Media-->>Reader: The image bytes
    end
```
