# Blog

An ASP.NET Core MVC blog. A blog is a subject. Posts live inside a blog. A post stays off the home page, the blog list, and search until it is Production.

Public discovery: `/feed` is the RSS feed of Production posts, `/sitemap.xml` lists the home page, public blogs, and Production posts, and `/robots.txt` points crawlers at the sitemap. Absolute URLs use the request host, so production emits the Render host.

The live site runs on Render at https://justarunsthing-tech-blog.onrender.com.

## What you can do

- Read blogs and posts. The home page lists blogs that have at least one Production post, five per page.
- Open a post by its slug at `/BlogPosts/{slug}`. Older `/BlogPosts/UrlFriendly/{slug}` addresses redirect there. Production and Preview open for anyone with the link. Incomplete returns Not Found unless the signed-in user is the author or an administrator. A missing page uses the site layout and sends `noindex`.
- Search Production posts by title, abstract, or body.
- Create a blog, with a name, description, and image. The create page requires the Administrator role.
- Write a post with an abstract, body, tags, an image, and a status of Incomplete, Preview, or Production. Preview and Incomplete posts send `noindex`. Production posts do not.
- Comment on a post. A new comment emails `MailSettings:Mail`. Comments inside a 10-minute window send one message. If sending fails, that wait is cleared and the comment is still saved.
- Sign in, register, reset a password, and manage an account. Those Identity pages send `noindex`. `robots.txt` still allows the rest of the site.
- Delete your own account from Personal data. The only administrator account cannot be deleted. The Delete personal data button warns before anything is removed.
- Moderate a comment. Moderation stores a revised body, a reason, the time, and the signed-in user. Reasons include offensive language, hate speech, threatening speech, and the other values on `ModerationType`.
- Send a message from the contact page. Mail goes out through the Brevo HTTP API.

Images for blogs, posts, and users are stored on the row (`ImageData` and `ContentType`) and served from `/media/blogs/{id}`, `/media/posts/{id}`, and `/media/users/{id}`. New accounts must confirm their email before they can sign in. The seeded administrator is already confirmed.

## Stack

- .NET 9, ASP.NET Core MVC, Razor, Identity
- Entity Framework Core, Npgsql, PostgreSQL
- Brevo HTTP API
- X.PagedList
