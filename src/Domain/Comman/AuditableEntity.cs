using Domain.Comman;

public class AuditableEntity : Entity
{
    public DateTimeOffset CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset LastModifiedDate { get; set; }
    public string? LastModifiedBy { get; set; }

    public AuditableEntity() : base()
    {

    }

     public AuditableEntity(Guid id ) : base(id)
    {

    }

}