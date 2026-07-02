//JAVASCRIPT CODES FOR INDEX PAGES

//----------------------
//--------USER----------
//----------------------

$(document).ready(function () {
    loadUsers();
});

function loadUsers() {
    $.ajax({
        url: "/User/UserList",
        type: "GET",
        success: function (data) {

            var rows = "";

            $.each(data, function (i, item) {

                rows += "<tr>";
                rows += "<td>" + item.userId + "</td>";
                rows += "<td>" + item.fullName + "</td>";
                rows += "<td>" + item.age + "</td>";
                rows += "<td>" + item.gender + "</td>";

                rows += "<td>" +
                    "<button class='btn btn-warning btn-sm' onclick='editUser(" + item.userId + ")'>Edit</button> " +
                    "<button class='btn btn-danger btn-sm' onclick='deleteUser(" + item.userId + ")'>Delete</button>" +
                    "</td>";

                rows += "</tr>";
            });

            $("#userTable").html(rows);
        }
    });
}

//ADD USER

$("#btnAddUser").click(function () {

    clearUserForm();

    $("#userModal").modal("show");

    $("#btnSaveUser").show();
    $("#btnUpdateUser").hide();
});

$("#btnSaveUser").click(function () {

    var user = {
        FullName: $("#FullName").val(),
        Age: $("#Age").val(),
        Gender: $("#Gender").val()
    };

    $.ajax({
        url: "/User/AddUser",
        type: "POST",
        data: user,
        success: function () {

            $("#userModal").modal("hide");
            loadUsers();
            clearUserForm();
        }
    });
});

//EDIT USER

function editUser(id) {

    $.ajax({
        url: "/User/Edit?id=" + id,
        type: "GET",
        success: function (data) {

            $("#UserId").val(data.userId);
            $("#FullName").val(data.fullName);
            $("#Age").val(data.age);
            $("#Gender").val(data.gender);

            $("#userModal").modal("show");

            $("#btnSaveUser").hide();
            $("#btnUpdateUser").show();
        }
    });
}

//UPDATE USER

$("#btnUpdateUser").click(function () {

    var user = {
        UserId: $("#UserId").val(),
        FullName: $("#FullName").val(),
        Age: $("#Age").val(),
        Gender: $("#Gender").val()
    };

    $.ajax({
        url: "/User/Update",
        type: "POST",
        data: user,
        success: function () {

            $("#userModal").modal("hide");
            loadUsers();
        }
    });
});

//DELETE USER


function deleteUser(id) {

    if (!confirm("Delete this user?")) return;

    $.ajax({
        url: "/User/Delete?id=" + id,
        type: "GET",
        success: function () {
            loadUsers();
        }
    });
}

//CLEAR FORM

function clearUserForm() {

    $("#UserId").val("");
    $("#FullName").val("");
    $("#Age").val("");
    $("#Gender").val("");
}

//-----------------
//END OF USER
//-----------------


//----------------------
//--------WARDROBE------
//----------------------
$(document).ready(function () {
    // YENİ: URL'de "userId" parametresi var mı kontrol et (Örn: /Wardrobe/Index?userId=3)
    var urlParams = new URLSearchParams(window.location.search);
    var urlUserId = urlParams.get('userId');

    if (urlUserId) {
        // Kıyafetten yönlendirmeyle gelindiyse direkt o kullanıcının dolaplarını getir
        loadWardrobes(urlUserId);
    } else {
        loadWardrobes();
    }

    // Filtre doldurma fonksiyonuna gelen ID'yi paslıyoruz
    loadUsersForWardrobePage(urlUserId);
});

