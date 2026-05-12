import { useState, useEffect } from "react";
import { useSelector } from "react-redux";
import AthleteCard from "./AthleteCard";
import api from "../services/api";

function ManageTeamForm({ leagueId, onSuccess }) {
  const userId = useSelector((state) => state.user.id);
  const [team, setTeam] = useState([]);
  const [pool, setPool] = useState([]);

  useEffect(() => {
    const fetchAthletes = async () => {
      try {
        const res = await api.get(`/Athlete/${leagueId}`);
        const allAthletes = res.data.athletes;

        const userTeam = allAthletes.filter((a) =>
          a.pickedByUsers?.some((u) => u.userId === userId)
        );
        const athletePool = allAthletes.filter(
          (a) => !a.pickedByUsers?.some((u) => u.userId === userId)
        );

        setTeam(userTeam);
        setPool(athletePool);
      } catch (err) {
        console.error("Error fetching athletes:", err);
      }
    };

    if (leagueId) fetchAthletes();
  }, [leagueId, userId]);

  const moveAthlete = (athlete, fromTeam) => {
    if (fromTeam) {
      setTeam(team.filter((a) => a.athleteId !== athlete.athleteId));
      setPool([...pool, athlete]);
    } else {
      setPool(pool.filter((a) => a.athleteId !== athlete.athleteId));
      setTeam([...team, athlete]);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { athleteIds: team.map((a) => a.athleteId) };

    try {
      await api.post(
        `/UserLeague/${leagueId}/users/${userId}/picks`,
        payload
      );
      if (onSuccess) onSuccess();
    } catch (err) {
      console.error("Error submitting team:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <h3>Your Team</h3>
      <div
        style={{
          display: "flex",
          flexWrap: "wrap",
          gap: "10px",
          marginBottom: "20px",
        }}
      >
        {team.map((a) => (
          <div key={a.athleteId} onClick={() => moveAthlete(a, true)}>
            <AthleteCard athlete={a} />
          </div>
        ))}
      </div>

      <h3>Athlete Pool</h3>
      <div
        style={{
          display: "flex",
          flexWrap: "wrap",
          gap: "10px",
          marginBottom: "20px",
        }}
      >
        {pool.map((a) => (
          <div key={a.athleteId} onClick={() => moveAthlete(a, false)}>
            <AthleteCard athlete={a} />
          </div>
        ))}
      </div>

      <button type="submit">Submit Team</button>
    </form>
  );
}

export default ManageTeamForm;
