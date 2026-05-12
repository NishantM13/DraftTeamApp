import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import api from "../services/api";
import UserScoreboard from "../components/UserScoreboard";
import AthletePerformance from "../components/AthletePerformance";
import { useSelector } from "react-redux";

const ScoresPage = () => {
  const { leagueId } = useParams();
  const [players, setPlayers] = useState([]);
  const [athletes, setAthletes] = useState([]);
  const week = useSelector((state) => state.league.currentLeague?.week);

  useEffect(() => {
    if (!leagueId) return;

    // Fetch both in parallel
    const fetchData = async () => {
      try {
        const [scoreboardRes, perfRes] = await Promise.all([
          api.get(`/Stats/${leagueId}/scoreboard`),
          week ? api.get(`/Athlete/${leagueId}/week/${week}`) : Promise.resolve({ data: { athletes: [] } })
        ]);

        setPlayers(scoreboardRes.data.players || []);
        setAthletes(perfRes.data.athletes || []);
      } catch (err) {
        console.error("Error fetching scores:", err);
      }
    };

    fetchData();
  }, [leagueId, week]);

  return (
    <div style={{ padding: "20px" }}>
      <h2>Scores Page</h2>

      <h3>User Scoreboard</h3>
      <UserScoreboard players={players} />

      <h3 style={{ marginTop: "40px" }}>Athlete Performance (Week {week})</h3>
      <AthletePerformance athletes={athletes} />
    </div>
  );
};

export default ScoresPage;
