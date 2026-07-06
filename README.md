Athletics Manager is a cross-platform distributed application developed to manage participant registrations for a children's athletics competition. The system is designed to be used simultaneously across multiple registration offices in a city, guaranteeing data consistency and real-time synchronization of the information displayed to all connected operators.  

Key Features:

-Secure Authentication: Controlled access for office operators (Login/Logout), with the web client secured via JWT (JSON Web Tokens).  
-Registration Management: Enables registering participants by entering their name and SSN (CNP) for a maximum of two athletic events. The system enforces business rules based on age groups (6-8 years, 9-11 years, 12-15 years) and their available events (50m, 100m, 1000m, 1500m).
-Search & Filter: Operators can easily search for children who are already registered by filtering by a specific event and age category.  
-Real-Time Synchronization: Automatic UI updates across all active clients (desktop and web) whenever a registration is added or modified, utilizing WebSockets for real-time web notifications.  
-Data Modification: Allows operators to update an existing participant's records (adding or removing events) while strictly respecting the maximum limit of two events per child.

Architecture & Technologies:

-Backend (Server): C# (.NET).  
-Database & ORM: SQLite integrated with Entity Framework Core for data persistence and mapping.  
-Desktop Client: C# with Windows Forms (developed in JetBrains Rider).  
-Web Client: React.  
-Communication & APIs:RESTful Services for the React web client, gRPC for fast and efficient cross-platform communication.  
Design Patterns: The system relies on a Custom Request/Response protocol with JSON serialization, utilizing the Proxy, Worker, and Distributed -Observer patterns to manage concurrent connections and real-time updates.
