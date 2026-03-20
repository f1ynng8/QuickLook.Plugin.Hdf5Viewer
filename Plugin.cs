using System.IO;
using System.Windows;
using QuickLook.Common.Plugin;

namespace QuickLook.Plugin.Hdf5Viewer
{
    public class Plugin : IViewer
    {
        public int Priority => 0;

        public void Init() { }

        public bool CanHandle(string path)
        {
            return !Directory.Exists(path) &&
                   (path.ToLower().EndsWith(".h5") ||
                    path.ToLower().EndsWith(".hdf5") ||
                    path.ToLower().EndsWith(".hdf") ||
                    path.ToLower().EndsWith(".he5"));
        }

        public void Prepare(string path, ContextObject context)
        {
            context.PreferredSize = new Size { Width = 900, Height = 600 };
        }

        public void View(string path, ContextObject context)
        {
            var panel = new Hdf5PreviewPanel();
            panel.Load(path);

            context.ViewerContent = panel;
            context.Title = Path.GetFileName(path);
            context.IsBusy = false;
        }

        public void Cleanup() { }
    }
}