function loadWardrobes(userId) {
    var queryUrl = "/Wardrobe/WardrobeList";
    if (userId) {
        queryUrl += "?userId=" + userId;
    }

    $.ajax({
        url: queryUrl,
        type: "GET",
        success: function (data) {
            var html = "";

            $.each(data, function (i, item) {
                // Her dolap için benzersiz HTML ID'leri oluşturuyoruz ki tıklanan açılsın
                var collapseId = "collapse_" + item.wardrobeId;
                var headingId = "heading_" + item.wardrobeId;

                html += `<div class="accordion-item mb-3 shadow-sm border-0 rounded">`;

                // --- BAŞLIK KISMI (Tıklanan Yer) ---
                html += `
                    <h2 class="accordion-header" id="${headingId}">
                        <button class="accordion-button collapsed fw-bold" type="button" data-bs-toggle="collapse" data-bs-target="#${collapseId}">
                            <div class="d-flex justify-content-between w-100 align-items-center pe-3">
                                <span><i class="bi bi-box-seam me-2"></i> ${item.name}</span>
                                <span class="badge bg-secondary">${item.userName}</span>
                            </div>
                        </button>
                    </h2>`;

                // --- İÇERİK KISMI (Açılan Yer) ---
                // data-bs-parent özelliğini kapattım, böylece aynı anda birden fazla dolabı açık tutabilirsin. 
                // İstersen <div class...> içine data-bs-parent="#wardrobeAccordion" ekleyebilirsin.
                html += `<div id="${collapseId}" class="accordion-collapse collapse" aria-labelledby="${headingId}">`;
                html += `<div class="accordion-body bg-light">`;

                // Sağ üst köşeye Edit / Delete butonlarını taşıdık
                html += `
                    <div class="text-end mb-3">
                        <button class='btn btn-warning btn-sm' onclick='editWardrobe(${item.wardrobeId})'>Edit Wardrobe</button>
                        <button class='btn btn-danger btn-sm' onclick='deleteWardrobe(${item.wardrobeId})'>Delete</button>
                    </div>`;

                // Eğer dolapta kıyafet varsa listele, yoksa uyarı ver
                if (item.clothes && item.clothes.length > 0) {
                    html += `<div class="row g-3">`;

                    $.each(item.clothes, function (j, cloth) {
                        // Eğer resim yoksa kırık resim ikonu çıkmasın diye kontrol
                        var imgSrc = cloth.imagePath ? cloth.imagePath : "https://via.placeholder.com/150?text=No+Image";

                        html += `
                        <div class="col-6 col-md-4 col-lg-3">
                            <div class="card h-100 shadow-sm border-0">
                                <img src="${imgSrc}" class="card-img-top" style="height: 150px; object-fit: cover;" alt="${cloth.name}">
                                <div class="card-body p-2 text-center">
                                    <h6 class="card-title mb-1 text-truncate">${cloth.name}</h6>
                                    <span class="badge bg-dark">${cloth.type}</span>
                                    <small class="d-block mt-1 text-muted">Renk: ${cloth.color}</small>
                                </div>
                            </div>
                        </div>`;
                    });

                    html += `</div>`;
                } else {
                    html += `<div class="alert alert-warning text-center mb-0">Bu dolapta henüz hiç kıyafet yok.</div>`;
                }

                html += `</div></div></div>`; // Kapanış etiketleri
            });

            // Oluşturulan HTML'i ekrandaki div'e basıyoruz (Eskiden #wardrobeTable idi)
            $("#wardrobeAccordion").html(html);
        }
    });
}

//FILL DROPDOWN
function loadUsersForWardrobePage(selectedUserId) {
    $.ajax({
        url: "/Wardrobe/UserList",
        type: "GET",
        success: function (data) {
            var modalOptions = "<option value=''>Select User</option>";
            var filterOptions = "<option value=''>All Users (Show All)</option>";

            $.each(data, function (i, item) {
                var opt = "<option value='" + item.userId + "'>" + item.fullName + "</option>";
                modalOptions += opt;
                filterOptions += opt;
            });

            $("#UserSelect").html(modalOptions);
            $("#filterUserSelect").html(filterOptions);

            // EĞER yönlendirmeyle geldiyse, arayüzdeki filtre seçimini o kullanıcıya eşitle
            if (selectedUserId) {
                $("#filterUserSelect").val(selectedUserId);
            }
        }
    });
}

//Filtre dropdown'ı her değiştiğinde tabloyu yeniden yükler
$("#filterUserSelect").off("change").on("change", function () {
    var selectedUserId = $(this).val();
    loadWardrobes(selectedUserId); // Seçilen id'yi gönderir (boşsa tümünü çeker)
});

