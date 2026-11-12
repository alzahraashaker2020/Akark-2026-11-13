// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function AddToCart(ProductID){
    $.ajax({
        type: "GET",
        url: "/Home/AddToCart",
        data: { ProductID: ProductID },
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                alert("تم اضافة المنتج الى السلة");
                let qty = document.getElementById("CartQuntityTxt");
                qty.textContent= data.productCnt;
              
            } else {
                alert(data.message);
            }

        }
    });
}

function ChangeQty(ProductDataID) {

    //var qty = GetDropValue("QtySelID" + ProductDataID);
    var qty = $("#QtySelID" + ProductDataID).val();
    $.ajax({
        type: "GET",
        url: "/Home/ChangeQty",
        data: { ProductDataID: ProductDataID, _QTy: qty },
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                alert("تم تغير الكمية");
                let ProductPrice = document.getElementById("Price" + ProductDataID).textContent;
                let Productcharge = document.getElementById("Charge" + ProductDataID).textContent;

                let Productotal = qty * (ProductPrice);
                document.getElementById("Total" + ProductDataID).textContent = (+Productotal+ +Productcharge);

                let arr = document.getElementsByName("Total");
                var tot = 0;
                for (var i = 0; i < arr.length; i++) {
                    if (parseFloat(arr[i].textContent))
                        tot += parseFloat(arr[i].textContent);
                }
                document.getElementById("CartTotal").textContent=tot;
          
            } else {
                alert("نأسف !! لعدم توفر الكمية");
                $("#QtySelID" + ProductDataID).val(1);
                location.reload();
            }

        }
    });
}


function CheckCart() {
    $.ajax({
        type: "GET",
        url: "/Home/CheckCart",
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                let qty = document.getElementById("CartQuntityTxt");
                qty.textContent = data.productCnt;

            } else {
               

            }

        }
    });
}
function SendReqest() {
    $.ajax({
        type: "GET",
        url: "/Home/CheckOut",
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                alert("تم ارسال الطلب بنجاح");
                window.location.replace("/Home/Index");

            } else {
                console.log(data);
                alert("حدث خطأ لم يتم ارسال الطلب");

            }

        }
    });
}
function deleteProductFromCart(ProductDataID) {
    $.ajax({
        type: "GET",
        url: "/Home/RemoveFromCart",
        data: { ProductDataID: ProductDataID },

        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                removeElement("Row" + ProductDataID);
                location.reload();
                let ProductPrice = document.getElementById("Price" + ProductDataID).textContent;

                let Productotal = qty * ProductPrice;
                document.getElementById("Total" + ProductDataID).textContent = Productotal;

                let arr = document.getElementsByName("Total");
                var tot = 0;
                for (var i = 0; i < arr.length; i++) {
                    if (parseFloat(arr[i].textContent))
                        tot += parseFloat(arr[i].textContent);
                }
                
                document.getElementById("CartTotal").textContent = tot;
            } else {


            }

        }
    });
}
function removeElement(elementId) {
    // Removes an element from the document
    var element = document.getElementById(elementId);
    element.parentNode.removeChild(element);
}

function GetDropValue(ID) {
    var _RoleNameDropObj = document.getElementById(ID);
    var _Role = _RoleNameDropObj.options[_RoleNameDropObj.selectedIndex].value;
    return _Role;
}

function GetDroptext(ID) {
    var _RoleNameDropObj = document.getElementById(ID);
    var _Role = _RoleNameDropObj.options[_RoleNameDropObj.selectedIndex].text;
    return _Role;
}


$(document).on("click", ".requestDetail", function () {
    var myBookId = $(this).data('id');
    $(".modal-body #productID").val(myBookId);
    // As pointed out in comments, 
    // it is unnecessary to have to manually call the modal.
    // $('#addBookDialog').modal('show');
});


function IReceiveRequest(RowID,detailID,ClientId, ProdOrServId) {

    if (ClientId) {
        document.getElementById("RatClientID").value = ClientId;
        document.getElementById("RatproductID").value = ProdOrServId;
    }


    $.ajax({
        type: "GET",
        url: "/Reqests/ClientReceivedRequest",
        data: { detailID: detailID },
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                var RequestDetailRow = document.getElementById(RowID);
                RequestDetailRow.remove();
            } else {
                alert(data.message);
            }

        }
    });
}

$('#RatingOptionDiv input').on('change', function () {
    $('#DoneRatingBtn').prop('disabled', false);
});

