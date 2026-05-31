const API_BASE_URL = 'http://localhost:5000/track-events';

export const getEvents = async (minAge, maxAge) => {
    let url = API_BASE_URL;
    if (minAge && maxAge) {
        url = `${API_BASE_URL}?minAge=${minAge}&maxAge=${maxAge}`;
    }
    
    const response = await fetch(url);
    if (!response.ok) throw new Error('Eroare la preluarea datelor de la server.');
    return response.json();
};

export const createEvent = async (eventData) => {
    const response = await fetch(API_BASE_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(eventData),
    });
    if (!response.ok) throw new Error('Error on add.');
    return response.json();
};

export const updateEvent = async (id, eventData) => {
    const response = await fetch(`${API_BASE_URL}/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(eventData),
    });
    if (!response.ok) throw new Error('Error on update.');
    return response.json();
};

export const deleteEvent = async (id) => {
    const response = await fetch(`${API_BASE_URL}/${id}`, {
        method: 'DELETE',
    });
    if (!response.ok) throw new Error('Error on delete.');
    return response;
};