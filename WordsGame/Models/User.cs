namespace WordsGame.Models;

public class User
{
    public int id {get;}
    public String name {get;set;}
    public Language language {get;set;}

    public User(int id, string name, Language language)
    {
        this.id = id;
        this.name = name;
        this.language = language;
    }
}