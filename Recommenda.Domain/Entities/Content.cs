using Recommenda.Domain.Commons;
using Recommenda.Domain.Enums;

namespace Recommenda.Domain.Entities;

public class Content : BaseEntity
{
    private const int MinLength = 2;
    private const int MaxLength = 20;
    
    public string Title { get; private set; }
    public string Description { get; private set; }
    public int ReleaseYear { get; private set; }

    public ContentType? ContentType { get; private set; }
    
    public Content (string title, string description, int releaseYear, ContentType contentType = Enums.ContentType.Other)
    {

        UpdateTitle(title);
        
        if (string.IsNullOrEmpty(description))
            throw new Exception("Description is empty");

        Description = description;
        
        if (releaseYear < 1895 || releaseYear > DateTime.Now.AddYears(2).Year)
            throw new Exception("Release year must be greater than 1895");
        
        ReleaseYear = releaseYear;

        if (contentType == null) ContentType = Enums.ContentType.Other;
        ContentType = contentType;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrEmpty(title))
            throw new Exception("Title is empty");
        
        Title = title.Length switch
        {
            < MinLength => throw new Exception("Title must contain at least 2 characters."),
            > MaxLength => throw new Exception("Title must contain less than 20 characters."),
            _ => title
        };
    }
    
    public override string ToString()
    {
        return $"Filme {Title} - {ReleaseYear} -  {Description}";
    }
}