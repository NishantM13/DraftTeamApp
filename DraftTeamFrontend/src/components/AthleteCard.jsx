function AthleteCard({ athlete }) {
  return (
    <div
      style={{
        border: "1px solid #ccc",
        borderRadius: "8px",
        padding: "16px",
        margin: "12px",
        width: "250px",
        boxShadow: "0 2px 5px rgba(0,0,0,0.1)"
      }}
    >
      <h3>{athlete.name}</h3>
      <p>{athlete.description}</p>
      <div>
        <strong>Picked By:</strong>
        <ul>
          {athlete.pickedByUsers.map(user => (
            <li key={user.userId}>{user.userName}</li>
          ))}
        </ul>
      </div>
    </div>
  );
}

export default AthleteCard;
