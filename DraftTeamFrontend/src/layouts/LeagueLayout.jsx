import { Outlet } from "react-router-dom";
import { useSelector } from "react-redux";
import LeagueNav from "../components/LeagueNav";

function LeagueLayout() {
  const league = useSelector((state) => state.league.currentLeague);

  return (
    <div style={{ display: "flex" }}>
      <LeagueNav />
      <main style={{ flex: 1, padding: "20px" }}>
        {league && <p>Current Week: {league.week}</p>}
        <Outlet />
      </main>
    </div>
  );
}

export default LeagueLayout;
