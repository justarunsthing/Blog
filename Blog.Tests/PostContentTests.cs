using Blog.Services;

namespace Blog.Tests;

public class PostContentTests
{
    [Fact]
    public void Normalize_turns_a_pasted_html_document_back_into_markup()
    {
        var pasted = "<p>&lt;p&gt;A blog is a subject.&lt;/p&gt;&lt;h2&gt;A post&lt;/h2&gt;</p>";

        var content = PostContent.Normalize(pasted);

        Assert.Equal("<p><p>A blog is a subject.</p><h2>A post</h2></p>", content);
    }

    [Fact]
    public void Normalize_leaves_a_real_post_with_a_code_sample_alone()
    {
        var written = "<p>The class is below.</p><pre><code>&lt;p&gt;not a paragraph&lt;/p&gt;</code></pre>";

        Assert.Equal(written, PostContent.Normalize(written));
    }
}
