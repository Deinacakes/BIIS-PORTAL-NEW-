calendar.fullCalendar({
    themeSystem: 'bootstrap4',
    header: {
        left: '',
        center: 'title',
        right: 'today prev,next'
    },
    googleCalendarApiKey: 'AIzaSyDxPSGdr7JoXSV3KOHTKFubl0xzirK-ysY',
    eventSources: [
        {
            googleCalendarId: 'en.philippines#holiday@group.v.calendar.google.com',
            color: 'red'
        },
        {
            events: function (start, end, timezone, callback) {
                var events = [];
                $.ajax({
                    type: "POST",
                    url: "/Dashboard/GetHolidaysAsync",
                    data: JSON.stringify({ OfficeId: document.getElementById('OfficeId').value }),
                    dataType: "json",
                    contentType: "application/json; charset=utf-8",
                    success: function (result, status, jqXHR) {
                        $.each(result,
                            function (i, data) {
                                events.push({
                                    title: data.HOLIDAY_NAME,
                                    start: new Date(data.HOLIDAY_DATE_STR),
                                    color: "red",
                                    allDay: true,
                                    clickable: false
                                });
                            });
                        callback(events);
                    },
                    error: function (jqXHR, status, err) {
                        callback(events);
                    }
                });
            }
        },
        {
            events: function (start, end, timezone, callback) {
                var events = [];
                $.ajax({
                    type: "POST",
                    url: "/Dashboard/GetAppointmentsAsync",
                    data: JSON.stringify({ OfficeId: document.getElementById('OfficeId').value, ServiceId: document.getElementById('ServiceId').value }),
                    dataType: "json",
                    contentType: "application/json; charset=utf-8",
                    beforeSend: function () {
                        LoadingPanel.Show();
                    },
                    complete: function () {
                        LoadingPanel.Hide();
                    },
                    success: function (result, status, jqXHR) {
                        var totalSlots = 0;
                        $.each(result,
                            function (i, data) {
                                if (data.SLOTS) {
                                    events.push({
                                        Id: data.APPOINTMENT_ID,
                                        title: `${data.SLOTS} ${(data.SLOTS > 1) ? "Slots" : "Slot"}`,
                                        start: new Date(data.APPOINTMENT_DATE_STR),
                                        clickable: true
                                    });
                                    totalSlots += data.SLOTS;
                                } else {
                                    events.push({
                                        Id: data.APPOINTMENT_ID,
                                        title: "No slots available!",
                                        start: new Date(data.APPOINTMENT_DATE_STR),
                                        color: "red",
                                        clickable: false
                                    });
                                }
                            });
                        if ((totalSlots === 0) && (isNoticePopup === true) && (AccountTypeId === AccountTypes.Individual)) {
                            pcNoticeNewAppointment.Show();
                        }
                        isNoticePopup = false;
                        callback(events);
                    },
                    error: function (jqXHR, status, err) {
                        callback(events);
                    }
                });
            }
        }
    ],
    timeFormat: 'h(:mm) A',
    selectable: false,
    editable: false,
    eventRender: function (eventObj, $el) {
        if (eventObj.url) {
            $el.removeAttr('href');
        }
        $el.css('box-shadow', '3px 3px #636363');
        $el.css('text-align', 'center');
        $el.css('cursor', 'pointer');
        $el.css('height', '3em');
        $el.find('.fc-time').append('<br/>');
    },
    eventClick: function (calEvent, jsEvent, view) {
        if (calEvent.url || !calEvent.clickable)
            return;

        var appointmentDate = new Date(calEvent.start);
        $('#renderedScheduleDate').remove();
        $('#renderedScheduleTime').remove();
        $('#scheduleDate').remove();
        $('#scheduleTime').remove();
        $('#appointmentDateTime').append("<p id='scheduleDate'>Appointment Date: </p><p id='scheduleTime'>Time: </p>");
        $('#scheduleDate').append(` <strong id="renderedScheduleDate">${moment(appointmentDate).format("dddd, MMMM D YYYY")}</strong>`);
        $('#scheduleTime').append(` <strong id="renderedScheduleTime">${moment(appointmentDate).format("h:mm A")}</strong>`);

        document.getElementById('AppointmentId').value = calEvent.Id;
        btnFinishBooking.SetEnabled(true);

        toastr.info(`You have selected ${moment(appointmentDate).format("dddd, MMMM D YYYY")} ${moment(appointmentDate).format('h:mm A')}`);
    }
});