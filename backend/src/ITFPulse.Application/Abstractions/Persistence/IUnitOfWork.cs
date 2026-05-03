namespace ITFPulse.Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        void SaveChanges();
    }
}
