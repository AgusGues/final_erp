let currentPage = 1;
const pageSize = 5;

function loadItems(search = "") {
    $.ajax({
        url: `/item/api?page=${currentPage}&pageSize=${pageSize}&search=${search}`,
        method: "GET",
        success: function (resp) {
            if (resp.status === "success") {
                const tbody = $("#itemTableBody");
                tbody.empty();

                resp.data.forEach(item => {
                    tbody.append(`
                        <tr>
                            <td>${item.itemCode}</td>
                            <td>${item.itemName}</td>
                            <td>${item.itemType}</td>
                            <td>
                                <button class="btn btn-warning btn-sm" onclick="editItem(${item.itemId})">Edit</button>
                                <button class="btn btn-danger btn-sm" onclick="deleteItem(${item.itemId})">Delete</button>
                            </td>
                        </tr>
                    `);
                });

                // Pagination
                const totalPages = Math.ceil(resp.data.length / pageSize);
                const pagUl = $("#pagination");
                pagUl.empty();
                for (let i = 1; i <= totalPages; i++) {
                    pagUl.append(`
                        <li class="page-item ${i === currentPage ? 'active' : ''}">
                            <a class="page-link" href="#" onclick="gotoPage(${i})">${i}</a>
                        </li>
                    `);
                }
            } else {
                showAlert(resp.message, "danger");
            }
        },
        error: function () {
            showAlert("Server error", "danger");
        }
    });
}

function gotoPage(p) {
    currentPage = p;
    loadItems($("#searchInput").val());
}

function showAlert(msg, type = "danger") {
    $("#alertContainer").html(`<div class="alert alert-${type}">${msg}</div>`);
    setTimeout(() => $("#alertContainer").html(""), 5000);
}

$("#btnSearch").click(() => loadItems($("#searchInput").val()));

$("#btnAdd").click(() => {
    $("#modalTitle").text("Add Item");
    $("#itemId").val("");
    $("#itemCode").val("");
    $("#itemName").val("");
    $("#itemType").val("Inventory");
    $("#baseUnitId").val("");
    new bootstrap.Modal(document.getElementById('modalItem')).show();
});

$("#itemForm").submit(function (e) {
    e.preventDefault();
    const id = $("#itemId").val();
    const data = {
        ItemCode: $("#itemCode").val(),
        ItemName: $("#itemName").val(),
        ItemType: $("#itemType").val(),
        BaseUnitId: parseInt($("#baseUnitId").val())
    };
    const url = id ? `/item/api/${id}` : `/item/api`;
    const method = id ? "PUT" : "POST";

    $.ajax({
        url: url,
        method: method,
        contentType: "application/json",
        data: JSON.stringify(data),
        success: function (resp) {
            if (resp.status === "success") {
                $("#modalItem").modal("hide");
                loadItems($("#searchInput").val());
            } else showAlert(resp.message);
        },
        error: function () { showAlert("Server error"); }
    });
});

function editItem(id) {
    $.ajax({
        url: `/item/api/${id}`,
        method: "GET",
        success: function (resp) {
            if (resp.status === "success") {
                const item = resp.data;
                $("#modalTitle").text("Edit Item");
                $("#itemId").val(item.itemId);
                $("#itemCode").val(item.itemCode);
                $("#itemName").val(item.itemName);
                $("#itemType").val(item.itemType);
                $("#baseUnitId").val(item.baseUnitId);
                new bootstrap.Modal(document.getElementById('modalItem')).show();
            } else showAlert(resp.message);
        }
    });
}

function deleteItem(id) {
    if (confirm("Are you sure to delete this item?")) {
        $.ajax({
            url: `/item/api/${id}`,
            method: "DELETE",
            success: function (resp) {
                if (resp.status === "success") loadItems($("#searchInput").val());
                else showAlert(resp.message);
            },
            error: function () { showAlert("Delete failed"); }
        });
    }
}

$(document).ready(() => loadItems());
