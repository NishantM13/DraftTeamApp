import { NavLink, useParams } from "react-router-dom";

function LeagueNav() {
  const { leagueId } = useParams();

  return (
    <aside style={{
      width: "200px",
      borderRight: "1px solid #ccc",
      padding: "20px",
      textAlign: "left"
    }}>
      <h3>League Menu</h3>
      <ul style={{ listStyle: "none", padding: 0 }}>
        <li><NavLink to={`/league/${leagueId}`} end>Overview</NavLink></li>
        <li><NavLink to={`/league/${leagueId}/scores`}>Scores</NavLink></li>
        <li><NavLink to={`/league/${leagueId}/athletes`}>Athletes</NavLink></li>
        <li><NavLink to={`/league/${leagueId}/manage`}>Manage League</NavLink></li>
      </ul>
    </aside>
  );
}

export default LeagueNav;
