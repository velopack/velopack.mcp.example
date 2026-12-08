namespace Velopack.McpDemo.CSharp;

internal static class VelopackExtensions
{
    extension(UpdateManager)
    {
        public static UpdateManager? Current
        {
            get
            {
                UpdateManager updateManager = new(new Sources.VelopackFlowSource());
                if (updateManager.IsInstalled)
                {
                    return updateManager;
                }
                return null;
            }
        }
    }
}
