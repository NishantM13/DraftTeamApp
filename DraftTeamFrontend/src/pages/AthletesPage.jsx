import React, { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import AthleteCard from "../components/AthleteCard";
import FormOverlay from "../components/FormOverlay";
import ManageTeamForm from "../components/ManageTeamForm";
import api from "../services/api";

const AthletesPage = () => {
  const { leagueId } = useParams();
  const [athletes, setAthletes] = useState([]);
  const [openTeam, setOpenTeam] = useState(false);

  useEffect(() => {
    if (!leagueId) return;

    api.get(`/Athlete/${leagueId}`)
      .then(res => setAthletes(res.data.athletes))
      .catch(err => console.error("Error fetching athletes:", err));
  }, [leagueId]);

  return (
    <div>
      <div style={{ textAlign: "center", marginBottom: "20px" }}>
        <button onClick={() => setOpenTeam(true)}>Your Team</button>
      </div>

      {openTeam && (
        <FormOverlay onClose={() => setOpenTeam(false)} header="Manage Your Team">
          <ManageTeamForm leagueId={leagueId} onSuccess={() => setOpenTeam(false)} />
        </FormOverlay>
      )}

      <div style={{ display: "flex", flexWrap: "wrap", justifyContent: "center" }}>
        {athletes.map(a => (
          <AthleteCard key={a.athleteId} athlete={a} />
        ))}
      </div>
    </div>
  );
};

export default AthletesPage;