//ADD WARDROBE
$("#btnAddWardrobe").click(function () {

    clearWardrobeForm();

    $("#wardrobeModal").modal("show");

    $("#btnSaveWardrobe").show();
    $("#btnUpdateWardrobe").hide();
});

//SAVE WARDROBE
$("#btnSaveWardrobe").click(function () {
    var wardrobe = {
        Name: $("#WardrobeName").val(),
        UserId: $("#UserSelect").val()
    };
    $.ajax({
        url: "/Wardrobe/AddWardrobe",
        type: "POST",
        data: wardrobe,
        success: function () {
            $("#wardrobeModal").modal("hide");
            $("#filterUserSelect").val(""); // Kayıttan sonra filtreyi sıfırla
            loadWardrobes();
            clearWardrobeForm();
        }
    });
});

//EDIT WARDROBE
function editWardrobe(id) {
    $.ajax({
        url: "/Wardrobe/Edit?id=" + id,
        type: "GET",
        success: function (data) {
            $("#WardrobeId").val(data.wardrobeId);
            $("#WardrobeName").val(data.name);
            $("#UserSelect").val(data.userId); // Edit durumunda modalda user seçili gelsin
            $("#wardrobeModal").modal("show");
            $("#btnSaveWardrobe").hide();
            $("#btnUpdateWardrobe").show();
        }
    });
}

//UPDATE WARDROBE
$("#btnUpdateWardrobe").click(function () {
    var wardrobe = {
        WardrobeId: $("#WardrobeId").val(),
        Name: $("#WardrobeName").val(),
        UserId: $("#UserSelect").val()
    };
    $.ajax({
        url: "/Wardrobe/Update",
        type: "POST",
        data: wardrobe,
        success: function () {
            $("#wardrobeModal").modal("hide");
            var currentFilter = $("#filterUserSelect").val();
            loadWardrobes(currentFilter); // Hangi filtredeyse listeyi orada günceller
        }
    });
});

//DELETE WARDROBE
function deleteWardrobe(id) {
    if (!confirm("Delete this wardrobe?")) return;
    $.ajax({
        url: "/Wardrobe/Delete?id=" + id,
        type: "GET",
        success: function () {
            var currentFilter = $("#filterUserSelect").val();
            loadWardrobes(currentFilter);
        }
    });
}

//CLEAR FORM
function clearWardrobeForm() {

    $("#WardrobeId").val("");
    $("#WardrobeName").val("");
    $("#UserSelect").val("");
}

//-----------------
//END OF WARDROBE
//-----------------



//----------------------
//--------CLOTHING------
//----------------------

$(document).ready(function () {
    loadClothings();
    loadUsersForClothing();
    loadWardrobesForClothing();
    loadFiltersForClothingPage();

});

function loadClothings() {
    var userId = $("#filterClothingUserSelect").val() || "";
    var type = $("#filterClothingTypeSelect").val() || "";

    $.ajax({
        url: "/Clothing/ClothingList?userId=" + userId + "&type=" + type,
        type: "GET",
        success: function (data) {
            var rows = "";
            $.each(data, function (i, item) {
                rows += "<tr>";
                rows += "<td>" + item.clothingId + "</td>";
                rows += "<td>" + item.name + "</td>";
                rows += "<td>" + item.type + "</td>";
                rows += "<td>" + item.color + "</td>";
                rows += "<td>" + item.length + "</td>";
                rows += "<td>" + item.userName + "</td>";
                rows += "<td><span class='badge bg-info text-dark'>" + (item.wardrobeNames ? item.wardrobeNames : "No Wardrobe") + "</span></td>";
                rows += "<td>" +
                    "<button class='btn btn-warning btn-sm' onclick='editClothing(" + item.clothingId + ")'>Edit</button> " +
                    "<button class='btn btn-danger btn-sm' onclick='deleteClothing(" + item.clothingId + ")'>Delete</button>" +
                    "</td>";
                rows += "</tr>";
            });
            $("#clothingTable").html(rows);
        }
    });
}

