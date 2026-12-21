# Leave a comment

The comment is saved before any email is sent. A burst of comments sends one notification in ten minutes. If the email fails, the wait is cleared and the comment stays on the page.

```mermaid
sequenceDiagram
    actor Reader
    participant Site as Comments/Create
    participant Db as Postgres
    participant Mail as Brevo

    Reader->>Site: Submit a comment
    Site->>Db: Load the post
    alt The visitor cannot read the post
        Site-->>Reader: Not found
    else The comment is valid
        Site->>Db: Save the comment
        Site->>Db: May this notification send?
        alt A notification already went out in the last 10 minutes
            Db-->>Site: No
        else The wait has passed
            Db-->>Site: Yes, and record this send
            Site->>Mail: Email the administrator
            alt The send fails
                Mail-->>Site: Error
                Site->>Db: Clear the wait
            end
        end
        Site-->>Reader: Back to the post, comment already visible
    end
```
