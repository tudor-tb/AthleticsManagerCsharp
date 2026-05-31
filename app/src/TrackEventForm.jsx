import { useState, useEffect } from 'react';

function TrackEventForm({ onSave, currentEvent, onCancel }) {
    const [name, setName] = useState('');
    const [distance, setDistance] = useState(''); 
    const [minAge, setMinAge] = useState('');
    const [maxAge, setMaxAge] = useState('');

    useEffect(() => {
        if (currentEvent) {
            setName(currentEvent.name || '');
            setDistance(currentEvent.distance || ''); 
            setMinAge(currentEvent.minAge || '');
            setMaxAge(currentEvent.maxAge || '');
        } else {
            setName('');
            setDistance('');
            setMinAge('');
            setMaxAge('');
        }
    }, [currentEvent]);

    const handleSubmit = (e) => {
        e.preventDefault();
        if (!name || !distance || !minAge || !maxAge) {
            alert('All fields are mandatory!');
            return;
        }

        const eventData = {
            name: name,
            distance: parseInt(distance),
            minAge: parseInt(minAge),
            maxAge: parseInt(maxAge)
        };

        if (currentEvent) {
            eventData.id = currentEvent.id;
        }

        onSave(eventData);
        
        if (!currentEvent) {
            setName('');
            setDistance('');
            setMinAge('');
            setMaxAge('');
        }
    };

    return (
        <form onSubmit={handleSubmit} style={{ marginTop: '20px', padding: '15px', border: '1px solid #007bff' }}>
            <h3>{currentEvent ? 'Update Event' : 'Add New Event'}</h3>
            <div>
                <label>Event name: </label>
                <input type="text" value={name} onChange={(e) => setName(e.target.value)} />
            </div>
            <div style={{ marginTop: '10px' }}>
                <label>Distance (m): </label>
                <input type="number" value={distance} onChange={(e) => setDistance(e.target.value)} />
            </div>
            <div style={{ marginTop: '10px' }}>
                <label>Min Age: </label>
                <input type="number" value={minAge} onChange={(e) => setMinAge(e.target.value)} />
            </div>
            <div style={{ marginTop: '10px' }}>
                <label>Max Age: </label>
                <input type="number" value={maxAge} onChange={(e) => setMaxAge(e.target.value)} />
            </div>
            <div style={{ marginTop: '15px' }}>
                <button type="submit">{currentEvent ? 'Update' : 'Add'}</button>
                {currentEvent && (
                    <button type="button" onClick={onCancel} style={{ marginLeft: '10px' }}>
                        Cancel
                    </button>
                )}
            </div>
        </form>
    );
}

export default TrackEventForm;