//Kıyafet sayfasındaki filtrelerin içini doldurur
function loadFiltersForClothingPage() {
    $.ajax({
        url: "/Clothing/UserList",
        type: "GET",
        success: function (data) {
            var filterOptions = "<option value=''>All Users</option>";
            var redirectOptions = "<option value=''>Select User to View Wardrobes...</option>";
            var modalOptions = "<option value=''>Select User</option>"; // YENİ

            $.each(data, function (i, item) {
                var opt = "<option value='" + item.userId + "'>" + item.fullName + "</option>";
                filterOptions += opt;
                redirectOptions += opt;
                modalOptions += opt; // YENİ
            });

            $("#filterClothingUserSelect").html(filterOptions);
            $("#goToUserWardrobeSelect").html(redirectOptions);
            $("#ClothingUserSelect").html(modalOptions); // YENİ: Tek istekte modalı da doldurduk!
        }
    });
}

$("#goToUserWardrobeSelect").off("change").on("change", function () {
    var selectedUserId = $(this).val();

    if (selectedUserId) {
        // Seçilen kullanıcının ID'sini Wardrobe sayfasına parametre olarak postalıyoruz
        window.location.href = "/Wardrobe/Index?userId=" + selectedUserId;
    }
});

// EVENTler: İki filtre değiştikçe beraber tetiklenir
$("#filterClothingUserSelect, #filterClothingTypeSelect").off("change").on("change", function () {
    loadClothings();
});


//GET WARDROBES
function loadWardrobesForClothing() {

    $.ajax({
        url: "/Clothing/WardrobeList",
        type: "GET",
        success: function (data) {

            var options = "";

            $.each(data, function (i, item) {

                options +=
                    "<option value='" +
                    item.wardrobeId +
                    "'>" +
                    item.name +
                    "</option>";
            });

            $("#WardrobeMultiSelect").html(options);
        }
    });
}

//USER DROPDOWN FOR CLOTHING
function loadUsersForClothing() {

    $.ajax({
        url: "/Clothing/UserList",
        type: "GET",
        success: function (data) {

            var options = "<option value=''>Select User</option>";

            $.each(data, function (i, item) {

                options += "<option value='" + item.userId + "'>" +
                    item.fullName +
                    "</option>";
            });

            $("#ClothingUserSelect").html(options);
        }
    });
}

//ADD CLOTHING
$("#btnAddClothing").click(function () {

    clearClothingForm();

    $("#clothingModal").modal("show");

    $("#btnSaveClothing").show();
    $("#btnUpdateClothing").hide();
});

//SAVE CLOTHING
$("#btnSaveClothing").off("click").on("click", function () {
    var btn = $(this);
    btn.prop("disabled", true);

    // Dosya transferi için FormData oluşturuyoruz
    var formData = new FormData();
    formData.append("Name", $("#ClothingName").val());
    formData.append("Type", $("#Type").val());
    formData.append("Color", $("#Color").val());
    formData.append("Length", $("#Length").val());
    formData.append("UserId", $("#ClothingUserSelect").val());

    // Bilgisayardan seçilen resmi yakala
    var fileInput = $("#ImageFile")[0].files[0];
    if (fileInput) {
        formData.append("ImageFile", fileInput);
    }

    // Çoklu dolap seçimlerini tek tek ekle
    var wardrobeIds = $("#WardrobeMultiSelect").val() || [];
    $.each(wardrobeIds, function (i, id) {
        formData.append("WardrobeIds", id);
    });

    $.ajax({
        url: "/Clothing/AddClothing",
        type: "POST",
        data: formData,
        contentType: false, // FormData için ZORUNLU
        processData: false, // FormData için ZORUNLU
        success: function () {
            $("#clothingModal").modal("hide");
            loadClothings();
            clearClothingForm();
        },
        complete: function () {
            btn.prop("disabled", false);
        }
    });
});

//EDIT CLOTHING
function editClothing(id) {

    $.ajax({
        url: "/Clothing/Edit?id=" + id,
        type: "GET",
        success: function (data) {

            $("#ClothingId").val(data.clothingId);
            $("#ClothingName").val(data.name);
            $("#Type").val(data.type);
            $("#Color").val(data.color);
            $("#Length").val(data.length);
            $("#ImagePath").val(data.imagePath);


            $("#ClothingUserSelect").val(data.userId);

            $("#WardrobeMultiSelect").val(
                data.wardrobeIds
            );

            $("#clothingModal").modal("show");

            $("#btnSaveClothing").hide();
            $("#btnUpdateClothing").show();
        }
    });
}

