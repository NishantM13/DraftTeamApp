import { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import api from "../services/api";
import AthleteCard from "./AthleteCard";

function ManagePerformanceForm({ leagueId, onSuccess }) {
  const [athletes, setAthletes] = useState([]);
  const [stats, setStats] = useState([]);
  const [selectedAthlete, setSelectedAthlete] = useState("");
  const week = useSelector((state) => state.league.currentLeague?.week);
  const [formValues, setFormValues] = useState({});

  useEffect(() => {
    const fetchData = async () => {
      try {
        const athletesRes = await api.get(`/Athlete/${leagueId}`);
        setAthletes(athletesRes.data.athletes);

        const statsRes = await api.get(`/Stats/${leagueId}`);
        setStats(statsRes.data.stats);
      } catch (err) {
        console.error("Error fetching performance form data:", err);
      }
    };

    if (leagueId) fetchData();
  }, [leagueId]);

  const handleChange = (statId, value) => {
    setFormValues((prev) => ({
      ...prev,
      [statId]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!selectedAthlete) {
      alert("Please select an athlete.");
      return;
    }

    const payload = {
      stats: stats.map((stat) => ({
        statId: stat.statId,
        count: stat.isBinary
          ? formValues[stat.statId]
            ? 1
            : 0
          : Number(formValues[stat.statId] || 0),
      })),
    };

    try {
      console.log("Nishant: " + week);
      await api.post(
        `/Athlete/${selectedAthlete}/Stats/${week}`,
        payload
      );
      if (onSuccess) onSuccess();
    } catch (err) {
      console.error("Error submitting performance:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <div>Week {week}</div>
      <label>
        Athlete:
        <select
          value={selectedAthlete}
          onChange={(e) => setSelectedAthlete(e.target.value)}
          style={{ marginLeft: "10px" }}
        >
          <option value="">-- Select Athlete --</option>
          {athletes.map((a) => (
            <option key={a.athleteId} value={a.athleteId}>
              {a.name}
            </option>
          ))}
        </select>
      </label>

      <div style={{ marginTop: "20px" }}>
        {stats.map((stat) => (
          <div key={stat.statId} style={{ marginBottom: "12px" }}>
            <label>
              {stat.description} [{stat.multiplier}]{" "}
              {stat.isBinary ? (
                <input
                  type="checkbox"
                  checked={!!formValues[stat.statId]}
                  onChange={(e) =>
                    handleChange(stat.statId, e.target.checked)
                  }
                />
              ) : (
                <input
                  type="number"
                  value={formValues[stat.statId] || ""}
                  onChange={(e) => handleChange(stat.statId, e.target.value)}
                  style={{ marginLeft: "10px" }}
                />
              )}
            </label>
          </div>
        ))}
      </div>

      <button type="submit">Submit Performance</button>
    </form>
  );
}

export default ManagePerformanceForm;
