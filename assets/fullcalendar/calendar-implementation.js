let calendar = $('#calendar');
        let officeId = null, serviceId = null, appointmentId = null;
        calendar.fullCalendar({
            themeSystem: 'bootstrap4',
            header: {
                left: '',
                center: 'title',
                right: 'today prev,next'
            },
            selectable: true,
            editable: false,
            now: new Date(),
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
                            url: "manage_appointment.aspx/GetHolidays",
                            async: true,
                            dataType: "json",
                            contentType: "application/json; charset=utf-8",
                            data: "{ officeId: '" + officeId + "'}",
                            success: function (response) {
                                $.each(JSON.parse(response.d),
                                    function (i, data) {
                                        events.push({
                                            id: data.HolidayId,
                                            title: data.HolidayName,
                                            start: new Date(data.HolidayDate),
                                            allDay: true,
                                            holiday: true,
                                            color: 'red'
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
                            url: "manage_appointment.aspx/GetAppointments",
                            async: true,
                            dataType: "json",
                            contentType: "application/json; charset=utf-8",
                            data: "{ officeId: '" + officeId + "', serviceId: '" + serviceId + "'}",
                            success: function (response) {
                                $.each(JSON.parse(response.d),
                                    function (i, data) {
                                        events.push({
                                            id: data.AppointmentId,
                                            title: data.Slots + ' Slots',
                                            start: new Date(data.AppointmentDate)
                                        });
                                    });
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
            eventRender: function (eventObj, $el) {
                if (eventObj.url) {
                    $el.removeAttr('href');
                }
                $el.css('margin-top', '0.2em');
                $el.css('margin-bottom', '0.2em');
                $el.css('box-shadow', '3px 3px #636363');
                $el.css('text-align', 'center');
                $el.css('cursor', 'pointer');
                $el.css('height', '3em');
                $el.find('.fc-time').append('<br/>');
            },
            eventClick: function (calEvent, jsEvent, view) {
                appointmentId = calEvent.id;
                pcUpdateAppointment.Show();
            }
        });