//UPDATE CLOTHING
$("#btnUpdateClothing").off("click").on("click", function () {
    var btn = $(this);
    btn.prop("disabled", true);

    var formData = new FormData();
    formData.append("ClothingId", $("#ClothingId").val());
    formData.append("Name", $("#ClothingName").val());
    formData.append("Type", $("#Type").val());
    formData.append("Color", $("#Color").val());
    formData.append("Length", $("#Length").val());
    formData.append("UserId", $("#ClothingUserSelect").val());
    formData.append("ImagePath", $("#ImagePath").val()); // Değişmediyse eski resim yolu kalır

    // Eğer kullanıcı güncelleme yaparken YENİ bir resim seçtiyse onu ekle
    var fileInput = $("#ImageFile")[0].files[0];
    if (fileInput) {
        formData.append("ImageFile", fileInput);
    }

    var wardrobeIds = $("#WardrobeMultiSelect").val() || [];
    $.each(wardrobeIds, function (i, id) {
        formData.append("WardrobeIds", id);
    });

    $.ajax({
        url: "/Clothing/Update",
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        success: function () {
            $("#clothingModal").modal("hide");
            loadClothings();
        },
        complete: function () {
            btn.prop("disabled", false);
        }
    });
});

//DELETE CLOTHING
function deleteClothing(id) {

    if (!confirm("Delete this clothing?")) return;

    $.ajax({
        url: "/Clothing/Delete?id=" + id,
        type: "GET",
        success: function () {
            loadClothings();
        }
    });
}

//CLEAR FORM
function clearClothingForm() {
    $("#ClothingId").val("");
    $("#ClothingName").val("");
    $("#Type").val("");
    $("#Color").val("");
    $("#Length").val("");
    $("#ImagePath").val("");
    $("#ImageFile").val(""); // Dosya seçim elementini sıfırlar
    $("#ClothingUserSelect").val("");
    $("#WardrobeMultiSelect").val([]);
}

//-----------------
//END OF CLOTHING
//-----------------




//----------------------
//--------MANNEQUIN-----
//----------------------

$(document).ready(function () {
    // Sayfa açıldığında doğrudan dolapları değil, kullanıcıları yüklüyoruz.
    if ($("#userSelect").length > 0) {
        loadUsersForMannequin();
    }
});

// Manken sayfasındaki kullanıcı listesini doldurur
function loadUsersForMannequin() {
    $.ajax({
        url: "/Mannequin/UserList",
        type: "GET",
        success: function (data) {
            var options = "<option value=''>Select User</option>";
            $.each(data, function (i, item) {
                options += "<option value='" + item.userId + "'>" + item.fullName + "</option>";
            });
            $("#userSelect").html(options);

            // Dolap seçimini sıfırla ve kilitle
            $("#wardrobeSelect").html("<option value=''>Select Wardrobe (Choose User First)</option>").prop("disabled", true);
        }
    });
}

// KULLANICI DEĞİŞİNCE TETİKLENEN EVENT (Cascading)
$("#userSelect").off("change").on("change", function () {
    var userId = $(this).val();

    // Eğer kullanıcı "Select User" seçeneğine geri dönerse her şeyi sıfırla ve kilitle
    if (userId == "") {
        $("#wardrobeSelect").html("<option value=''>Select Wardrobe (Choose User First)</option>").prop("disabled", true);
        clearMannequinClothes();
        return;
    }

    // Seçilen kullanıcıya ait dolapları getir
    $.ajax({
        url: "/Mannequin/WardrobeList",
        type: "GET",
        data: { userId: userId },
        success: function (data) {
            var options = "<option value=''>Select Wardrobe</option>";
            $.each(data, function (i, item) {
                options += "<option value='" + item.wardrobeId + "'>" + item.name + "</option>";
            });

            // Dolap dropdown'ını doldur ve kilidini aç
            $("#wardrobeSelect").html(options).prop("disabled", false);

            // Kullanıcı değiştiğinde mankendeki eski kıyafetler temizlensin
            clearMannequinClothes();
        }
    });
});

