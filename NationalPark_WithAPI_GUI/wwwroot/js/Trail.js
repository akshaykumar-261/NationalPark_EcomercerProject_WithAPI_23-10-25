var dataTable;
$(document).ready(function () {
    loadDataTable();
});
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "Trail/GetAll",
            "type": "GET",
            "dataType": "json"
        },
        "columns": [
            { "data": "nationalPark.name", "width": "15%" },
            { "data": "name", "width": "15%" },
            { "data": "distance", "width": "15%" },
            { "data": "elevation", "width": "15%" },

            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                    <a href="Trail/Upsert/${data}" class="btn btn-primary">
                    <i class="fas fa-edit"></i>
                    <a>
                    <a  class="btn btn-danger" onclick=Delete('Trail/Delete/${data}')>
                    <i class="fas fa-trash-alt"></i>
                    <a>
                    </div>
                    `;
                }
            }
        ]
    })
}
function Delete(url) {
    swal({
        title: "Are You Sure To Delete Data",
        text: "Delete Information!!!",
        icon: "error",
        buttons: true,
        dangerModel: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                dataType: "json",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dataTable.ajax.reload();
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    })
}