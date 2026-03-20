Remove-Item ..\QuickLook.Plugin.Hdf5Viewer.qlplugin -ErrorAction SilentlyContinue

$files = Get-ChildItem -Path ..\bin\Release\ -Exclude *.pdb,*.xml
Compress-Archive $files ..\QuickLook.Plugin.Hdf5Viewer.zip
Move-Item ..\QuickLook.Plugin.Hdf5Viewer.zip ..\QuickLook.Plugin.Hdf5Viewer.qlplugin
