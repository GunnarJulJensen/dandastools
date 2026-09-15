// Initializes an OpenLayers map with an OpenStreetMap base layer, zoomed to Denmark.
window.dandasMap = {
    map: null,
    initMap: function (elementId) {
        // Dispose of any previous map instance bound to this element
        if (window.dandasMap.map) {
            window.dandasMap.map.setTarget(null);
            window.dandasMap.map = null;
        }

        window.dandasMap.map = new ol.Map({
            target: elementId,
            layers: [
                new ol.layer.Tile({
                    source: new ol.source.OSM()
                })
            ],
            view: new ol.View({
                // Center roughly on Denmark
                center: ol.proj.fromLonLat([10.5, 56.0]),
                zoom: 7
            })
        });
    }
};
