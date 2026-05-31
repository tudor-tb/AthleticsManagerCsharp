import { useState } from 'react';

function TrackEventFilter({ onFilter, onReset }) {
    const [minAge, setMinAge] = useState('');
    const [maxAge, setMaxAge] = useState('');

    const handleSubmit = (e) => {
        e.preventDefault();
        onFilter(minAge, maxAge);
    };

    const handleClear = () => {
        setMinAge('');
        setMaxAge('');
        onReset();
    };

    return (
        <form onSubmit={handleSubmit} style={{ marginBottom: '20px', padding: '10px', border: '1px solid #ccc' }}>
            <h3>Filter TrackEvents</h3>
            <label>
                Min Age: 
                <input 
                    type="number" 
                    value={minAge} 
                    onChange={(e) => setMinAge(e.target.value)} 
                />
            </label>
            <label style={{ marginLeft: '10px' }}>
                Max Age: 
                <input 
                    type="number" 
                    value={maxAge} 
                    onChange={(e) => setMaxAge(e.target.value)} 
                />
            </label>
            <button type="submit" style={{ marginLeft: '10px' }}>Filter</button>
            <button type="button" onClick={handleClear} style={{ marginLeft: '5px' }}>Reset</button>
        </form>
    );
}

export default TrackEventFilter;