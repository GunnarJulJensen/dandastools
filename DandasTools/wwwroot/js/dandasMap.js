// Initializes an OpenLayers map with an OpenStreetMap base layer, zoomed to Denmark.
// Optionally overlays the official Danish SDFI/Datafordeler WMS basemap ("Skaermkort"),
// which requires a free account at https://datafordeler.dk (username + token/password).
window.dandasMap = {
    map: null,
    initMap: function (elementId, sdfiUserToken) {
        // Dispose of any previous map instance bound to this element
        if (window.dandasMap.map) {
            window.dandasMap.map.setTarget(null);
            window.dandasMap.map = null;
        }

        var layers = [
            new ol.layer.Tile({
                source: new ol.source.OSM(),
                visible: !sdfiUserToken // fall back to OSM if no SDFI credentials supplied
            })
        ];

        if (sdfiUserToken) {
            // SDFI ("Skaermkort daempet") WMS service via Datafordeler.
            // Requires a valid Datafordeler login token appended as ?username=...&password=...
            // See: https://datafordeler.dk/dataoversigt/danmarks-arealinformation/skaermkort/
            layers.push(new ol.layer.Tile({
                source: new ol.source.TileWMS({
                    url: 'https://api.dataforsyningen.dk/topo_skaermkort',
                    params: {
                        'LAYERS': 'dtk_skaermkort_daempet',
                        'VERSION': '1.1.1',
                        'FORMAT': 'image/png',
                        'token': sdfiUserToken
                    },
                    serverType: 'geoserver',
                    crossOrigin: 'anonymous'
                })
            }));
        }

        window.dandasMap.map = new ol.Map({
            target: elementId,
            layers: layers,
            view: new ol.View({
                // Center roughly on Denmark
                center: ol.proj.fromLonLat([10.5, 56.0]),
                zoom: 7
            })
        });
    }
};
