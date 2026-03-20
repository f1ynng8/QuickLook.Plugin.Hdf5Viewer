![QuickLook icon](https://user-images.githubusercontent.com/1687847/29485863-8cd61b7c-84e2-11e7-97d5-eacc2ba10d28.png)

# QuickLook.Plugin.Hdf5Viewer

This plugin makes [QuickLook](https://github.com/QL-Win/QuickLook) preview HDF5 files on Windows.
<p align="center">
  <img src="./Resources/preview.png" alt="preview" width="700" align="top" />
</p>

## Try out

1. Go to [Release page](https://github.com/QL-Win/QuickLook.Plugin.Hdf5Viewer/releases) and download the latest version.
2. Make sure that you have QuickLook running in the background. Go to your Download folder, and press <key>Spacebar</key> on the downloaded `.qlplugin` file.
3. Click the “Install” button in the popup window.
4. Restart QuickLook.
5. Find an HDF5 file with one of the following extensions: .h5, .hdf5, .hdf, or .he5.
6. Select the file and press <key>Spacebar</key>.

## Development

 1. Clone this project. Do not forget to update submodules.
 2. Run `git tag x.y.z` to specify a version 
 2. Build project with `Release` profile in Visual Studio or run `dotnet build -c Release` in the project dir.
 3. Run `powershell -File "pack-zip.ps1"` in Scripts dir.
 4. You should find a file named `QuickLook.Plugin.Hdf5Viewer.qlplugin` in the project directory.

## License

MIT License.
