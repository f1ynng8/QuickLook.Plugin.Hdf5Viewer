using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using PureHDF;

namespace QuickLook.Plugin.Hdf5Viewer
{
    public class Hdf5Node
    {
        public string Name { get; set; }
        public string Icon { get; set; }
        public string FullPath { get; set; }
        public bool IsDataset { get; set; }
        public ObservableCollection<Hdf5Node> Children { get; set; } = new();
    }

    public partial class Hdf5PreviewPanel : UserControl
    {
        private IH5Group _root;

        public Hdf5PreviewPanel()
        {
            InitializeComponent();
        }

        public void Load(string path)
        {
            _root = H5File.OpenRead(path);
            var rootNode = BuildGroupNode(_root, "/");
            TreeView.Items.Add(rootNode);

            // 默认选中根节点
            TreeView.Loaded += (s, e) =>
            {
                if (TreeView.ItemContainerGenerator.ContainerFromIndex(0) is TreeViewItem item)
                {
                    item.IsSelected = true;
                    item.IsExpanded = true;
                }
            };
        }

        private Hdf5Node BuildGroupNode(IH5Group group, string displayName, string parentPath = "/")
        {
            var fullPath = parentPath == "/" ? "/" : parentPath;
            var node = new Hdf5Node
            {
                Name = displayName,
                Icon = "📁",
                FullPath = fullPath,
                IsDataset = false
            };

            foreach (var child in group.Children())
            {
                var childPath = fullPath == "/" ? $"/{child.Name}" : $"{fullPath}/{child.Name}";
                if (child is IH5Group childGroup)
                    node.Children.Add(BuildGroupNode(childGroup, child.Name, childPath));
                else if (child is IH5Dataset dataset)
                    node.Children.Add(BuildDatasetNode(dataset, child.Name, childPath));
            }

            return node;
        }

        private Hdf5Node BuildDatasetNode(IH5Dataset dataset, string displayName, string fullPath)
        {
            var dims = string.Join("x", dataset.Space.Dimensions);
            return new Hdf5Node
            {
                Name = $"{displayName}  [{dims}]",
                Icon = "📊",
                FullPath = fullPath,
                IsDataset = true
            };
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is not Hdf5Node node) return;

            DetailTitle.Text = node.Name;
            AttributeList.Items.Clear();

            if (node.IsDataset)
            {
                var dataset = _root.Dataset(node.FullPath);
                DetailType.Text = $"Dataset  |  类型: {dataset.Type.Class}  |  维度: {string.Join("x", dataset.Space.Dimensions)}";
                LoadAttributes(dataset);
            }
            else
            {
                var group = node.FullPath == "/" ? _root : _root.Group(node.FullPath);
                DetailType.Text = "Group";
                LoadAttributes(group);
            }
        }

        private void LoadAttributes(IH5Object obj)
        {
            foreach (var attr in obj.Attributes())
            {
                string value;
                try
                {
                    value = attr.Type.Class switch
                    {
                        H5DataTypeClass.String => ReadAttrString(attr),
                        H5DataTypeClass.VariableLength => ReadAttrString(attr),
                        H5DataTypeClass.FloatingPoint => ReadAttrNumeric<double>(attr),
                        H5DataTypeClass.FixedPoint => ReadAttrNumeric<long>(attr),
                        _ => $"({attr.Type.Class})"
                    };
                }
                catch (Exception ex) { value = $"(读取失败: {ex.Message})"; }

                AttributeList.Items.Add(new KeyValuePair<string, string>(attr.Name, value));
            }
        }

        private string ReadAttrString(IH5Attribute attr)
        {
            if (attr.Space.Type == H5DataspaceType.Scalar)
                return attr.Read<string>();
            return string.Join(", ", attr.Read<string[]>());
        }

        private string ReadAttrNumeric<T>(IH5Attribute attr) where T : struct
        {
            if (attr.Space.Type == H5DataspaceType.Scalar)
                return attr.Read<T>().ToString();
            return string.Join(", ", attr.Read<T[]>());
        }
    }
}
