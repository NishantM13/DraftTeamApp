import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";
import { setCurrentLeague } from "../store/leaguesSlice";   
import api from "../services/api";

const LeagueDetails = () => {
  const { leagueId } = useParams();
  const [stats, setStats] = useState([]);
  const [joining, setJoining] = useState(false);

  const dispatch = useDispatch();

  const userId = useSelector((state) => state.user.id);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const leagueRes = await api.get(`/League/${leagueId}`);

        dispatch(setCurrentLeague(leagueRes.data));

        const statsRes = await api.get(`/Stats/${leagueId}`);
        setStats(statsRes.data.stats);
      } catch (err) {
        console.error("Error fetching league details:", err);
      }
    };

    if (leagueId) {
      fetchData();
    }
  }, [leagueId, dispatch]);

  const handleJoin = async () => {
    try {
      setJoining(true);
      const res = await api.post(`/UserLeague/${leagueId}/join/${userId}`);
      console.log("Joined league:", res.data);
      alert("Successfully joined the league!");
    } catch (err) {
      console.error("Error joining league:", err);
      alert("Failed to join league.");
    } finally {
      setJoining(false);
    }
  };

  const league = useSelector((state) => state.league.currentLeague);

  if (!league) return <p>Loading...</p>;

  return (
    <div>
      <h2>{league.name}</h2>
      <p>Code: {league.leagueCode}</p>
      <p>Organizer: {league.organizerName}</p>
      <p>Week: {league.week}</p>

      <button onClick={handleJoin} disabled={joining}>
        {joining ? "Joining..." : "Join League"}
      </button>

      <h3>Stats</h3>
      <ul>
        {stats.map((stat) => (
          <li key={stat.statId}>
            {stat.isBinary ? (
              <strong>
                {stat.description} [{stat.multiplier}]
              </strong>
            ) : (
              `${stat.description} [${stat.multiplier}]`
            )}
          </li>
        ))}
      </ul>
    </div>
  );
};

export default LeagueDetails;
