window.foodieMap = window.foodieMap || (() => {
    const mapInstances = new Map();

    const sleep = (ms) => new Promise(resolve => setTimeout(resolve, ms));

    const getOrCreateMap = (mapElementId) => {
        const existingMap = mapInstances.get(mapElementId);
        if (existingMap) {
            existingMap.remove();
        }

        const map = L.map(mapElementId).setView([47.6062, -122.3321], 11);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        mapInstances.set(mapElementId, map);
        return map;
    };

    const geocodeAddress = async (fullAddress) => {
        const query = encodeURIComponent(fullAddress);
        const response = await fetch(`https://nominatim.openstreetmap.org/search?format=json&limit=1&q=${query}`);

        if (!response.ok) {
            return null;
        }

        const data = await response.json();
        if (!data || data.length === 0) {
            return null;
        }

        return {
            lat: parseFloat(data[0].lat),
            lon: parseFloat(data[0].lon)
        };
    };

    const initializeMap = async (mapElementId, restaurants) => {
        const map = getOrCreateMap(mapElementId);
        const bounds = [];
        let geocodedCount = 0;

        for (const restaurant of restaurants) {
            const location = await geocodeAddress(restaurant.fullAddress);
            if (!location) {
                continue;
            }

            geocodedCount++;
            const marker = L.marker([location.lat, location.lon]).addTo(map);
            const websiteMarkup = restaurant.website
                ? `<div><a href="${restaurant.website}" target="_blank" rel="noopener noreferrer">Visit website</a></div>`
                : '';

            marker.bindPopup(`
                <strong>${restaurant.name}</strong>
                <div>${restaurant.cuisine}</div>
                <div>${restaurant.fullAddress}</div>
                ${websiteMarkup}
            `);

            bounds.push([location.lat, location.lon]);
            await sleep(120);
        }

        if (bounds.length > 0) {
            map.fitBounds(bounds, { padding: [30, 30] });
        }

        return {
            totalCount: restaurants.length,
            geocodedCount
        };
    };

    const disposeMap = (mapElementId) => {
        const map = mapInstances.get(mapElementId);
        if (map) {
            map.remove();
            mapInstances.delete(mapElementId);
        }
    };

    return {
        initializeMap,
        disposeMap
    };
})();
