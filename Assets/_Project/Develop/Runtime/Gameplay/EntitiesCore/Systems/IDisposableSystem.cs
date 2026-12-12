namespace Runtime.Gameplay.EntitiesCore.Systems
{
    public interface IDisposableSystem : IEntitySystem
    {
        public void OnDispose();
    }
}