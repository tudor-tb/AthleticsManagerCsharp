function TrackEventsList({ events, onDelete, onEdit }) {
    if (events.length === 0) {
        return <p>There are no current events.</p>;
    }

    return (
        <table border="1" cellPadding="10" style={{ width: '100%', borderCollapse: 'collapse', marginTop: '10px' }}>
            <thead>
                <tr style={{ backgroundColor: '#f2f2f2' }}>
                    <th>ID</th>
                    <th>Event name</th>
                    <th>Dsitance (m)</th> 
                    <th>Min Age</th>
                    <th>Max Age</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                {events.map((event) => (
                    <tr key={event.id}>
                        <td>{event.id}</td>
                        <td>{event.name || "Unspecified"}</td>
                        <td>{event.distance}</td> 
                        <td>{event.minAge}</td>
                        <td>{event.maxAge}</td>
                        <td>
                            <button onClick={() => onEdit(event)}>Update</button>
                            <button 
                                onClick={() => onDelete(event.id)} 
                                style={{ marginLeft: '10px', color: 'red' }}
                            >
                                Delete
                            </button>
                        </td>
                    </tr>
                ))}
            </tbody>
        </table>
    );
}

export default TrackEventsList;