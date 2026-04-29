namespace BlogAtor.Store.Sql.Data;

using BlogAtor.Framework.Entity;

public interface IDbEntity<ET> where ET : EntityBase
{
    public ET ToEntity();
}
