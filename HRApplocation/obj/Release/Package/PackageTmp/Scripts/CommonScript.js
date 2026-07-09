
    $(function () {
        //Initialize Select2 Elements
        $(".select2").select2();

        //Datemask dd/mm/yyyy
        $("#datemask").inputmask("dd/mm/yyyy", { "placeholder": "dd/mm/yyyy" });
        //Datemask2 mm/dd/yyyy
        $("#datemask2").inputmask("mm/dd/yyyy", { "placeholder": "mm/dd/yyyy" });
        $("#BinNumber").inputmask("A-A9-A*", { "placeholder": "L-LN-L-" });
        $("#BinNumberFrom").inputmask("999", { "placeholder": "NNN" });
        $("#BinNumberTo").inputmask("999", { "placeholder": "NNN" });
        $(".Contacts").inputmask("9999999999", { "placeholder": "___-___-___-____" });
        $(".Pincode").inputmask("999999", { "placeholder": "------" });
        //Money Euro
        $("[data-mask]").inputmask();
        $(function () {
            $('.datepicker').datepicker({
                changeMonth: false,
                changeYear: true,
                showButtonPanel: true,
                yearRange: '1950:2020', // Optional Year Range
                dateFormat: 'yy',
              
                onClose: function (dateText, inst) {
                    var year = $("#ui-datepicker-div .ui-datepicker-year :selected").val();
                    $(this).datepicker('setDate', new Date(year, 0, 1));
                }
            });
        });
        //Date range picker
    //    $('#reservation').daterangepicker();
    // //   Date range picker with time picker
    //    $('#reservationtime').daterangepicker({ timePicker: true, timePickerIncrement: 30, format: 'MM/DD/YYYY h:mm A' });
    ////    Date range as a button
    //    $('#daterange-btn').daterangepicker(
    //        {
    //            ranges: {
    //                'Today': [moment(), moment()],
    //                'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
    //                'Last 7 Days': [moment().subtract(6, 'days'), moment()],
    //                'Last 30 Days': [moment().subtract(29, 'days'), moment()],
    //                'This Month': [moment().startOf('month'), moment().endOf('month')],
    //                'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
    //            },
    //            startDate: moment().subtract(29, 'days'),
    //            endDate: moment()
    //        },
    //        function (start, end) {
    //            $('#daterange-btn span').html(start.format('MMMM D, YYYY') + ' - ' + end.format('MMMM D, YYYY'));
    //        }
    //    );

      

       // iCheck for checkbox and radio inputs
     //   $('input[type="checkbox"].minimal, input[type="radio"].minimal').iCheck({
     //       checkboxClass: 'icheckbox_minimal-blue',
     //       radioClass: 'iradio_minimal-blue'
     //   });
     // ///  Red color scheme for iCheck
     //   $('input[type="checkbox"].minimal-red, input[type="radio"].minimal-red').iCheck({
     //       checkboxClass: 'icheckbox_minimal-red',
     //       radioClass: 'iradio_minimal-red'
     //   });
     // //  Flat red color scheme for iCheck
     //   $('input[type="checkbox"].flat-red, input[type="radio"].flat-red').iCheck({
     //       checkboxClass: 'icheckbox_flat-green',
     //       radioClass: 'iradio_flat-green'
     //   });

     /////   Colorpicker
     //   $(".my-colorpicker1").colorpicker();
     // //  color picker with addon
     //   $(".my-colorpicker2").colorpicker();

     //   Timepicker
        //$(".timepicker").timepicker({
        //    showInputs: false
        //});
       //Data Table
        $("#example1").DataTable();
        $('#example2').DataTable({
            "paging": true,
            "lengthChange": false,
            "searching": false,
            "ordering": true,
            "info": true,
            "autoWidth": false
        });

        // Date picker
        $('#datepicker').datepicker({
            autoclose: true
        });
        $('#datepicker1').datepicker({
            autoclose: true
        });
    });


   
     function ddlEducationChanged() {     
         var EducationId = $('#Educations_0__EducationId').val();
         if (EducationId != '') {
             $.ajax({
                 type: "POST",
                 contentType: "application/json; charset=utf-8",
                 url: "/Employee/GetCourseByEducation",
                 data: "{'EducationId':'" + EducationId + "'}",
                 success: function (data) {
                     var $dropdown = $("#Courses_0__CourseId");
                     $dropdown.empty();
                     $dropdown.eq(0).append($("<option></option>").val("").text("Select Course"));
                     $.each(JSON.parse(data), function () {
                         $dropdown.append($("<option />").val(this.Id).text(this.Name));
                     });
                 },
                 error: function () {
                     alert('Get Locations Error');
                 }

             })
         }

     }
    function ddlStateChanged(Name) {
        debugger;
       
        var StateId = $('#' + Name + 'State').val();
        if (StateId != '') {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Employee/GetDistrictByState",
                data: "{'StateId':'" + StateId + "'}",
                success: function (data) {
                    var $dropdown = $("#" + Name + 'District');
                    $dropdown.empty();
                    $dropdown.eq(0).append($("<option></option>").val("").text("Select District"));
                    $.each(JSON.parse(data), function () {
                        $dropdown.append($("<option />").val(this.ID).text(this.DIST));
                    });
                },
                error: function () {
                    alert('Get Locations Error');
                }

            })
        }

    }
    function ddlDistrictChanged(Name) {
        debugger;
        var DistrictId = $('#' + Name+ 'District').val();
        if (DistrictId != '') {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Employee/GetMandalByDistrict",
                data: "{'DistrictId':'" + DistrictId + "'}",
                success: function (data) {
                    var $dropdown = $('#' + Name+ 'Mandal');
                    $dropdown.empty();
                    $dropdown.eq(0).append($("<option></option>").val("").text("Select MANDAL"));
                    $.each(JSON.parse(data), function () {
                        $dropdown.append($("<option />").val(this.ID).text(this.MANDAL));
                    });
                },
                error: function () {
                    alert('Get Locations Error');
                }

            })
        }

    }
    function ddlMandalChanged(Name) {
        var MandalId = $('#' + Name + 'Mandal').val();
        if (MandalId != '') {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Employee/GetVillageByMandal",
                data: "{'MandalId':'" + MandalId + "'}",
                success: function (data) {
                    var $dropdown = $('#' + Name + 'CityVillage');
                    $dropdown.empty();
                    $dropdown.eq(0).append($("<option></option>").val("").text("Select Villages"));
                    $.each(JSON.parse(data), function () {
                        $dropdown.append($("<option />").val(this.ID).text(this.VILLAGE));
                    });
                },
                error: function () {
                    alert('Get Locations Error');
                }

            })
        }

    }
    function ddlRouteChanged(Name) {
        var RouteId = $('#' + Name.id).val();
        debugger;
        if (RouteId != '') {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/Employee/GetBoadingByRoute",
                data: "{'RouteId':'" + RouteId + "'}",
                success: function (data) {
                    var $dropdown = $('#BoardingPoint');
                    $dropdown.empty();
                    $dropdown.eq(0).append($("<option></option>").val("").text("Select Boarding Point"));
                    $.each(JSON.parse(data), function () {
                        $dropdown.append($("<option />").val(this.ID).text(this.BOARDINGPOINT));
                    });
                },
                error: function () {
                    alert('Get Locations Error');
                }

            })
        }

    }

