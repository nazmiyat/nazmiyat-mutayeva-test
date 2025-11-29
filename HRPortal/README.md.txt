README – ASP.NET MVC + API Routing + AJAX Setup
1. Project Overview

This project uses:

ASP.NET MVC (.NET 6/7/8)

MVC Controllers returning Views

API-style routes (prefixed with /api)

AJAX for dynamic partial view loading

Optional database seeding



2. Program.cs Configuration

Resulting URLs

View page: /api/employee/index

AJAX partial: /api/employee/partial


3.Database connection

Code-First: Add-Migration Create Initial

Update-Database




4. Partial Views Location
Recommended locations:

Controller partials: Views/Employee/_EmployeePartial.cshtml
Controller partials: Views/Employee/_EmployeeDeleteConfirmationPartial.cshtml
Controller partials: Views/Employee/_EmployeeToExcelPartial.cshtml
Controller partials: Views/Employee/_EmployeeActionPartial.cshtml

Render syntax:

@model Employee
<div>
<p>@Model.Name</p>
</div>



5. Common Issues & Fixes
Problem	Fix
404 on /api/...	Ensure app.MapControllers() exists
/api/api/...	Remove duplicated "api" in AJAX URL
Empty POST model	Use JSON.stringify + [FromBody]
Partial not loading	Check div id + success callback



6. Recommended Folder Structure
Controllers/
EmployeeController.cs


Views/
Employee/
Index.cshtml
_EmployeePartial.cshtml
Shared/
_Layout.cshtml

7.Used Libraries

SheetJS


End of README