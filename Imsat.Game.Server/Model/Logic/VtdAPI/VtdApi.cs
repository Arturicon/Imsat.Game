namespace Imsat.Game.Model.Api
{
    public class VtdApi
    {
        public static void Initialize(IVtdApi api) { Current = api; }
        public static IVtdApi Current { get; private set; }
    }
}
