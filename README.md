# Book Store App

## Instructions (After you have cloned the repository to a local directory)
1. Go to the directory that the repository code was cloned to.
2. You will see 2 folders inside, one is named **api** and the other **ui**.
    * The **api** folder holds the code for the API project written withe C# and .Net 10 in a folder named **BookStore**.
    * The **ui** folder holds the code for the web UI written written with HTML, Typescript, Angular v21, PrimeNG v21, and Tailwind CSS in a folder named **book-store**.

## How to run API application from Visual Studios 2026 in GUI
3. Using your File Explorer in Windows (Finder in Mac) navigate to the inside of the **BookStore** folder in the **api** folder, where you will see the **BookStore.sln** file. 
4. Double click on the **BookStore.sln** file and it will open up Visual Studio 2026 with all the projects and their files displayed in the **Solution Explorer**, which usually is a panel with it's tab being at the top right.
5. If the **Solution Explorer** panel is not already open, just click on the side tab with the the name **Solution Explorer**.
6. Right click (Two-Finger tap/Control click in Mac) the solution which is the entity at the top of the **Solution Explorer** display hierarchy with the name of the solution **Solution 'BookStore'**. 
7) In the context menu that appears, click the **Restore Nuget Packages** option. This will restore all the packages required to run the application. Wait for all packages to restore. You can see the status in the bottom left corner.
8) Right click (Two-Finger tap/Control click in Mac) on the **BookStore.Api** project and click **Set as Startup Project** option the context menu.
9) Open the **Package Manager Console** by clicking it's tab with the same name at the bottom. 
    * If for any reason the **Package Manager Console** is not an availble tab at the bottom, you can click on the **View** menu at the top, hover over the **Other Windows** option and on the sub menu that pops out, click on **Package Manager Console** and it should appear at the bottom.
10) Run the command **Update-Database** in the **Package Manager Console**. This will create the SQLite database for the application. 
    * You will likely see a few logged messages such as **Build started...**, **Build Succeeded.**, and some SQL commands that will be executed against the database. When you see **Done.**, that means the operation is complete and database is ready for use.
    * The database will appear as a file named **bookstore.db** under the **BookStore.Api** project. 
11) At the top in the middle you will see a green arrow pointing to the right, and likely will see **https** by it. Right after **https**, you will see an arrow pointing down. Click the arrow pointing down and choose **http** from the menu.
    * This tells Visual Stuido to use the **http** launch profile when running the application. This means the the application will run without using a TSL/SSL certificate and the communication will not be encrypted between the API and it's clients. 
    * This is required to work with the current version of the UI application in this demo. Otherwise more configuration would be needed on the UI side for this demo application. KISS (Keeping it simple stupid)
12) Now click on the green arrow pointing right to start running the application.
    * A prompt should pop up with the first message saying **Now listening on: http://localhost:5111**

## How to run API application from CLI tool

### Software System Prerequisites for running API application from CLI. (Not getting into hardware)
While I have no doubt the intended audience for this repository already has computers that meet the requirements to run this application, I just want to be sure that I gave all the neccessary information, in case their is any reason that it does not seem to work.

- **.Net SDK 10.\*** must be installed. Even if you have **.Net SDK 11** installed, to remove all doubt, make sure **.Net SDK 10.\*** is installed. If anyone needs it, here is the [download link](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
    * The .Net SDK in general gives access to the **dotnet** CLI command.
    * Run the command **dotnet --info** to see which versions of .Net SDK is installed on you system.
- **Entity Framework Core Tools for .NET CLI version 10.\*** or higher needs to be installed.
    * This is an extension to the **dotnet CLI** command, so even if you already have the .Net SDK installed, you must install this separately. 
    * Run **dotnet tool list --global** to see a list of all donet tools you have on your system and thier versions.
    * Run **dotnet tool install --global dotnet-ef** to install the tool.
    * Run **dotnet tool update --global dotnet-ef** if you need to upgrade.

## Back to Instructions to run API application from CLI
3) Using your preferred CLI, navigate to the inside of the **BookStore** folder in the **api** folder, where the **BookStore.sln** file resides.
    * File Path from cloned root folder should be **.\api\BookStore**.
    * Run the **dir** command (**li** on Mac) to view all the content of the directory to be sure the **BookStore.sln** resides in that location.
4) Run the command **dotnet restore** to restore all the packages needed for the application to run.
5) Navigate to the inside of **BookStore.Api** folder, which is in the same folder as the **BookStore.sln** file.
    * File path from cloned root folder should be **.\api\BookStore\BookStore.Api**.
    * Run the **dir** command (**li** on Mac) to view all the contents of the directory to be sure the **BookStore.Api.csproj** resides in that location.
6) Run the command **dotnet ef database update** to create the SQLite database file.
    * You will likely see a few logged messages such as **"Build started..."**, **"Build Succeeded."**, and some SQL commands that will be executed against the database. When you see **Done.**, that means the operation is complete and database is ready for use.
    * The database will be a file named **bookstore.db** in the **BookStore.Api** project folder. 
    * Run the **dir** command (**li** on Mac) to view the database that was created.