function RateProduct() {
    let RatproductID = document.getElementById("RatproductID").value;
    let RatClientID = document.getElementById("RatClientID").value;
    var Rating;
    if (RatproductID && RatClientID) {
        var radios = document.getElementsByName('ratingRadio');

        for (var i = 0, length = radios.length; i < length; i++) {
            if (radios[i].checked) {
                // do whatever you want with the checked radio
                Rating = radios[i].value;

                // only one radio can be logically checked, don't check the rest
                break;
            }
        }
        $.ajax({
            type: "GET",
            url: "/Reqests/RateProduct",
            data: { ProductID: RatproductID, ClientID: RatClientID, Rating: Rating },
            content: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                if (data.ok) {
                    //alert(data.message);
                    
                } else {
                    //alert(data.message);
                }

            }
        });

    }


}

function GetproductRating(ProdOrServId,ClientId) {


    $.ajax({
        type: "GET",
        url: "/Reqests/GetproductRating",
        data: { ProdOrServId: ProdOrServId, ClientId: ClientId },
        content: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.ok) {
                document.getElementById("badID").innerHTML = data.rating.bad;
                document.getElementById("passID").innerHTML = data.rating.pass;
                document.getElementById("goodID").innerHTML = data.rating.good;
                document.getElementById("vgoodID").innerHTML = data.rating.vGood;
                document.getElementById("ExcellentID").innerHTML = data.rating.excellent;
                $('.bar-5').css('width',(data.rating.excellent / data.sum) * 100 +'%');
                $('.bar-4').css('width', (data.rating.vGood / data.sum) * 100 +'%');
                $('.bar-3').css('width', (data.rating.good / data.sum) * 100 +'%');
                $('.bar-2').css('width', (data.rating.pass / data.sum) * 100 +'%');
                $('.bar-1').css('width', (data.rating.bad / data.sum) * 100 +'%');
            } else {
                document.getElementById("badID").innerHTML = 0;
                document.getElementById("passID").innerHTML = 0;
                document.getElementById("goodID").innerHTML = 0;
                document.getElementById("vgoodID").innerHTML =0;
                document.getElementById("ExcellentID").innerHTML =0;

                $('.bar-5').css('width', 0);
                $('.bar-4').css('width', 0);
                $('.bar-3').css('width',  0);
                $('.bar-2').css('width',  0);
                $('.bar-1').css('width', 0);
            }

        }
    });


}
$(document).ready(function () {
    try {
        $('.alert-warning').attr('style','text-align:center');
        $('.alert-warning').attr('style','font-weight:bold');
        $('.alert-warning').attr('style','color:green');
        $('.alert-warning').attr('style','font-size:large');

        $('.alert-warning strong').attr('style','color:green');

        $('.alert-warning button').attr('style','color:black');
        $('.alert-warning button').attr('style','font-size:x-large');



        //$('.alert-warning').css('text-align','center');
        //$('.alert-warning').css( 'font-weight','bold');
        //$('.alert-warning').css( 'color','green');
        //$('.alert-warning').css( 'font-size','large');

        //$('.alert-warning strong').css('color','green');

        //$('.alert-warning button').css('color','black');
        //$('.alert-warning button').css('font-size','x-large');
    } catch (ex) {

    }

        try {

        $("#Qty").change(function () {
            let qnt = $(this).val();
            if (qnt > 0) {
                $("#stateDrop").val("true");
            } else {
                $("#stateDrop").val("false");

            }
            $('#addProductBtn').prop('disabled', false);

        });

    } catch (Ex) { }




    try {
        $("#stateDrop").change(function () {
            if ($('#Qty')) {
                let qty = $("#Qty").val();
                let selectedVal = $("#stateDrop option:selected").val();

                if (selectedVal == "true" && (qty <= 0)) {
                    alert("من فضلك ادخل كمية مناسبة");
                    //$('#addProductBtn').prop('disabled', true);

                }
                else if (selectedVal == "false" && (qty > 0)) {
                    $("#Qty").val("0");
                    //$('#addProductBtn').prop('disabled', false);
                } else {
                    //$('#addProductBtn').prop('disabled', false);

                }


            }

        });

    } catch (Ex) { }








});
function DeleteUser(id) {
    if (confirm('هل انت متأكد من حذف هذا المشرف؟')) {
        $.ajax({
            type: "GET",
            url: "/Supervisors/Delete",
            data: { id: id },
            content: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                if (data.ok) {
                    alert(data.message);
                }

            }
        });
    
    } else { 
    }
}




 