// DOLAP DEĞİŞİNCE TETİKLENEN EVENT
$("#wardrobeSelect").off("change").on("change", function () {
    var id = $(this).val();

    if (id == "") {
        clearMannequinClothes();
        return;
    }

    $.ajax({
        url: "/Mannequin/GetClothes",
        type: "GET",
        data: { wardrobeId: id },
        success: function (data) {
            fillClothingOptions(data);
        }
    });
});

// SEÇENEKLERİ VE RESİMLERİ TEMİZLEME YARDIMCI METODU
function clearMannequinClothes() {
    var emptyOption = "<option>Select</option>";
    $("#headSelect").html(emptyOption);
    $("#bodySelect").html(emptyOption);
    $("#legSelect").html(emptyOption);
    $("#footSelect").html(emptyOption);

    $("#headBox").html("");
    $("#bodyBox").html("");
    $("#legBox").html("");
    $("#footBox").html("");
}

// CLOTHING DROPDOWN'LARINI DOLDURUR (Aynen kalıyor)
function fillClothingOptions(data) {
    var headOptions = "<option>Select</option>";
    var bodyOptions = "<option>Select</option>";
    var legOptions = "<option>Select</option>";
    var footOptions = "<option>Select</option>";

    $.each(data, function (i, item) {
        var option = "<option value='" + item.clothingId + "' data-img='" + item.imagePath + "'>" + item.name + "</option>";

        if (item.type == "Head") headOptions += option;
        else if (item.type == "Body") bodyOptions += option;
        else if (item.type == "Leg") legOptions += option;
        else if (item.type == "Foot") footOptions += option;
    });

    $("#headSelect").html(headOptions);
    $("#bodySelect").html(bodyOptions);
    $("#legSelect").html(legOptions);
    $("#footSelect").html(footOptions);
}

// GİYSİ KOMBİNLERİNİ GÖSTERİR (Aynen kalıyor)
$("#headSelect").change(function () { setClothing("#headSelect", "#headBox"); });
$("#bodySelect").change(function () { setClothing("#bodySelect", "#bodyBox"); });
$("#legSelect").change(function () { setClothing("#legSelect", "#legBox"); });
$("#footSelect").change(function () { setClothing("#footSelect", "#footBox"); });

function setClothing(selectId, boxId) {
    var selected = $(selectId + " option:selected");
    var img = selected.data("img");
    var text = selected.text();

    if (img != null && img != "") {
        $(boxId).html("<img src='" + img + "' width='100'/>");
    } else {
        $(boxId).html("<p>" + text + "</p>");
    }
}

//DOWNLOAD PDF
// PDF İNDİRME BUTONU
$("#btnExportPdf").off("click").on("click", function () {
    // 1. Seçili ID'leri topla
    var ids = [];
    if ($("#headSelect").val() && $("#headSelect").val() !== "Select") ids.push($("#headSelect").val());
    if ($("#bodySelect").val() && $("#bodySelect").val() !== "Select") ids.push($("#bodySelect").val());
    if ($("#legSelect").val() && $("#legSelect").val() !== "Select") ids.push($("#legSelect").val());
    if ($("#footSelect").val() && $("#footSelect").val() !== "Select") ids.push($("#footSelect").val());

    if (ids.length === 0) {
        alert("Lütfen en az bir kıyafet seçin!");
        return;
    }

    // 2. Sunucuya POST isteği at
    $.ajax({
        url: "/Mannequin/ExportMannequinPdf",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(ids),
        xhrFields: { responseType: 'blob' }, // Önemli: PDF verisini blob olarak alıyoruz
        success: function (blob) {
            var url = window.URL.createObjectURL(blob);
            var a = document.createElement('a');
            a.href = url;
            a.download = "Kombin_Raporu_" + new Date().toISOString().slice(0, 10) + ".pdf";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        },
        error: function () {
            alert("PDF oluşturulurken bir hata oluştu.");
        }
    });
});
//-----------------
//END OF MANNEQUIN
//-----------------

