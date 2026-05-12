import { useNavigate } from "react-router-dom";

function LeagueCard({ league }) {
  const navigate = useNavigate();
  const { leagueId, leagueCode, organizerName, name } = league;

  const handleClick = () => {
    navigate(`/league/${leagueId}`);
  };

  return (
    <div
      onClick={handleClick}
      style={{
        border: "1px solid #ccc",
        borderRadius: "8px",
        padding: "15px",
        marginBottom: "10px",
        cursor: "pointer",
        backgroundColor: "#fafafa",
      }}
    >
      <h3 style={{ margin: "0 0 10px 0" }}>{name}</h3>
      <p style={{ margin: "0 0 5px 0" }}>
        <strong>League Code:</strong> {leagueCode}
      </p>
      <p style={{ margin: 0 }}>
        <strong>Organizer:</strong> {organizerName}
      </p>
    </div>
  );
}

export default LeagueCard;
