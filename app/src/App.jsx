import { useState, useEffect } from 'react';
import TrackEventsList from './TrackEventsList';
import TrackEventForm from './TrackEventForm';
import TrackEventFilter from './TrackEventFilter';
import { getEvents, createEvent, updateEvent, deleteEvent } from './api'; // Importăm funcțiile API

function App() {
    const [events, setEvents] = useState([]);
    const [editingEvent, setEditingEvent] = useState(null);

    const fetchEvents = (minAge, maxAge) => {
        getEvents(minAge, maxAge)
            .then((data) => setEvents(data))
            .catch((err) => console.error('Fetch error:', err.message));
    };

    useEffect(() => {
        fetchEvents();
    }, []);

    const handleFilter = (minAge, maxAge) => {
        fetchEvents(minAge, maxAge);
    };

    const handleResetFilter = () => {
        fetchEvents();
    };

    const handleSaveEvent = (eventData) => {
        if (editingEvent) {
            updateEvent(eventData.id, eventData)
                .then(() => {
                    setEditingEvent(null);
                    fetchEvents(); 
                })
                .catch((err) => alert(err.message));
        } else {
            createEvent(eventData)
                .then(() => {
                    fetchEvents();
                })
                .catch((err) => alert(err.message));
        }
    };

    const handleDeleteEvent = (id) => {
        if (window.confirm('Are you sure you want to delete this event?')) {
            deleteEvent(id)
                .then(() => {
                    fetchEvents();
                })
                .catch((err) => alert(err.message));
        }
    };

    return (
        <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif', maxWidth: '800px', margin: '0 auto' }}>
            <h1>Track Events</h1>
            <TrackEventFilter onFilter={handleFilter} onReset={handleResetFilter} />
            <TrackEventForm 
                onSave={handleSaveEvent} 
                currentEvent={editingEvent} 
                onCancel={() => setEditingEvent(null)} 
            />

            <h2>Events List</h2>
            <TrackEventsList 
                events={events} 
                onDelete={handleDeleteEvent} 
                onEdit={(event) => setEditingEvent(event)} 
            />
        </div>
    );
}

export default App;