if ($('#hero-map').length) {
    $(function () {

        //var mymap = L.map('mapid')//.setView([39, 31], 8);
        var latperson = 0;
        var longperson = 0;
        //var marker;

        onload = function getLocation() {
            (navigator.geolocation)
            navigator.geolocation.getCurrentPosition(showPosition);
        }

        function showPosition(position) {
            latperson = position.coords.latitude;
            longperson = position.coords.longitude;
            console.log("current user Latitude is:" + latperson)
            console.log("current user Longitude is:" + longperson)

            //15/02

            $.get("/Login/GetOrderBylatandlong/", { lat: latperson, log: longperson }, function (data) {
                var LocsA = [];
                var zom;
                console.log(data)
                if (data.length > 0) {
                    zom = 8;
                    for (var i = 0; i < data.length; i++) {
                        LocsA.push(
                            {
                                lat: data[i].lat,
                                lon: data[i].longu,
                                imageUrl: `/images/${data[i].urlImag}`,
                                title: data[i].title,
                                type: data[i].type_name,
                                value1: data[i].value,
                                address: data[i].gover_name + " " + data[i].city_name + " " + data[i].area_name,

                                html: ['<div class="property-item map-property-item"><div class="property-inner"><div class="image"><a  href="Home/SingleDetails/'+data[i].id+'" ><img   class="img-thumbnail" style="height:300px"   src="/images/' + data[i].urlImag + '" alt=""></a>',

                                    '<div class="content"><div class="left" dir="rtl" style="text-align:right"><h3 class="title text-info"><i class="fa fa-building text-dark pl-1 mr-2"></i>' + data[i].title + '</h3><span class="location"><i class="fa fa-map-marker fa-lg pl-1 mr-2 text-danger"></i>'  + data[i].city_name + "-" + data[i].area_name + '</span></div>',
                                '<div class="right"><div class="type-wrap"><span class="price text-warning">' + data[i].value + '</span><span class="type">'+ data[i].type_name + '</span></div></div></div></div></div>',
                                ].join(''),
                                icon: '/assets/images/icons/map-marker-2.png',
                                animation: google.maps.Animation.BOUNCE

                            }
                        )
                    }
                }

                else {
                    zom = 8;
                    LocsA.push(
                        {
                            lat: latperson,
                            lon: longperson,
                            //imageUrl: `/images/${data[i].urlImag}`,
                            //title: data[i].title,
                            //type: data[i].type_name,
                            //value1: data[i].value,
                            //address: data[i].gover_name + " " + data[i].city_name + " " + data[i].area_name,

                            //html: ['<div class="property-item map-property-item"><div class="property-inner"><div class="image"><a href="single-properties.html"><img   class="img-thumbnail" style="height:300px"   src="/images/' + data[i].urlImag + '" alt=""></a>',

                            //'<div class="content"><div class="left"><h3 class="title">' + data[i].title + '</h3><span class="location"><img src="/assets/images/icons/marker.png" alt="">' + data[i].gover_name + " " + data[i].city_name + " " + data[i].area_name + '</span></div>',
                            //'<div class="right"><div class="type-wrap"><span class="price">' + data[i].value + '</span><span class="type">' + data[i].type_name + '</span></div></div></div></div></div>',
                            //].join(''),
                            icon: '/assets/images/icons/map-marker-2.png',
                            animation: google.maps.Animation.BOUNCE

                        }
                    )


                }


                new Maplace({
                    map_div: '#hero-map',
                    controls_div: '.map-property-controls',
                    controls_on_map: false,
                    controls_type: 'list',
                    controls_cssclass: 'map-property-slider',
                    view_all: false,
                    locations: LocsA,
                    map_options: {
                        zoom: zom,
                        scrollwheel: false,
                        stopover: true
                    }
                }).Load();
            });

        }
    });

}