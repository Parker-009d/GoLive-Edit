# GoLive Insights for Android

This is a native Android app package that opens the GoLive Edit insights dashboard in an app window. Partner Center, GitHub, and other off-site links open in the phone's browser so normal account sign-in works.

## APK build

The repository workflow builds a debug-signed APK and attaches it as a downloadable Actions artifact. It runs on pull requests that change this app and on pushes to `main`.

Package: `com.golive.insights`  
Minimum Android: 6.0 (API 23)  
App version: 1.0.0

The Microsoft Store analytics section still opens Partner Center reports. Private Store metrics need a secure authenticated service and are not embedded in the app.

