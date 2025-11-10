using System.ComponentModel.DataAnnotations.Schema;

public class PassedInterview : BaseEntity
{
    public string NameOfProfession { get; set; }
    public string Industry { get; set; }
    public int CountOfScore { get; set; }
    public int CountOfSuccessScore { get; set; }

    [Column(TypeName = "jsonb")]
    public List<Question> Questions { get; set; }
    public string Level { get; set; }
    public string UserId { get; set; }
}