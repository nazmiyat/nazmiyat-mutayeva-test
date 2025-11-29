$(document).ready(function () {

    let timer = null;

    $('#searchInput').on('keyup search', function () {
        let value = $(this).val();

        clearTimeout(timer);

        timer = setTimeout(function () {
            $.ajax({
                url: '/api/employees/search',
                method: 'get',
                data: { term: value },
                success: function (response) {
                    $("#employees").html(response);
                    console.log(response);
                }
            });
        }, 300);
    });


    $(document).on('click', '.editEmployee', function (event) {
        var itemId = $(this).data('id');

        var requestToken = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/api/employees/get/' + itemId,
            type: 'get',
            contentType: 'application/json',
            headers: {
                'RequestVerificationToken': requestToken
            },
            success: function (response) {
                $("#actionModalContainer").html(response);
                console.log(response);
                $('#actionModal').modal('show');    // Open the modal
            },
            error: function (data) {
                alert("Something went wrong! " + data);
            },
        });
    });


    $(document).on('click', '.btnDelete', function () {
        const itemId = $(this).data('id');
        console.log("Deleting row:", itemId);

        $('#delId').val(itemId);         // Set the ID in the hidden input field
        $('#confirmDeleteModal').modal('show');    // Open the modal
    });


    $(document).on('submit', '.actionForm', function (event) {
        event.preventDefault(); // Prevent default form submission

        var requestToken = $('input[name="__RequestVerificationToken"]').val();

        var empId = $("#EmployeeID").val();
        var fullname = $("#fullName").val();
        var position = $("#position").val();
        var department = $("#department").val();
        var hiredate = $("#hiredate").val();
        var email = $("#email").val();
        var phone = $("#phone").val();
        var salary = parseFloat($("#salary").val());

        var employee = JSON.stringify({
            EmployeeID: empId,
            FullName: fullname,
            Position: position,
            Department: department,
            HireDate: hiredate,
            Email: email,
            Phone: phone,
            Salary: salary
        });

        $.ajax({
            url: '/api/employees/AddOrEdit',
            type: 'post',
            contentType: 'application/json',
            data: employee,
            headers: {
                'RequestVerificationToken': requestToken
            },
            success: function (data) {
                alert("Operation completed successfully!");

                $("#EmployeeID").val(0);
                $("#fullName").val('');
                $("#position").val('');
                $("#department").val('');
                $("#hiredate").val('');
                $("#email").val('');
                $("#phone").val('');
                $("#salary").val('');

                $('#actionModal').modal('hide');
                $("#employees").load(location.href + " #employees");

            },
            error: function (data) {
                alert("Something went wrong! " + data);
            },
        });
    });


    $('#delConfirm').on('click', function (event) {
        event.preventDefault(); // Prevent default form submission

        var requestToken = $('input[name="__RequestVerificationToken"]').val();
        var id = $("#delId").val();
        $.ajax({
            url: '/api/employees/delete',
            type: 'delete',
            contentType: 'application/json',
            data: id,
            headers: {
                'RequestVerificationToken': requestToken
            },
            success: function (response) {
                alert("Operation completed successfully!");

                $('#confirmDeleteModal').modal('hide');    // Close the modal

                $("#employees").load(location.href + " #employees");

                $("#delId").val();
            },
            error: function (data) {
                alert("Something went wrong! " + data);
            },
        });
    });


    $(document).on('click', '.sortAndFilter', function (event) {
        var columnName = $(this).data('name');

        event.preventDefault(); // Prevent default form submission

        var requestToken = $('input[name="__RequestVerificationToken"]').val();
        var id = $("#delId").val();
        $.ajax({
            url: '/api/employees/sort',
            type: 'get',
            contentType: 'application/json',
            data: { sortBy: columnName, sortDir: "asc" },
            headers: {
                'RequestVerificationToken': requestToken
            },
            success: function (response) {
                $("#employees").html(response);
                console.log(response);
            },
            error: function (data) {
                alert("Something went wrong! " + data);
            },
        });
    });


    $("#excelBtn").on('click', function (event) {
        event.preventDefault(); // Prevent default form submission

        var requestToken = $('input[name="__RequestVerificationToken"]').val();
        $.ajax({
            url: '/api/documents/create',
            type: 'get',
            contentType: 'application/json',
            headers: {
                'RequestVerificationToken': requestToken
            },
            success: function (response) {

                console.log(response);

                // Update download link
                $('#excelDownloadLink').attr('href', response.url).text("Download Excel");

                // Fetch the Excel file as ArrayBuffer
                fetch(response.url)
                    .then(res => res.arrayBuffer())
                    .then(buffer => {
                        // Read Excel using SheetJS
                        const workbook = XLSX.read(buffer, { type: "array" });

                        // Take first sheet
                        const firstSheet = workbook.Sheets[workbook.SheetNames[0]];

                        // Convert to HTML table
                        const html = XLSX.utils.sheet_to_html(firstSheet, { editable: false });

                        // Inject into modal
                        $('#excelPreviewTable').html(html);

                        // Show Bootstrap modal
                        const modal = new bootstrap.Modal(document.getElementById('excelModal'));
                        modal.show();
                    })
                    .catch(err => console.error("Failed to preview Excel", err));








                //document.getElementById('excelDownloadLink').href = response.url;

                //let fileUrl = window.location.origin + response.url;

                //document.getElementById('excelFrame').src =
                //    `https://view.officeapps.live.com/op/embed.aspx?src=${encodeURIComponent(fileUrl)}`;

                //document.getElementById('excelModal').style.display = 'block';

                //new bootstrap.Modal(document.getElementById('excelModal')).show();

            },
            error: function (data) {
                alert("Something went wrong! " + data);
            },
        });
    });


});






