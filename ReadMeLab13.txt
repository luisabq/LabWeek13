Weather + Web Images + PlayFab (Unity)
Group Members: Luisa Brizolim
https://youtu.be/IEs3u8YDXPM 
Setup
1. Project Setup
* Imported TextMeshPro essentials for the dropdown.
* Went to Edit > Project Settings > Player > Other Settings and set Allow downloads over HTTP to Always Allowed.
* Added all the scripts to the Assets/Scripts/ folder.
2. Weather System
* Imported the Fantasy Skybox FREE asset, which includes 8 different skyboxes.
* Created a free OpenWeatherMap account and generated an API key.
* Saved the key in an apikey.txt file in the project folder and added it to .gitignore so it wouldn't be uploaded to GitHub.
* Made sure the scene had a Directional Light.
* Created an empty GameObject called Weather and added the WeatherManager and SceneWeatherController scripts.
* Assigned the Weather Manager, Directional Light, and skybox materials in the Inspector.
* Tested the 5 cities to make sure the weather information, skybox, and lighting changed correctly.
3. Image Billboards
* Created an empty GameObject called ImageManager and attached the ImageManager script.
* Created 3 flattened cubes and added the Billboard script to each one.
* Used 3 public-domain images from different websites and added their URLs in the Inspector.
* Duplicated the cubes to test the image caching system.
* Checked the Console to make sure each image was downloaded only once (DOWNLOADING) and the duplicates used the cached versions (CACHE HIT).
4. PlayFab
* Created a free PlayFab account and set up a new Title.
* Imported the PlayFab Unity SDK following Essam's tutorial.
* Created an empty GameObject called PlayFab and attached the PlayFabAnalytics script.
* Entered the Title ID and connected the Weather controller.
* Tested the login and switched between cities to check that the information was being sent to PlayFab.
* Checked the PlayFab dashboard for the LastCity player data and city_selected events.
Testing
For the video, I showed:
* All 5 cities and how the skybox, lighting, and weather information change.
* The Console printing the weather JSON.
* The images downloading once and the duplicated billboards using the cached images.
* The PlayFab login and city selection events in the Console and dashboard.
Submission
* Public GitHub repository with the project files (excluding apikey.txt).
* Video showing the systems working.
* README with group member information.