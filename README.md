# CollectionViewHandler2Crash
This repository demonstrates a crash with the 'CollectionViewHandler2'

- Run this App on an iPad
- Click the Button to show a Page with a CollectionView. This CollectionView has a Layout with a Span binded to a Column-Property
- Go back to the Start Page
- Rotate the Device 90°
- Click the Button again to show the Page with CollectionView again
Now it crashes when the Page set a new Column/Span Count

If you remove the CollectionViewHandler2 (see 'MauiProgram.cs') it doesn't crash. 
