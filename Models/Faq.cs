namespace OctoCon.Web.Models;

public class FaqItem
{
    public string Question { get; set; } = string.Empty;
    /// <summary>
    /// Antwort als HTML. Wird ungefiltert mit Html.Raw ausgegeben – nur vertrauenswürdige,
    /// redaktionell gepflegte Inhalte verwenden. Sobald Inhalte über ein CMS oder von
    /// Dritten kommen, muss vor der Ausgabe ein HTML-Sanitizer eingesetzt werden.
    /// </summary>
    public string AnswerHtml { get; set; } = string.Empty;
}

public class FaqCategory
{
    public string Title { get; set; } = string.Empty;
    public List<FaqItem> Items { get; set; } = new();
}

public class FaqRule
{
    public string IconKey { get; set; } = string.Empty;
    /// <summary>
    /// Regeltext als HTML. Wird ungefiltert mit Html.Raw ausgegeben – nur vertrauenswürdige,
    /// redaktionell gepflegte Inhalte verwenden. Sobald Inhalte über ein CMS oder von
    /// Dritten kommen, muss vor der Ausgabe ein HTML-Sanitizer eingesetzt werden.
    /// </summary>
    public string TextHtml { get; set; } = string.Empty;
}

public class FaqPageModel
{
    public List<FaqRule> Rules { get; set; } = new();
    public List<FaqCategory> Categories { get; set; } = new();
}