7) In the same folder location, run the command **dotnet run** to start running the application.
    * The CLI you are using should now show the first message as **Now listening on: http://localhost:5111** and continuing to run showing any logs from the aplication. (You will have to use another CLI for running the UI and other things.) 
    * By default, the **dotnet** CLI tool uses the first available launch profile in the project's **launchSettings.json** file in the **Properties** folder, so it should run using **http** and not **https**.
    * If for any reason it is running on **https** and the first message in the prompt says **Now listening on: https://localhost:7137**, stop the application by pressing Ctrl-C with focus on the CLI and run the command **dotnet run --launchProfile http** to ensure it using the **http** launch profile.

## How to run the UI application from CLI (Don't really think there's any other way, right?)

### Software System Prerequisites for running UI application. (Not getting into hardware)
Again, I have no doubt the intended audience has everything they need on their computers. Just trying to be thorough about the matter.

- **Node.js v20.19.0** or higher needs to be install for the UI applicaiton to run on your computer. If anyone needs it, here is the [download link](https://nodejs.org/en/download). **Using Node.js v22 or higher is recommended.** Run the **node --version** command to see the version currently installed.


1) Using your preferred CLI, navigate to the inside of the **book-store** folder in the **ui** folder.
    * File path from cloned root folder should be **.\ui\book-store**.
    * Run the **dir** command (**li** on Mac) to view all content in the directory, like **package.json**, **angular.json**, the **src** folder, etcetera.
2) Run the command **npm install** to install the packages required to run the UI application.
3) From the same folder location run the command **ng serve** to run the application.
    * You will see logs in the CLI showing the build process, when you see **Local: http://localhost:4200/** at the bottom right before the last line, it is ready.
4) With both apps running simultaneously, open up your preferred browser, type **http://localhost:4200/** in the address bar, and press enter.
5) Enjoy!!!!!!!

## Issues you may notice with the UI
1) Some of the PrimeNG controls seem to show an invalid state before they are touched or in a dirty state. I did my best with this, but from my research it seems to that is an issue with PrimeNG that needs to be addressed specifically with the "pInputText" attribute that is used in the ```<input type="text" />``` element.
2) **(Fixed)** With the paging, even though every things operates as it should, sometimes the wrong page link seems to be highlighted. For example, you are on page 1, but the 2 link is highlighted. Again, it still operates correctly, but the UI would definitely throw some people off. This as well seems to be a problem with the PrimeNG library.
3) If these are just things I am missing, I am humble enough to realize I don't see and know everything and would be more than willing to hear what the solutions would be. I could have kept researching, but time is a precious commodity, as some would say. 

## Architectual decision worth mentioning
In the Part 2 - Web (Angular 21) section of your Technical Assessment document, a bullet point states "Implement the Repository pattern", where one would make repository interfaces in the Application layer and concrete implementations in the Infrastructure layer. Specifically it states this for the Searching the Open Library and doing the CRUD operations for the book store. I decided to go with the Port/Adpater pattern on this. The reason for my decision was the API I built does not just return the data, it returns the data wrapped in responses that hold extra information such as the status of the response, defined messages, paging information, and any other data miscellaneous that would be useful. Now, if I had made the API to simply return data get/retrieval endpoints and nothing for the the create/post, update/put/patch, and deletes/delete endpoints, I would have implemented the Repository pattern on the UI side. However, with how I constructed the API, it seemed to make more sense conceptually to make them Services with Ports, which are interfaces for services in the Application layer, and Adapters, which are concrete implementations of the service interfaces in the Infrastructure layer. Also, construction of the response objects as DTOs in the Application layer that immulate and hold the data for the responses objects from the API, inorder to follow the Clean Architecture pattern, I was forced to move in this direction. Everything thing else pretty much follows the spirit of what is written in the Technical Assessment document. In the end, it ultimately acheives the same goal. Just a small matter of naming and location of interfaces, classes, and folders. This may not be a big deal, I just wanted to show I was attentive to what was written in the technical assessment document, that this was an intentional decision, and finally, give reasoning for the decision. 

## Location of the Raw SQL
In the technical assessment docuement, it asked for me to use raw SQL that would be used against the SQLite database. If I am understanding correctly, there was a suggestion made to use the raw SQL to pull genres for the genre options drop down for filtering books. It also said to use GROUP BY in the raw SQL. All of these things were done. Finally, it said show the location of this raw SQL. [Click this link to go to the file with the line marked where the raw SQL statement starts](https://github.com/stjonathanmark/book-store/blob/8e0a040691e62fd0cb37e2e431cc4fa8809cb58d/api/BookStore/BookStore.Infrastructure/Repositories/BookRepository.cs#L20).

## Function I would like to point out.
In the technical assessment, it says we must show loading messages. With the database being not just being on my local computer, but a file in the exact same location of the project, the data operations would be done so fast and there would not be time to see the loading messages in some instances. So I created a sleep function that can be used to extend the loading time so that one would have enough time to see and read the messages. Not intended for production, just for development and testing. The definition of the function is [here](https://github.com/stjonathanmark/book-store/blob/8e0a040691e62fd0cb37e2e431cc4fa8809cb58d/ui/book-store/src/app/presentation/components/book-data-table/book-data-table.ts#L29), and it is being used [here](https://github.com/stjonathanmark/book-store/blob/8e0a040691e62fd0cb37e2e431cc4fa8809cb58d/ui/book-store/src/app/presentation/components/book-data-table/book-data-table.ts#L76). As you can see, it is being used right before the loading status is being set to false. This can be done for any of the methods where data is being loaded. I am only using it for the genre filtering. Feel free to use it as you wish. 

# Thank You for this Opportunity. 
## Please excuse any grammatical and/or spelling errors. 